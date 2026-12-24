namespace FreteHub.Testes.Unidade;

public sealed class RelogioParado(DateTimeOffset agora) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => agora;
}
