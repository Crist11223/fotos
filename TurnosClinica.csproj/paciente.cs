namespace TurnosClinica;

// Clase con atributos privados. Solo se puede crear un paciente con datos válidos.
public class Paciente
{
    private readonly string _cedula;
    private readonly string _nombres;
    private readonly int _edad;
    private readonly char _tipo;

    public Paciente(string cedula, string nombres, int edad, char tipo)
    {
        if (!Validador.EsCedula(cedula))
            throw new ArgumentException("Cédula no válida.");
        if (!Validador.EsNombre(nombres))
            throw new ArgumentException("Nombre no válido.");
        if (edad < 0 || edad > 120)
            throw new ArgumentException("La edad debe estar entre 0 y 120.");
        if (tipo != 'N' && tipo != 'S')
            throw new ArgumentException("El tipo debe ser N o S.");

        _cedula = cedula;
        _nombres = nombres.Trim();
        _edad = edad;
        _tipo = tipo;
    }

    public string Cedula => _cedula;
    public string Nombres => _nombres;
    public int Edad => _edad;
    public char Tipo => _tipo;   // 'N' = nuevo, 'S' = subsecuente
}
