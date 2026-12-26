namespace FreteHub.Alocacao.Domain.Score;

/// <summary>
/// Veículo que passou pelos filtros, só com o que serve para dar nota. É lido assim do banco:
/// recomendar não altera nada, então o motor não precisa do agregado, nem teria como reservar por engano.
/// </summary>
public sealed record Candidato(Guid VeiculoId, Medida Capacidade, Medida Reservado, Coordenada Posicao);
