namespace FreteHub.Cargas.Features.PublicarCarga;

/// <param name="Repetida">Verdadeiro quando a carga já existia, criada por uma chamada anterior com a mesma chave.</param>
public sealed record PublicarCargaResult(PublicarCargaResponse Carga, bool Repetida);
