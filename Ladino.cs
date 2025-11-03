using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtividadePolimorfismo
{
    public class Ladino : Personagem
    {
        public Ladino(string nome)
        {
            Nome = nome;
            Vida = 90;
            Forca = 12;
            Defesa = 6; 
        }

        public override int Atacar()
        {
            int dano = Forca + dado.Next(1, 21);
            Console.WriteLine($"{Nome} fez um ataque surpresa (Punhalada) com poder {dano}!");
            return dano;
        }

        // O Ladino modifica a defesa padrão
        public override void Defender(int danoRecebido)
        {
           
            if (dado.Next(1, 5) == 1) // Rola um "d4", se cair 1, ele esquiva.
            {
                Console.WriteLine($"{Nome} se esquivou e não recebeu dano!"); // Não subtrai vida
                Console.WriteLine($"{Nome} continua com {Vida} de vida.");
            }
            else
            {
                // Se falhar na esquiva, ele usa a defesa padrão
                Console.WriteLine($"{Nome} não conseguiu esquivar...");
                base.Defender(danoRecebido); // Chama o método Defender() da classe Personagem
            }
        }
    }
}
