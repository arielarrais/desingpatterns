using System;

namespace Adapter
{
    //é o nosso Adaptee - ou seja ele é o objeto que será adaptado.

    public class RoboInimigo
    {
        Random gerador = new Random();

        public void EsmagarComMaos()
        {
            int DanoAtaque = this.gerador.Next(10) + 1;
            Console.WriteLine("O robo Inimigo causou " + DanoAtaque + " de dano com o ataque Esmagar com as mãos");
        }

        public void AndarFrente()
        {
            int movimento = this.gerador.Next(10) + 1;
            Console.WriteLine("O robo Inimigo andou " + movimento + " passos para frente!");
        }

        public void RagirContraHumano(String piloto)
        {
            Console.WriteLine("O Robo Inimigo vai contra " + piloto);
        }
    }
}
