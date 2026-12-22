namespace Itinera.Domain.Common;

/// <summary>Valida un DNI o un CUIT y lo deja solo con números, como se guarda.</summary>
public static class DocumentoFiscal
{
    private static readonly int[] PesosCuit = [5, 4, 3, 2, 7, 6, 5, 4, 3, 2];

    public static string Normalizar(TipoDocumento tipo, string? numero)
    {
        var digitos = new string((numero ?? string.Empty).Where(char.IsDigit).ToArray());

        return tipo switch
        {
            TipoDocumento.Dni when digitos.Length is 7 or 8 => digitos,
            TipoDocumento.Dni => throw new ArgumentException("El DNI debe tener 7 u 8 números.", nameof(numero)),
            TipoDocumento.Cuit when digitos.Length == 11 && DigitoVerificadorValido(digitos) => digitos,
            TipoDocumento.Cuit => throw new ArgumentException(
                "El CUIT no es válido: revisá sus 11 números.", nameof(numero)),
            _ => throw new ArgumentOutOfRangeException(nameof(tipo))
        };
    }

    /// <summary>Módulo 11 de ARCA. Si el resultado da 10, el CUIT no existe.</summary>
    private static bool DigitoVerificadorValido(string cuit)
    {
        var suma = PesosCuit.Select((peso, posicion) => peso * (cuit[posicion] - '0')).Sum();
        var digito = 11 - suma % 11;

        return digito switch
        {
            11 => cuit[10] == '0',
            10 => false,
            _ => cuit[10] - '0' == digito
        };
    }
}
