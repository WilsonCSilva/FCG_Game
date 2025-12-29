using FCG_Game.Model;

namespace FCG_Game.Data
{
    public static class SeedData
    {
        public static IEnumerable<Jogo> GetJogos()
        {
            var jogos = new List<Jogo>
            {
                new Jogo{Nome = "Grand Theft Auto VI",Descricao = "O aguardado próximo capítulo da icônica série de mundo aberto. Ação e aventura no sul da Flórida.",Preco = 349.90m,Categoria = "Ação/Aventura",DataLancamento = new DateTime(2024, 11, 15)},
                new Jogo{Nome = "Call of Duty: Black Ops Gulf War",Descricao = "Novo título da franquia Call of Duty focado em uma narrativa de guerra fria.",Preco = 300.00m,Categoria = "Tiro (FPS)",DataLancamento = new DateTime(2024, 10, 25)},
                new Jogo{Nome = "EA Sports FC 25",Descricao = "A mais recente iteração do simulador de futebol mais popular do mundo.",Preco = 329.99m,Categoria = "Esporte",DataLancamento = new DateTime(2024, 9, 27)},
                new Jogo{Nome = "Pokémon Legends: Z-A",Descricao = "Um novo jogo Pokémon que se passa inteiramente na Cidade de Lumiose.",Preco = 299.00m,Categoria = "RPG",DataLancamento = new DateTime(2024, 12, 10)},
                new Jogo{Nome = "Hogwarts Legacy",Descricao = "RPG de mundo aberto ambientado no universo Harry Potter, sucesso de vendas desde 2023.",Preco = 250.00m,Categoria = "RPG de Ação",DataLancamento = new DateTime(2023, 2, 10)},
                new Jogo{Nome = "Elden Ring",Descricao = "RPG de fantasia sombria aclamado pela crítica, conhecido por sua dificuldade e mundo vasto.",Preco = 299.90m,Categoria = "RPG de Ação",DataLancamento = new DateTime(2022, 2, 25)},
                new Jogo{Nome = "Dragon Age: Dreadwolf",Descricao = "O próximo capítulo da famosa série Dragon Age. Um RPG épico de fantasia.",Preco = 299.99m,Categoria = "RPG",DataLancamento = new DateTime(2024, 7, 18)},
                new Jogo{Nome = "Mario Kart 8 Deluxe",Descricao = "O jogo de corrida de kart mais vendido da Nintendo Switch, mantendo vendas altas.",Preco = 299.00m,Categoria = "Corrida",DataLancamento = new DateTime(2017, 4, 28)},
                new Jogo{Nome = "The Sims 5 (Project Rene)",Descricao = "A nova geração do simulador de vida The Sims, com mais ferramentas de construção.",Preco = 200.00m,Categoria = "Simulação",DataLancamento = new DateTime(2024, 4, 10)},
                new Jogo{Nome = "Palworld",Descricao = "Aventura de sobrevivência com elementos de coleta de monstros, grande sucesso de 2024.",Preco = 88.90m,Categoria = "Sobrevivência/Ação",DataLancamento = new DateTime(2024, 1, 19)}
            };
            return jogos;
        }
    }
}