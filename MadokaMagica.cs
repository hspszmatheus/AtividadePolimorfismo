using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtividadePolimorfismo
{
    public class MadokaMagica : Personagem
    {
        public MadokaMagica(string nome)
        {
            Nome = nome;
            Vida = 90;
            Forca = 16;
            Defesa = 10;
        }

        public override int Atacar()
        {
            // Rola um d20. Se cair '1' hit kill
            if (dado.Next(1, 4) == 1)
            {
                Console.WriteLine($"!!! {Nome} concentra todo o seu poder em uma única flecha !!!");
                Console.WriteLine("✨ UMA LUZ OFUSCANTE PREENCHE O CAMPO DE BATALHA ✨");              
                return 99999;  // Retornamos um valor tão alto que nenhum personagem sobreviverá.
            }
            else
            {     
                int danoNormal = base.Atacar();
                Console.WriteLine($"{Nome} dispara uma flecha mágica! Dano: {danoNormal}");
                return danoNormal;
            }
        }
    }
}
