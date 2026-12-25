namespace FreteHub.Contracts.Eventos.Alocacao;

/// <param name="Numero">Ordem da alocação entre as da mesma carga: 1, 2, 3... O maior é o mais novo.</param>
public sealed record AlocacaoConfirmada(Guid AlocacaoId, Guid CargaId, int Numero) : IEventoDeIntegracao;
