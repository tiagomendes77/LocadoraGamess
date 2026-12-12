using LocadoraGamesDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocadoraGamesRepository.Mapping
{
    public class ProdutoMap : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            builder.ToTable("produto", t =>
            {
                t.HasCheckConstraint("ck_produto_tipo", "tipo IN ('JOGO', 'CONSOLE')");
                t.HasCheckConstraint("ck_produto_valor_diaria", "valor_diaria > 0");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("id_produto");

            builder.Property(x => x.Nome)
                .HasColumnName("nome")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Tipo)
                .HasColumnName("tipo")
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(x => x.ValorDiaria)
                .HasColumnName("valor_diaria")
                .HasColumnType("numeric(10,2)")
                .IsRequired();
        }
    }
}
