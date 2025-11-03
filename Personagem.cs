using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtividadePolimorfismo
{
    public class Personagem
    {
        public string Nome { get; protected set; } // protected set para permitir modificação em classes derivadas
        public int Vida { get; protected set; }
        public int Forca { get; protected set; }
        public int Defesa { get; protected set; }
        protected Random dado = new Random();

        public virtual int Atacar()
        {
            return Forca + dado.Next(1, 21);
        }

        public virtual void Defender(int danoRecebido)
        {
            int danoFinal = Math.Max(danoRecebido - Defesa, 0);
            Vida -= danoFinal;
            Console.WriteLine($"{Nome} perdeu {danoFinal} de vida. Vida restante: {Vida}");
        }

        public bool EstaVivo() => Vida > 0;
    }
}

