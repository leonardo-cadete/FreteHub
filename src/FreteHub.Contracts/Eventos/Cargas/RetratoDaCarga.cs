namespace FreteHub.Contracts.Eventos.Cargas;

/// <summary>
/// O que os outros contextos precisam saber da carga. Vai em todos os eventos dela:
/// assim, o cancelamento que chega antes da publicação já traz tudo.
/// </summary>
public sealed record RetratoDaCarga(
    Guid CargaId,
    TipoDeCarga Tipo,
    decimal PesoKg,
    decimal VolumeM3,
    double OrigemLatitude,
    double OrigemLongitude);
