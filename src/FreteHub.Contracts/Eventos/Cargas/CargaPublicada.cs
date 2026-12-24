namespace FreteHub.Contracts.Eventos.Cargas;

public sealed record CargaPublicada(RetratoDaCarga Carga) : IEventoDeIntegracao;
