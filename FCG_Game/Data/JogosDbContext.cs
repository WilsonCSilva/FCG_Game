using Microsoft.EntityFrameworkCore;
using FCG_Game.Model;
using FCG_Game.Configurations;

namespace FCG_Game.Data
{
    public class JogosDbContext : DbContext
    {
        public JogosDbContext(DbContextOptions<JogosDbContext> options) : base(options) { }

        public DbSet<Jogo> Jogos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new JogoConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}
