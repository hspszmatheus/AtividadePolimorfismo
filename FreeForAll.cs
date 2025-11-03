using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtividadePolimorfismo
{
    public class FreeForAll
    {
        protected Random dado = new Random();
        //lista de eliminados para o ranking final
        public List<Personagem> rankingDeEliminados { get; protected set; }

        public FreeForAll()
        {
            rankingDeEliminados = new List<Personagem>();
        }

        public void Iniciar(List<Personagem> combatentes)
        {
            Console.WriteLine("--- 👑 COMEÇA A BATALHA CAMPAL! 👑 ---");
            foreach (var p in combatentes)
            {
                Console.WriteLine($" > {p.Nome} entra na arena!");
            }
            Console.WriteLine("--------------------------------------");

            // lista os persoagens vivos para verificação
            List<Personagem> vivos = new List<Personagem>(combatentes);
            int turno = 1;

            while (vivos.Count > 1)
            {
                Console.WriteLine($"\n--- ⚔️ TURNO {turno} ⚔️ ---");
                Console.WriteLine($"Sobreviventes: {vivos.Count}");

                for (int i = vivos.Count - 1; i >= 0; i--)
                {
                    if (i >= vivos.Count) continue;

                    Personagem atacante = vivos[i];
                    List<Personagem> alvos = vivos.Where(p => p != atacante).ToList();

                    if (alvos.Count == 0)
                    {
                        break;
                    }

                    int indiceAlvo = dado.Next(0, alvos.Count);
                    Personagem defensor = alvos[indiceAlvo];

                    Console.WriteLine($"\n{atacante.Nome} (Vida: {atacante.Vida}) ataca {defensor.Nome} (Vida: {defensor.Vida})!");
                    int dano = atacante.Atacar();
                    defensor.Defender(dano);

                    if (!defensor.EstaVivo())
                    {
                        Console.WriteLine($"💀 {defensor.Nome} foi derrotado!");

                        //adiciona quem perda a lista de ranking
                        rankingDeEliminados.Add(defensor);

                        vivos.Remove(defensor);
                    }
                }
                turno++;
            }

            if (vivos.Count == 1)
            {
                //adiciona o vencedor ao final do ranking para contagem correta
                rankingDeEliminados.Add(vivos[0]);

                Console.WriteLine("\n--- FIM DA BATALHA ---");
                Console.WriteLine($"🏆 O GRANDE VENCEDOR É {vivos[0].Nome}! 🏆");
            }
            else
            {
                Console.WriteLine("\n--- FIM DA BATALHA ---");
                Console.WriteLine("A batalha terminou em empate. Não há sobreviventes.");
            }
        }
        public void ExibirRanking()
        {
            Console.WriteLine("\n\n--- 🏆 RANKING FINAL DA BATALHA 🏆 ---");

            // Verifica se a batalha já rodou e tem um ranking
            if (rankingDeEliminados.Count == 0)
            {
                Console.WriteLine("A batalha ainda não foi iniciada ou não houve ranking.");
                return;
            }
            // Precisamos criar uma copia da lista para inverter, senão vamos bagunçar o ranking original
            List<Personagem> rankingInvertido = new List<Personagem>(rankingDeEliminados);
            rankingInvertido.Reverse();

            string[] medalhas = { "🥇 1º Lugar:", "🥈 2º Lugar:", "🥉 3º Lugar:" };

            for (int i = 0; i < rankingInvertido.Count; i++)
            {
                if (i < medalhas.Length)
                {
                    Console.WriteLine($"{medalhas[i]} {rankingInvertido[i].Nome}");
                }
                else
                {
                    Console.WriteLine($" {i + 1}º Lugar: {rankingInvertido[i].Nome}");
                }
            }
        }
    }
}