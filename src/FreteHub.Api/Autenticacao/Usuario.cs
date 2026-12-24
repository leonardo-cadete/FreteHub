namespace FreteHub.Api.Autenticacao;

/// <summary>
/// Usuário fixo, lido da configuração. Só existe em desenvolvimento: sem a seção "Usuarios", ninguém entra.
/// </summary>
public sealed class Usuario
{
    public const string Secao = "Usuarios";

    public required string Login { get; init; }
    public required string Senha { get; init; }
    public required string Papel { get; init; }

    /// <summary>Transportadora ou embarcador que o usuário representa. O operador não representa nenhum.</summary>
    public Guid? OrganizacaoId { get; init; }
}
