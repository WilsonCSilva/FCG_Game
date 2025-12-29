using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FCG_Game.Model;

namespace FCG_Game.Configurations
{
    public class JogoConfiguration : IEntityTypeConfiguration<Jogo>
    {
        public void Configure(EntityTypeBuilder<Jogo> builder)
        {
            builder.ToTable("Jogo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnOrder(0).HasColumnType("int").UseIdentityColumn();
            builder.Property(x => x.Nome).HasColumnOrder(1).HasColumnType("varchar(250)").IsRequired();
            builder.Property(x => x.Descricao).HasColumnOrder(2).HasColumnType("varchar(500)").IsRequired();
            builder.Property(x => x.Preco).HasColumnOrder(3).HasColumnType("decimal(10,2)").IsRequired();
            builder.Property(x => x.Categoria).HasColumnOrder(4).HasColumnType("varchar(250)").IsRequired();
            builder.Property(x => x.DataLancamento).HasColumnOrder(5).HasColumnType("datetime").IsRequired();
        }
    }
}