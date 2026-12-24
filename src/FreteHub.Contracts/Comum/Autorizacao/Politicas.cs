namespace FreteHub.Contracts.Comum.Autorizacao;

/// <summary>Políticas nomeadas pelo que permitem fazer, não por quem as tem.</summary>
public static class Politicas
{
    public const string GerenciarFrota = nameof(GerenciarFrota);
    public const string ConsultarFrota = nameof(ConsultarFrota);
    public const string GerenciarCargas = nameof(GerenciarCargas);
    public const string ConsultarCargas = nameof(ConsultarCargas);
    public const string OperarAlocacoes = nameof(OperarAlocacoes);
}
