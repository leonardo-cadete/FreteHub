using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace FreteHub.Api.Autenticacao;

public sealed class OpcoesDeJwt
{
    public const string Secao = "Jwt";

    [Required, MinLength(32)]
    public string Chave { get; init; } = "";

    [Required]
    public string Emissor { get; init; } = "";

    [Required]
    public string Audiencia { get; init; } = "";

    [Range(1, 1440)]
    public int ValidadeEmMinutos { get; init; }

    public SymmetricSecurityKey ChaveDeAssinatura => new(Encoding.UTF8.GetBytes(Chave));
}
