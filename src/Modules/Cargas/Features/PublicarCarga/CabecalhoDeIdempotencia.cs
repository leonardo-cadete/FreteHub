using Microsoft.AspNetCore.Mvc;

namespace FreteHub.Cargas.Features.PublicarCarga;

/// <param name="IdempotencyKey">
/// Escolhida por quem chama. Repetir a chamada com a mesma chave não cria outra carga.
/// Tem o nome do cabeçalho, e não um em português, porque aparece na mensagem de erro quando ele falta.
/// </param>
public sealed record CabecalhoDeIdempotencia([FromHeader(Name = "Idempotency-Key")] string IdempotencyKey);
