using FreteHub.Api.Autenticacao;
using FreteHub.Api.Banco;
using FreteHub.Api.Documentacao;
using FreteHub.Api.Erros;
using FreteHub.Api.Features.EmitirToken;
using FreteHub.Api.Observabilidade;
using FreteHub.Api.Validacao;
using FreteHub.Cargas;
using FreteHub.Cargas.Infra;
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
    opcoes.Assemblies = [typeof(Program), typeof(ModuloFrota), typeof(ModuloCargas)];
});
builder.Services.AddValidacao(typeof(Program).Assembly, typeof(ModuloFrota).Assembly, typeof(ModuloCargas).Assembly);
builder.Services.AddFormatoJson();

builder.Services.AddFrota();
builder.Services.AddCargas();
builder.Services.AddHostedService<AplicadorDeMigrations<FrotaDbContext>>();
builder.Services.AddHostedService<AplicadorDeMigrations<CargasDbContext>>();

var app = builder.Build();

app.UseMiddleware<CorrelacaoMiddleware>();
app.UseSerilogRequestLogging();
app.UseTratamentoDeErros();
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

await app.RunAsync();

public partial class Program;
