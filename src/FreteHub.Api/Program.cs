using FreteHub.Alocacao;
using FreteHub.Alocacao.Infra;
using FreteHub.Api.Autenticacao;
using FreteHub.Api.Banco;
using FreteHub.Api.Documentacao;
using FreteHub.Api.Erros;
using FreteHub.Api.Features.EmitirToken;
using FreteHub.Api.Observabilidade;
using FreteHub.Api.Outbox;
using FreteHub.Api.Validacao;
using FreteHub.Cargas;
using FreteHub.Cargas.Infra;
using FreteHub.Contracts.Eventos;
using FreteHub.Frota;
using FreteHub.Frota.Infra;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(log => log.ReadFrom.Configuration(builder.Configuration));
builder.Services.AddTratamentoDeErros();
builder.Services.AddAutenticacao(builder.Configuration);
builder.Services.AddVersionamento();
builder.Services.AddDocumentacao();
builder.Services.AddHealthChecks().AddDbContextCheck<FrotaDbContext>("banco");
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddMediator(opcoes =>
{
    opcoes.ServiceLifetime = ServiceLifetime.Scoped;

    // Sem os contratos nesta lista, o Mediator não reconhece os eventos e os descarta em silêncio.
    opcoes.Assemblies =
    [
        typeof(Program),
        typeof(IEventoDeIntegracao),
        typeof(ModuloFrota),
        typeof(ModuloCargas),
        typeof(ModuloAlocacao)
    ];
});
builder.Services.AddValidacao(
    typeof(Program).Assembly,
    typeof(ModuloFrota).Assembly,
    typeof(ModuloCargas).Assembly,
    typeof(ModuloAlocacao).Assembly);
builder.Services.AddFormatoJson();

builder.Services.AddFrota();
builder.Services.AddCargas();
builder.Services.AddAlocacao();
builder.Services.AddHostedService<AplicadorDeMigrations<FrotaDbContext>>();
builder.Services.AddHostedService<AplicadorDeMigrations<CargasDbContext>>();
builder.Services.AddHostedService<AplicadorDeMigrations<AlocacaoDbContext>>();

// Depois das migrations: os serviços sobem na ordem de registro, e o despachante precisa das tabelas prontas.
builder.Services.AddHostedService<DespachanteDoOutbox<FrotaDbContext>>();
builder.Services.AddHostedService<DespachanteDoOutbox<CargasDbContext>>();
builder.Services.AddHostedService<DespachanteDoOutbox<AlocacaoDbContext>>();

var app = builder.Build();

app.UseMiddleware<CorrelacaoMiddleware>();
app.UseSerilogRequestLogging();
app.UseTratamentoDeErros();
app.UseMiddleware<ParametrosVaziosMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();

app.MapHealthChecks("/health");

var api = app.NewVersionedApi()
    .MapGroup("")
    .HasApiVersion(1)
    .AddEndpointFilterFactory(FiltroDeValidacao.Criar);

api.MapEmitirToken();
api.MapFrota();
api.MapCargas();
api.MapAlocacao();

await app.RunAsync();

public partial class Program;
