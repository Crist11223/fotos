namespace TurnosClinica;

// Administra el vector de turnos y la matriz de disponibilidad.
public class Agenda
{
    private static readonly string[] _especialidades =
        { "Medicina general", "Pediatría", "Ginecología", "Laboratorio clínico" };
    private static readonly string[] _dias =
        { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" };
    private static readonly string[] _horas =
        { "08:00", "09:00", "10:00", "11:00", "14:00", "15:00", "16:00", "17:00" };

    private const int Libre = -1;

    private readonly Turno[] _turnos;   // vector
    private readonly int[,] _matriz;    // [día, hora] = posición en el vector o Libre
    private int _total;

    public Agenda()
    {
        _turnos = new Turno[_dias.Length * _horas.Length];
        _matriz = new int[_dias.Length, _horas.Length];
        for (int d = 0; d < _dias.Length; d++)
            for (int h = 0; h < _horas.Length; h++)
                _matriz[d, h] = Libre;
    }

    public int Total => _total;
    public int Capacidad => _turnos.Length;
    public int NumeroEspecialidades => _especialidades.Length;
    public int NumeroDias => _dias.Length;
    public int NumeroHoras => _horas.Length;

    public string Especialidad(int i) => _especialidades[i];
    public string Dia(int i) => _dias[i];
    public string Hora(int i) => _horas[i];

    public bool EstaLibre(int dia, int hora) => _matriz[dia, hora] == Libre;

    public bool DiaLleno(int dia)
    {
        for (int h = 0; h < _horas.Length; h++)
            if (EstaLibre(dia, h)) return false;
        return true;
    }

    public void Registrar(Turno turno)
    {
        if (_total == Capacidad)
            throw new InvalidOperationException("La agenda de la semana está llena.");
        if (!EstaLibre(turno.Dia, turno.Hora))
            throw new InvalidOperationException("Ese horario ya está ocupado.");

        _turnos[_total] = turno;
        _matriz[turno.Dia, turno.Hora] = _total;
        _total++;
    }

    public Turno Obtener(int posicion)
    {
        if (posicion < 0 || posicion >= _total)
            throw new ArgumentOutOfRangeException(nameof(posicion));
        return _turnos[posicion];
    }
}
