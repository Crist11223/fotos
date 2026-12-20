using System.Globalization;

namespace TurnosClinica;

public static class Validador
{
    // 10 dígitos y código de provincia del 01 al 24, o 30 (ecuatorianos en el exterior).
    public static bool EsCedula(string texto)
    {
        if (texto.Length != 10) return false;
        foreach (char c in texto)
            if (c < '0' || c > '9') return false;

        int provincia = int.Parse(texto.Substring(0, 2));   // conversión texto -> entero
        return (provincia >= 1 && provincia <= 24) || provincia == 30;
    }

    public static bool EsNombre(string texto)
    {
        if (texto.Trim().Length < 3) return false;
        foreach (char c in texto)
            if (!char.IsLetter(c) && c != ' ') return false;
        return true;
    }

    // Acepta 25.50 o 25,50
    public static bool LeerValor(string texto, out decimal valor)
    {
        bool ok = decimal.TryParse(texto.Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                                   CultureInfo.InvariantCulture, out valor);
        return ok && valor > 0 && valor <= 1000;
    }
}
