using System.Security.Cryptography;
using System.Text.Json;
using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos.Cargas;
using Mediator;

namespace FreteHub.Cargas.Features.PublicarCarga;

public sealed class PublicarCargaHandler(IRepositorioDeCargas cargas, TimeProvider relogio)
    : ICommandHandler<PublicarCargaCommand, PublicarCargaResult>
{
    public async ValueTask<PublicarCargaResult> Handle(PublicarCargaCommand comando, CancellationToken cancellationToken)
    {
        var pedido = new PedidoDePublicacao(comando.ChaveDeIdempotencia, Resumir(comando.Dados));

        // A repetição é reconhecida antes das regras: uma carga já publicada continua valendo
        // mesmo que a janela de coleta tenha começado nesse meio-tempo.
        var existente = await cargas.ObterPelaChaveAsync(comando.EmbarcadorId, pedido.Chave, cancellationToken);
        if (existente is not null)
        {
            return Repetir(existente, pedido);
        }

        var agora = relogio.GetUtcNow();
        var nova = Carga.Publicar(Guid.CreateVersion7(agora), comando.EmbarcadorId, pedido, Converter(comando.Dados), agora);
        var gravada = await cargas.AdicionarAsync(nova, new CargaPublicada(nova.Retratar()), cancellationToken);

        return gravada.Id == nova.Id
            ? new PublicarCargaResult(Responder(gravada), Repetida: false)
            : Repetir(gravada, pedido);
    }

    private static PublicarCargaResult Repetir(Carga existente, PedidoDePublicacao pedido) =>
        existente.NasceuDe(pedido)
            ? new PublicarCargaResult(Responder(existente), Repetida: true)
            : throw new ConflitoException("Esta Idempotency-Key já foi usada para publicar outra carga.");

    private static PublicarCargaResponse Responder(Carga carga) => new(carga.Id, carga.Status);

    private static string Resumir(PublicarCargaRequest dados) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(dados)));

    private static DadosDaCarga Converter(PublicarCargaRequest dados) => new(
        Converter(dados.Origem),
        Converter(dados.Destino),
        new Peso(dados.PesoKg),
        new Volume(dados.VolumeM3),
        dados.Tipo,
        new JanelaDeColeta(dados.JanelaDeColeta.Inicio!.Value, dados.JanelaDeColeta.Fim!.Value));

    private static Local Converter(LocalRequest local) =>
        new(local.Cidade, new Coordenada(local.Latitude!.Value, local.Longitude!.Value));
}
