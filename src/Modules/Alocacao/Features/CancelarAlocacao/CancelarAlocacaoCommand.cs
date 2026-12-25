using Mediator;

namespace FreteHub.Alocacao.Features.CancelarAlocacao;

public sealed record CancelarAlocacaoCommand(Guid Id) : ICommand<CancelarAlocacaoResponse>;
