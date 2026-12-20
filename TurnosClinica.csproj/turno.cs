namespace TurnosClinica;

// Estructura (registro) que agrupa los datos de un turno.
public readonly struct Turno
{
    public Turno(Paciente paciente, int especialidad, int dia, int hora,
                 decimal valor, bool prioritario)
    {
        Paciente = paciente;
        Especialidad = especialidad;
        Dia = dia;
        Hora = hora;
        Valor = valor;
        Prioritario = prioritario;
    }

    public Paciente Paciente { get; }
    public int Especialidad { get; }   // posición en el vector de especialidades
    public int Dia { get; }            // fila de la matriz
    public int Hora { get; }           // columna de la matriz
    public decimal Valor { get; }
    public bool Prioritario { get; }
}