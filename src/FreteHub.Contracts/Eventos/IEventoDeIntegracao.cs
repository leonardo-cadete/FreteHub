using Mediator;

namespace FreteHub.Contracts.Eventos;

/// <summary>Fato já ocorrido em um contexto e que interessa a outro. É a única ligação entre contextos.</summary>
public interface IEventoDeIntegracao : INotification;
