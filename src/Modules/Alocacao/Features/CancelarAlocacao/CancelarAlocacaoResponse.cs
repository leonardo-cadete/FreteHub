using FreteHub.Alocacao.Domain;

namespace FreteHub.Alocacao.Features.CancelarAlocacao;

public sealed record CancelarAlocacaoResponse(Guid Id, StatusDaAlocacao Status);
