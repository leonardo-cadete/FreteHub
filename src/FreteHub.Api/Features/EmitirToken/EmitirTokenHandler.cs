using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FreteHub.Api.Autenticacao;
using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FreteHub.Api.Features.EmitirToken;

public sealed class EmitirTokenHandler(
    IOptions<List<Usuario>> usuarios,
    IOptions<OpcoesDeJwt> jwt,
    TimeProvider relogio) : ICommandHandler<EmitirTokenCommand, TokenEmitido?>
{
    /// <returns>O token, ou nulo quando login e senha não conferem.</returns>
    public ValueTask<TokenEmitido?> Handle(EmitirTokenCommand comando, CancellationToken cancellationToken)
    {
        var usuario = usuarios.Value.SingleOrDefault(usuario => usuario.Login == comando.Login);

        return ValueTask.FromResult(usuario is not null && SenhaConfere(usuario, comando.Senha) ? Emitir(usuario) : null);
    }

    private TokenEmitido Emitir(Usuario usuario)
    {
        var agora = relogio.GetUtcNow();
        var expiraEm = agora.AddMinutes(jwt.Value.ValidadeEmMinutos);

        List<Claim> claims =
        [
            new(JwtRegisteredClaimNames.Sub, usuario.Login),
            new(UsuarioAutenticado.ClaimDePapel, usuario.Papel)
        ];

        if (usuario.OrganizacaoId is { } organizacaoId)
        {
            claims.Add(new Claim(UsuarioAutenticado.ClaimDeOrganizacao, organizacaoId.ToString()));
        }

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = jwt.Value.Emissor,
            Audience = jwt.Value.Audiencia,
            IssuedAt = agora.UtcDateTime,
            NotBefore = agora.UtcDateTime,
            Expires = expiraEm.UtcDateTime,
            SigningCredentials = new SigningCredentials(jwt.Value.CriarChaveDeAssinatura(), SecurityAlgorithms.HmacSha256)
        });

        return new TokenEmitido(token, "Bearer", expiraEm);
    }

    private static bool SenhaConfere(Usuario usuario, string senha) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(usuario.Senha), Encoding.UTF8.GetBytes(senha));
}
