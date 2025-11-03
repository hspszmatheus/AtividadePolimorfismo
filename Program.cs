namespace AtividadePolimorfismo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Personagem guerreiro = new Guerreiro("Thorin");
            Personagem mago = new Mago("Merlin");

            //var batalha = new Batalha();
            //batalha.Iniciar(guerreiro, mago);

            Personagem Cavaleiro = new Cavaleiro("Luan");
            Personagem Arqueiro = new Arqueiro("Vinicius");
            Personagem Ladino = new Ladino("Kauã");
            Personagem Sayaka = new SayakaMiki("Duda");
            Personagem Homura = new HomuraAkemi("Bianca");
            Personagem MadokaMagica = new MadokaMagica("Matheus");

            FreeForAll freeForAll = new FreeForAll();
            // lista de personagens para o FreeForAll
            List<Personagem> combatentes = new List<Personagem>
            {
                Cavaleiro,
                Arqueiro,
                Ladino,
                Sayaka,
                Homura,
                MadokaMagica
            };
            freeForAll.Iniciar(combatentes);
            freeForAll.ExibirRanking();

        }
    }
}
