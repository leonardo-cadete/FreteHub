using System.Text.Json;
using FluentValidation;
using FreteHub.Contracts.Comum.Erros;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Api.Erros;

/// <summary>Traduz toda exceção para Problem Details (RFC 9457). É o único lugar que associa erro a status HTTP.</summary>
public sealed class TratadorGlobalDeErros(
    IProblemDetailsService problemDetails,
    ILogger<TratadorGlobalDeErros> logger) : IExceptionHandler
{
    private const int RequisicaoAbandonadaPeloCliente = 499;

    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception erro, CancellationToken cancellationToken)
    {
        if (erro is OperationCanceledException && contexto.RequestAborted.IsCancellationRequested)
        {
            contexto.Response.StatusCode = RequisicaoAbandonadaPeloCliente;
            return true;
        }

        var problema = Descrever(erro);

        if (problema.Status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(erro, "Erro não tratado em {Metodo} {Caminho}", contexto.Request.Method, contexto.Request.Path);
        }

        contexto.Response.StatusCode = problema.Status!.Value;

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = contexto,
            ProblemDetails = problema,
            Exception = erro
        });
    }

    private static ProblemDetails Descrever(Exception erro) => erro switch
    {
        ValidationException validacao => PayloadInvalido(validacao),
        BadHttpRequestException requisicao => Problema(requisicao.StatusCode, "Requisição inválida", ExplicarLeitura(requisicao)),
        RecursoNaoEncontradoException => Problema(StatusCodes.Status404NotFound, "Recurso não encontrado", erro.Message),
        ConflitoException => Problema(StatusCodes.Status409Conflict, "Conflito", erro.Message),
        DbUpdateConcurrencyException => Problema(StatusCodes.Status409Conflict, "Conflito", "O recurso foi alterado por outra requisição. Consulte o estado atual e tente de novo."),
        RegraDeNegocioException => Problema(StatusCodes.Status422UnprocessableEntity, "Regra de negócio violada", erro.Message),
        _ => Problema(StatusCodes.Status500InternalServerError, "Erro interno", "Ocorreu um erro inesperado. Informe o identificador de correlação ao suporte.")
    };

    private static string ExplicarLeitura(BadHttpRequestException requisicao) => requisicao switch
    {
        { InnerException: JsonException { Path: { Length: > 0 } campo } } => $"O valor de {campo} não pôde ser lido.",
        { Message: var mensagem } when mensagem.Contains("no body was provided") => "O corpo da requisição é obrigatório.",
        _ => $"A requisição não pôde ser lida: {requisicao.Message}"
    };

    private static ProblemDetails Problema(int status, string titulo, string detalhe) =>
        new() { Status = status, Title = titulo, Detail = detalhe };

    private static HttpValidationProblemDetails PayloadInvalido(ValidationException validacao) =>
        new(validacao.Errors
            .GroupBy(falha => CaminhoNoPayload(falha.PropertyName))
            .ToDictionary(campo => campo.Key, campo => campo.Select(falha => falha.ErrorMessage).ToArray()))
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Payload inválido",
            Detail = "Um ou mais campos não passaram na validação."
        };

    private static string CaminhoNoPayload(string propriedade) =>
        string.Join('.', propriedade.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
}
