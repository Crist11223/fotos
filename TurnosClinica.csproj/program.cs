using System.Globalization;
using System.Text;
using TurnosClinica;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var agenda = new Agenda();

try
{
    int opcion;
    do
    {
        Console.WriteLine();
        Console.WriteLine("=== TURNOS DE LA CLÍNICA ===");
        Console.WriteLine("1. Registrar turno");
        Console.WriteLine("2. Visualizar turnos");
        Console.WriteLine("3. Consultar por cédula");
        Console.WriteLine("4. Reporte de disponibilidad");
        Console.WriteLine("5. Salir");
        opcion = LeerEntero("Opción: ", 1, 5);

        switch (opcion)
        {
            case 1: Registrar(); break;
            case 2: Visualizar(); break;
            case 3: Consultar(); break;
            case 4: Reporte(); break;
        }
    } while (opcion != 5);

    Console.WriteLine("Programa finalizado.");
}
catch (EndOfStreamException)
{
    Console.WriteLine("\nSe cerró la entrada. Programa finalizado.");
}

string Leer(string mensaje)
{
    Console.Write(mensaje);
    return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
}

// Repite la pregunta hasta que la respuesta cumpla la condición.
string LeerTexto(string mensaje, Func<string, bool> valido, string error)
{
    while (true)
    {
        string texto = Leer(mensaje);
        if (valido(texto)) return texto;
        Console.WriteLine("  " + error);
    }
}

int LeerEntero(string mensaje, int minimo, int maximo)
{
    while (true)
    {
        // conversión de texto a entero
        if (int.TryParse(Leer(mensaje), out int numero) && numero >= minimo && numero <= maximo)
            return numero;
        Console.WriteLine($"  Ingrese un número entero entre {minimo} y {maximo}.");
    }
}

char LeerLetra(string mensaje, char a, char b)
{
    while (true)
    {
        string texto = Leer(mensaje).ToUpperInvariant();
        if (texto.Length == 1 && (texto[0] == a || texto[0] == b))
            return texto[0];   // conversión de texto a carácter
        Console.WriteLine($"  Responda {a} o {b}.");
    }
}

void Registrar()
{
    if (agenda.Total == agenda.Capacidad)
    {
        Console.WriteLine("La agenda de la semana está llena.");
        return;
    }

    string cedula = LeerTexto("Cédula: ", Validador.EsCedula,
        "La cédula debe tener 10 dígitos y un código de provincia válido.");
    string nombres = LeerTexto("Nombres: ", Validador.EsNombre,
        "Use solo letras y espacios (mínimo 3 caracteres).");
    int edad = LeerEntero("Edad: ", 0, 120);
    char tipo = LeerLetra("Paciente nuevo o subsecuente (N/S): ", 'N', 'S');

    for (int i = 0; i < agenda.NumeroEspecialidades; i++)
        Console.WriteLine($"  {i + 1}. {agenda.Especialidad(i)}");
    int especialidad = LeerEntero("Especialidad: ", 1, agenda.NumeroEspecialidades) - 1;

    for (int i = 0; i < agenda.NumeroDias; i++)
        Console.WriteLine($"  {i + 1}. {agenda.Dia(i)}");
    int dia = LeerEntero("Día: ", 1, agenda.NumeroDias) - 1;
    while (agenda.DiaLleno(dia))
    {
        Console.WriteLine("  Ese día ya no tiene turnos libres.");
        dia = LeerEntero("Día: ", 1, agenda.NumeroDias) - 1;
    }

    for (int i = 0; i < agenda.NumeroHoras; i++)
        Console.WriteLine($"  {i + 1}. {agenda.Hora(i)} {(agenda.EstaLibre(dia, i) ? "libre" : "ocupado")}");
    int hora = LeerEntero("Hora: ", 1, agenda.NumeroHoras) - 1;
    while (!agenda.EstaLibre(dia, hora))
    {
        Console.WriteLine("  Ese horario ya está ocupado, elija otro.");
        hora = LeerEntero("Hora: ", 1, agenda.NumeroHoras) - 1;
    }

    decimal valor;
    while (!Validador.LeerValor(Leer("Valor de la consulta (USD): "), out valor))
        Console.WriteLine("  Ingrese un valor mayor que 0 y hasta 1000.");

    bool prioritario = LeerLetra("Atención prioritaria (S/N): ", 'S', 'N') == 'S';

    try
    {
        var paciente = new Paciente(cedula, nombres, edad, tipo);
        agenda.Registrar(new Turno(paciente, especialidad, dia, hora, valor, prioritario));
        Console.WriteLine("Turno registrado correctamente.");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine("No se registró: " + ex.Message);
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine("No se registró: " + ex.Message);
    }
}

