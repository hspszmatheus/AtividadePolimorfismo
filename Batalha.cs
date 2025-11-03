using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtividadePolimorfismo
{
    public class Batalha
    {
        public void Iniciar(Personagem p1, Personagem p2)
        {
            Console.WriteLine($" ⚔️ Iniciando batalha entre {p1.Nome}  e {p2.Nome}");


            while (p1.EstaVivo() && p2.EstaVivo())
            {
                int danoP1 = p1.Atacar();
                p2.Defender(danoP1);
                if (!p2.EstaVivo())
                {
                    Console.WriteLine($"🏆 {p1.Nome} venceu!");
                    break;
                }

                int danoP2 = p2.Atacar();
                p1.Defender(danoP2);
                if (!p1.EstaVivo())
                {
                    Console.WriteLine($"🏆 {p2.Nome} venceu!");
                    break;
                }

                Console.WriteLine("-- - Próximo turno-- -");

            }
        }
    }
}
