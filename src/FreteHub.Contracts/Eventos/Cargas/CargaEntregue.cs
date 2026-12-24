namespace FreteHub.Contracts.Eventos.Cargas;

public sealed record CargaEntregue(RetratoDaCarga Carga) : IEventoDeIntegracao;
