using FCG_Game.Model;
using FCG_Game.Repository.Interface;
using FCG_Game.Services.Interface;

namespace FCG_Game.Services
{
    public class JogoService : IJogoService
    {
        private readonly IJogoRepository _repo;
        public JogoService(IJogoRepository repo) => _repo = repo;

        public Task<IEnumerable<Jogo>> ListarJogosAsync() => _repo.GetAllAsync();
        public Task<Jogo?> BuscarPorIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task CriarJogoAsync(Jogo jogo) => _repo.AddAsync(jogo);
        public Task AtualizarJogoAsync(Jogo jogo) => _repo.UpdateAsync(jogo);
        public Task RemoverJogoAsync(int id) => _repo.DeleteAsync(id);
    }
}
