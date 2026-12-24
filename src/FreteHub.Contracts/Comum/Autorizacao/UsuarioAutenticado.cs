using System.Security.Claims;

namespace FreteHub.Contracts.Comum.Autorizacao;

public static class UsuarioAutenticado
{
    public const string ClaimDePapel = "papel";
    public const string ClaimDeOrganizacao = "organizacao_id";

    extension(ClaimsPrincipal usuario)
    {
        /// <summary>A transportadora ou o embarcador em nome de quem o usuário age.</summary>
        public Guid OrganizacaoId => Guid.Parse(
            usuario.FindFirstValue(ClaimDeOrganizacao)
            ?? throw new InvalidOperationException("O token não identifica a organização do usuário."));

        /// <summary>
        /// Dono a que as consultas do usuário ficam restritas. Nulo só para o operador, que enxerga tudo.
        /// </summary>
        public Guid? RestritoAoDono => usuario.IsInRole(Papeis.Operador) ? null : usuario.OrganizacaoId;

        private string? FindFirstValue(string tipo) => usuario.FindFirst(tipo)?.Value;
    }
}
