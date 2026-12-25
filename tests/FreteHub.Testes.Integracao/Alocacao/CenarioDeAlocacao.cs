using FreteHub.Alocacao.Domain;
using FreteHub.Contracts.Eventos.Cargas;
using FreteHub.Contracts.Eventos.Frota;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Testes.Integracao.Alocacao;

/// <summary>Cria veículos e cargas direto na Alocação, pelos eventos, sem depender do outbox.</summary>
public static class CenarioDeAlocacao
{
    public static async Task<Guid> CriarVeiculoAsync(
        this FreteHubApi api,
        decimal pesoKg = 10_000,
        decimal volumeM3 = 50,
        TipoDeVeiculo tipo = TipoDeVeiculo.Sider,
        bool ativo = true)
    {
        var retrato = new RetratoDoVeiculo(Guid.NewGuid(), 1, tipo, pesoKg, volumeM3, -23.55, -46.63, ativo);
        await api.EntregarAsync(new VeiculoCadastrado(retrato));

        return retrato.VeiculoId;
    }

    public static async Task<Guid> CriarCargaAsync(this FreteHubApi api, decimal pesoKg = 1_000, decimal volumeM3 = 5)
    {
        var retrato = new RetratoDaCarga(Guid.NewGuid(), TipoDeCarga.Seca, pesoKg, volumeM3, -12.54, -55.72);
        await api.EntregarAsync(new CargaPublicada(retrato));

        return retrato.CargaId;
    }

    public static Task<Medida> ReservadoNoVeiculoAsync(this FreteHubApi api, Guid veiculoId) =>
        api.LerDaAlocacaoAsync(alocacao => alocacao.Veiculos
            .Where(veiculo => veiculo.Id == veiculoId)
            .Select(veiculo => veiculo.Reservado)
            .SingleAsync(TestContext.Current.CancellationToken));

    public static Task<int> AlocacoesAtivasAsync(this FreteHubApi api, Guid veiculoId) =>
        api.LerDaAlocacaoAsync(alocacao => alocacao.Alocacoes
            .CountAsync(a => a.VeiculoId == veiculoId && a.Status == StatusDaAlocacao.Ativa, TestContext.Current.CancellationToken));
}
