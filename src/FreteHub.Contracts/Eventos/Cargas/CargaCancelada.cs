namespace FreteHub.Contracts.Eventos.Cargas;

public sealed record CargaCancelada(RetratoDaCarga Carga) : IEventoDeIntegracao;
