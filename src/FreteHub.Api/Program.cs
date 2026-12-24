using FreteHub.Api.Observabilidade;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(log => log.ReadFrom.Configuration(builder.Configuration));
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseMiddleware<CorrelacaoMiddleware>();
app.UseSerilogRequestLogging();

app.MapHealthChecks("/health");

await app.RunAsync();

public partial class Program;
