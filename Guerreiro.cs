using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtividadePolimorfismo
{
    public class Guerreiro : Personagem
    {
        public Guerreiro(string nome) // construtor
        {
            Nome = nome;
            Vida = 100;
            Forca = 15;
            Defesa = 8;
        }

        public override int Atacar()
        {
            int baseAtaque = base.Atacar(); // palavrachave "base" chama o método da classe base (Personagem)
            Console.WriteLine($"{Nome} atacou com a espada {baseAtaque}");
            
            if (dado.Next(1, 11) > 8)
            {
                Console.WriteLine($"{Nome} desferiu um GOLPE CRÍTICO!");
                baseAtaque *= 2;
            }
            return baseAtaque;
        }
    }
}
