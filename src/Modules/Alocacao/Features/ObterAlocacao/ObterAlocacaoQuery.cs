using Mediator;

namespace FreteHub.Alocacao.Features.ObterAlocacao;

public sealed record ObterAlocacaoQuery(Guid Id) : IQuery<ObterAlocacaoResponse>;
