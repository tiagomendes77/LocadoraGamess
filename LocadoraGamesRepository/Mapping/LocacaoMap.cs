using LocadoraGamesDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocadoraGamesRepository.Mapping
{
    public class LocacaoMap : IEntityTypeConfiguration<Locacao>
    {
        public void Configure(EntityTypeBuilder<Locacao> builder)
        {
            builder.ToTable("locacao", t =>
            {
                t.HasCheckConstraint("ck_locacao_data_prevista", "data_prevista_devolucao >= data_locacao");
                t.HasCheckConstraint("ck_locacao_data_devolucao", "data_devolucao IS NULL OR data_devolucao >= data_locacao");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("id_locacao");

            builder.Property(x => x.ClienteId)
                .HasColumnName("id_cliente")
                .IsRequired();

            builder.Property(x => x.FuncionarioId)
                .HasColumnName("id_funcionario")
                .IsRequired();

            builder.Property(x => x.DataLocacao)
                .HasColumnName("data_locacao")
                .HasColumnType("date")
                .IsRequired();

            builder.Property(x => x.DataPrevistaDevolucao)
                .HasColumnName("data_prevista_devolucao")
                .HasColumnType("date")
                .IsRequired();

            builder.Property(x => x.DataDevolucao)
                .HasColumnName("data_devolucao")
                .HasColumnType("date")
                .IsRequired(false);

            builder.HasOne(x => x.Cliente)
                .WithMany()
                .HasForeignKey(x => x.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Funcionario)
                .WithMany()
                .HasForeignKey(x => x.FuncionarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Itens)
                .WithOne(x => x.Locacao)
                .HasForeignKey(x => x.LocacaoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class ItemLocacaoMap : IEntityTypeConfiguration<ItemLocacao>
    {
        public void Configure(EntityTypeBuilder<ItemLocacao> builder)
        {
            builder.ToTable("item_locacao", t =>
            {
                t.HasCheckConstraint("ck_item_locacao_valor_diaria", "valor_diaria > 0");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("id_item_locacao");

            builder.Property(x => x.LocacaoId)
                .HasColumnName("id_locacao")
                .IsRequired();

            builder.Property(x => x.ProdutoId)
                .HasColumnName("id_produto")
                .IsRequired();

            builder.Property(x => x.ValorDiaria)
                .HasColumnName("valor_diaria")
                .HasColumnType("numeric(10,2)")
                .IsRequired();

            builder.HasIndex(x => new { x.LocacaoId, x.ProdutoId })
                .IsUnique();

            builder.HasOne(x => x.Locacao)
                .WithMany(x => x.Itens)
                .HasForeignKey(x => x.LocacaoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Produto)
                .WithMany()
                .HasForeignKey(x => x.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
