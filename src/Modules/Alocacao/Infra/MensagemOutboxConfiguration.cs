using FreteHub.Contracts.Comum;
using FreteHub.Contracts.Comum.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreteHub.Alocacao.Infra;

internal sealed class MensagemOutboxConfiguration : IEntityTypeConfiguration<MensagemOutbox>
{
    public void Configure(EntityTypeBuilder<MensagemOutbox> mensagem)
    {
        mensagem.Property(m => m.Tipo).HasMaxLength(100);
        mensagem.Property(m => m.Conteudo).HasColumnType("jsonb");
        mensagem.Property(m => m.CorrelacaoId).HasMaxLength(Correlacao.TamanhoMaximo);

        // O despachante só procura pendentes: o índice ignora o histórico já processado.
        mensagem.HasIndex(m => m.Id).HasFilter("processado_em IS NULL").HasDatabaseName("ix_outbox_pendentes");
    }
}
