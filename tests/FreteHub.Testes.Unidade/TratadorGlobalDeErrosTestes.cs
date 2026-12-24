using FluentValidation;
using FluentValidation.Results;
using FreteHub.Api.Erros;
using FreteHub.Contracts.Comum.Erros;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace FreteHub.Testes.Unidade;

public class TratadorGlobalDeErrosTestes
{
    public static TheoryData<Exception, int> ContratoDeErros => new()
    {
        { new ValidationException([new ValidationFailure("pesoKg", "obrigatório")]), 400 },
        { new BadHttpRequestException("corpo ilegível"), 400 },
        { new RecursoNaoEncontradoException("Carga", Guid.Empty), 404 },
        { new ConflitoException("disputa perdida"), 409 },
        { new DbUpdateConcurrencyException("versão antiga"), 409 },
        { new RegraDeNegocioException("transição inválida"), 422 },
        { new InvalidOperationException("defeito"), 500 }
    };

    [Theory]
    [MemberData(nameof(ContratoDeErros))]
    public async Task Cada_erro_vira_o_status_do_contrato(Exception erro, int statusEsperado)
    {
        var problema = await TratarAsync(erro);

        Assert.Equal(statusEsperado, problema.Status);
    }

    [Fact]
    public async Task Erro_inesperado_nao_vaza_detalhe_interno()
    {
        var problema = await TratarAsync(new InvalidOperationException("senha do banco"));

        Assert.DoesNotContain("senha do banco", problema.Detail);
    }

    [Fact]
    public async Task Erro_de_validacao_aponta_o_campo()
    {
        var problema = await TratarAsync(new ValidationException([new ValidationFailure("pesoKg", "obrigatório")]));

        var validacao = Assert.IsType<HttpValidationProblemDetails>(problema);
        Assert.Equal(["obrigatório"], validacao.Errors["pesoKg"]);
    }

    private static async Task<ProblemDetails> TratarAsync(Exception erro)
    {
        var escritor = new EscritorEmMemoria();
        var tratador = new TratadorGlobalDeErros(escritor, NullLogger<TratadorGlobalDeErros>.Instance);

        await tratador.TryHandleAsync(new DefaultHttpContext(), erro, TestContext.Current.CancellationToken);

        return escritor.Escrito!;
    }

    private sealed class EscritorEmMemoria : IProblemDetailsService
    {
        public ProblemDetails? Escrito { get; private set; }

        public ValueTask WriteAsync(ProblemDetailsContext contexto)
        {
            Escrito = contexto.ProblemDetails;
            return ValueTask.CompletedTask;
        }

        public async ValueTask<bool> TryWriteAsync(ProblemDetailsContext contexto)
        {
            await WriteAsync(contexto);
            return true;
        }
    }
}
