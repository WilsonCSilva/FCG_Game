using FCG_Game.Model;

namespace FCG_Game.Repository.Interface
{
    public interface IJogoRepository
    {
        Task<IEnumerable<Jogo>> GetAllAsync();
        Task<Jogo> GetByIdAsync(int id);
        Task AddAsync(Jogo jogo);
        Task AddRangeAsync(IEnumerable<Jogo> jogos);
        Task UpdateAsync(Jogo jogo);
        Task DeleteAsync(int id);
    }
}
