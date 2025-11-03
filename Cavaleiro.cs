using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtividadePolimorfismo
{
    public class Cavaleiro : Personagem
    {
        public Cavaleiro(string nome)
        {
            Nome = nome;
            Vida = 120;  
            Forca = 10;  
            Defesa = 10; 
        }

        public override int Atacar()
        {
            int dano = Forca + dado.Next(1, 21);
            Console.WriteLine($"{Nome} fez um ataque pesado com sua espada! Poder: {dano}");
            return dano;
        }

        // O Cavaleiro substitui a defesa padrão por uma melhor
        public override void Defender(int danoRecebido)
        {
            // Rola um d6 (dado de 6 faces) e soma na defesa
            int defesaExtra = dado.Next(1, 7);
            int defesaTotal = Defesa + defesaExtra;

            Console.WriteLine($"{Nome} ergueu seu escudo (Defesa: {Defesa} + {defesaExtra} extra)");

            // Calcula o dano final (igual à classe Personagem, mas com a defesaTotal)
            int danoFinal = Math.Max(danoRecebido - defesaTotal, 0);
            Vida -= danoFinal;
            Console.WriteLine($"{Nome} perdeu {danoFinal} de vida. Vida restante: {Vida}");
        }
    }
}
