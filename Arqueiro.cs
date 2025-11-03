using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtividadePolimorfismo
{
    public class Arqueiro : Personagem
    {
        public Arqueiro(string nome)
        {
            Nome = nome;
            Vida = 85;   
            Forca = 18;  
            Defesa = 5; 
        }

        public override int Atacar()
        {
            int rolagem = dado.Next(1, 21);

            if (rolagem < 5) // Se a rolagem for menor que 5 (um erro), ele tenta de novo
            {
                Console.WriteLine($"{Nome} errou o primeiro disparo e tentou de novo!");
                rolagem = dado.Next(1, 21); // Rola novamente
            }

            int dano = Forca + rolagem;
            Console.WriteLine($"{Nome} disparou uma flecha precisa com poder {dano}!");
            return dano;
        }
    }
}
