using System;

namespace Adapter
{
    //é o nosso Adapter - o adaptador do objeto Robo com Tanque
    public class RoboInimigoAdapter : IAtaqueInimigo
    {
        RoboInimigo robo;

        //Passa para o método construtor o robo que será adaptado(nooso Adaptee).
        public RoboInimigoAdapter(RoboInimigo novo_robo)
        {
            this.robo = novo_robo;
        }

        public void ArmaFogo()
        {
            this.robo.EsmagarComMaos();
        }

        public void Movimenta()
        {
            this.robo.AndarFrente();
        }

        public void Pilotar(string piloto)
        {
            this.robo.RagirContraHumano(piloto);
        }
    }
}
