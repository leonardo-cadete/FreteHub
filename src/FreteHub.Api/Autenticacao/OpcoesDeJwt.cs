using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace FreteHub.Api.Autenticacao;

public sealed class OpcoesDeJwt
{
    public const string Secao = "Jwt";

    [Required(ErrorMessage = "Informe Jwt:Chave."), MinLength(32, ErrorMessage = "Jwt:Chave precisa de ao menos 32 caracteres.")]
    public string Chave { get; init; } = "";

    [Required]
    public string Emissor { get; init; } = "";

    [Required]
    public string Audiencia { get; init; } = "";

    [Range(1, 1440)]
    public int ValidadeEmMinutos { get; init; }

    public SymmetricSecurityKey CriarChaveDeAssinatura() => new(Encoding.UTF8.GetBytes(Chave));
}
