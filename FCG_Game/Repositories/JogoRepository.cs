using FCG_Game.Data;
using FCG_Game.Model;
using FCG_Game.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace FCG_Game.Repositories
{
    public class JogoRepository : IJogoRepository
    {
        private readonly JogosDbContext _context;
        public JogoRepository(JogosDbContext context) => _context = context;

        public async Task<IEnumerable<Jogo>> GetAllAsync() =>  await _context.Jogos.ToListAsync();
        public async Task<Jogo> GetByIdAsync(int id) => await _context.Jogos.FindAsync(id);
        public async Task AddAsync(Jogo jogo)
        {
            _context.Jogos.Add(jogo);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Jogo jogo)
        {
            _context.Jogos.Update(jogo);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var jogo = await _context.Jogos.FindAsync(id);
            if (jogo != null)
            {
                _context.Jogos.Remove(jogo);
                await _context.SaveChangesAsync();
            }
        }
        public async Task AddRangeAsync(IEnumerable<Jogo> jogos)
        {
            await _context.Jogos.AddRangeAsync(jogos);
            await _context.SaveChangesAsync();
        }
    }
}
