using FreteHub.Contracts.Comum.Autorizacao;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FreteHub.Api.Autenticacao;

public static class ConfiguracaoDeAutenticacao
{
    public static IServiceCollection AddAutenticacao(this IServiceCollection services, IConfiguration configuracao)
    {
        services.AddOptions<OpcoesDeJwt>()
            .BindConfiguration(OpcoesDeJwt.Secao)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.Configure<List<Usuario>>(configuracao.GetSection(Usuario.Secao));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<OpcoesDeJwt>>((bearer, jwt) =>
            {
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Value.Emissor,
                    ValidAudience = jwt.Value.Audiencia,
                    IssuerSigningKey = jwt.Value.CriarChaveDeAssinatura(),
                    RoleClaimType = UsuarioAutenticado.ClaimDePapel,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(Politicas.GerenciarFrota, politica => politica.RequireRole(Papeis.Transportadora))
            .AddPolicy(Politicas.ConsultarFrota, politica => politica.RequireRole(Papeis.Transportadora, Papeis.Operador))
            .AddPolicy(Politicas.GerenciarCargas, politica => politica.RequireRole(Papeis.Embarcador))
            .AddPolicy(Politicas.ConsultarCargas, politica => politica.RequireRole(Papeis.Embarcador, Papeis.Operador))
            .AddPolicy(Politicas.OperarAlocacoes, politica => politica.RequireRole(Papeis.Operador));

        return services;
    }
}
