using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtividadePolimorfismo
{
    public class HomuraAkemi : Personagem
    {
        public HomuraAkemi(string nome)
        {
            Nome = nome;
            Vida = 80;   
            Forca = 18;
            Defesa = 4;
        }

        // Homura substitui o ataque padrão
        public override int Atacar()
        {
            int danoTotal = base.Atacar(); // Chama o método padrão (Forca + d20)
            Console.WriteLine($"{Nome} ataca com seu arsenal! Dano: {danoTotal}");

            //pode parar o Tempo,Tem 25% de chance (1 em 4) de atacar novamente
            if (dado.Next(1, 5) == 1)
            {
                Console.WriteLine($"...{Nome} PARA O TEMPO E ATACA DE NOVO!");
                int danoExtra = base.Atacar();
                Console.WriteLine($"Ataque extra causou {danoExtra} de dano!");
                danoTotal += danoExtra;
            }

            return danoTotal;
        }
    }
}
