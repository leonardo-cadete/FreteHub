using System.Text.Json.Serialization;
using FreteHub.Api.Autenticacao;
using FreteHub.Api.Banco;
using FreteHub.Api.Documentacao;
using FreteHub.Api.Erros;
using FreteHub.Api.Features.EmitirToken;
using FreteHub.Api.Observabilidade;
using FreteHub.Api.Validacao;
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
    opcoes.Assemblies = [typeof(Program), typeof(ModuloFrota)];
});
builder.Services.AddValidacao(typeof(Program).Assembly, typeof(ModuloFrota).Assembly);
builder.Services.ConfigureHttpJsonOptions(opcoes =>
    opcoes.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

builder.Services.AddFrota();
builder.Services.AddHostedService<AplicadorDeMigrations<FrotaDbContext>>();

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

await app.RunAsync();

public partial class Program;
