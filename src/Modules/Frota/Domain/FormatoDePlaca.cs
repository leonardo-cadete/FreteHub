using System.Text.RegularExpressions;

namespace FreteHub.Frota.Domain;

/// <summary>Placa no formato antigo (AAA-9999) ou Mercosul (AAA9A99).</summary>
public static partial class FormatoDePlaca
{
    public const string Descricao = "A placa deve seguir o formato AAA-9999 ou AAA9A99.";

    public static bool Aceita(string? placa) => placa is not null && Formatos().IsMatch(Normalizar(placa));

    /// <summary>Maiúsculas sempre: "abc1d23" e "ABC1D23" são o mesmo veículo.</summary>
    public static string Normalizar(string placa) => placa.ToUpperInvariant();

    [GeneratedRegex(@"\A[A-Z]{3}(-[0-9]{4}|[0-9][A-Z][0-9]{2})\z")]
    private static partial Regex Formatos();
}
