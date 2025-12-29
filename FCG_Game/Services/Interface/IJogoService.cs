using FCG_Game.Model;

namespace FCG_Game.Services.Interface
{
    public interface IJogoService
    {
        Task<IEnumerable<Jogo>> ListarJogosAsync();
        Task<Jogo?> BuscarPorIdAsync(int id);
        Task CriarJogoAsync(Jogo jogo);
        Task AtualizarJogoAsync(Jogo jogo);
        Task RemoverJogoAsync(int id);
    }
}
