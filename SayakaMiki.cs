using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtividadePolimorfismo
{
    public class SayakaMiki : Personagem
    {
        public SayakaMiki(string nome)
        {
            Nome = nome;
            Vida = 100;  
            Forca = 14;  
            Defesa = 8;  
        }

        // Sayaka modifica o método de defesa
        public override void Defender(int danoRecebido)
        {
            base.Defender(danoRecebido);

            //Regeneração Milagrosam, se ela ainda estiver viva após o golpe...
            if (this.EstaVivo())
            {
                // Ela se cura (rola um d6 + 2)
                int cura = dado.Next(1, 7) + 2;
                Vida += cura; // Adiciona a cura à vida
                Console.WriteLine($"{Nome} ignora a dor e se regenera, curando {cura} de vida!");
                Console.WriteLine($"Vida atual de {Nome}: {Vida}");
            }
        }
    }
}