void Mostrar(Turno t)
{
    Paciente p = t.Paciente;
    Console.WriteLine($"{agenda.Dia(t.Dia)} {agenda.Hora(t.Hora)} | {agenda.Especialidad(t.Especialidad)}");
    Console.WriteLine($"  {p.Cedula} - {p.Nombres}, {p.Edad} años, tipo {p.Tipo}");
    Console.WriteLine($"  Valor: ${t.Valor:F2} | Prioritario: {(t.Prioritario ? "Sí" : "No")}");
}

void Visualizar()
{
    if (agenda.Total == 0)
    {
        Console.WriteLine("Todavía no hay turnos registrados.");
        return;
    }
    Console.WriteLine($"\nTurnos registrados: {agenda.Total}");
    for (int i = 0; i < agenda.Total; i++)
        Mostrar(agenda.Obtener(i));
}

void Consultar()
{
    string cedula = LeerTexto("Cédula a buscar: ", Validador.EsCedula,
        "La cédula debe tener 10 dígitos y un código de provincia válido.");
    bool encontrado = false;
    for (int i = 0; i < agenda.Total; i++)   // búsqueda secuencial
    {
        Turno t = agenda.Obtener(i);
        if (t.Paciente.Cedula == cedula)
        {
            Mostrar(t);
            encontrado = true;
        }
    }
    if (!encontrado)
        Console.WriteLine("No hay turnos para esa cédula.");
}

void Reporte()
{
    Console.WriteLine("\nDISPONIBILIDAD SEMANAL (L = libre, X = ocupado, P = prioritario)");
    Console.Write("Día         ");
    for (int h = 0; h < agenda.NumeroHoras; h++)
        Console.Write($"{agenda.Hora(h),-6}");
    Console.WriteLine("Libres");

    decimal recaudacion = 0;
    int prioritarios = 0;
    for (int i = 0; i < agenda.Total; i++)
    {
        recaudacion += agenda.Obtener(i).Valor;
        if (agenda.Obtener(i).Prioritario) prioritarios++;
    }

    // Se recorre la matriz: filas = días, columnas = horas.
    for (int d = 0; d < agenda.NumeroDias; d++)
    {
        Console.Write($"{agenda.Dia(d),-12}");
        int libres = 0;
        for (int h = 0; h < agenda.NumeroHoras; h++)
        {
            char marca = 'L';
            if (agenda.EstaLibre(d, h)) libres++;
            else marca = 'X';
            for (int i = 0; i < agenda.Total; i++)
            {
                Turno t = agenda.Obtener(i);
                if (t.Dia == d && t.Hora == h && t.Prioritario) marca = 'P';
            }
            Console.Write($"  {marca}   ");
        }
        Console.WriteLine(libres);
    }

    // conversión explícita de entero a real para no perder los decimales
    double ocupacion = (double)agenda.Total / agenda.Capacidad * 100;
    Console.WriteLine($"\nOcupados: {agenda.Total} de {agenda.Capacidad} ({ocupacion:F1} %)");
    Console.WriteLine($"Turnos prioritarios: {prioritarios}");
    Console.WriteLine($"Valor total de consultas: ${recaudacion:F2}");
}
