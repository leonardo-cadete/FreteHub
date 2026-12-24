namespace FreteHub.Contracts.Eventos.Frota;

public sealed record VeiculoInativado(RetratoDoVeiculo Veiculo) : IEventoDeIntegracao;
