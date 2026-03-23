using System;

namespace Bridge
{
    public class SmartTv
    {
        //Aqui temos pontes (Bridge). No program chama essa interface e passamos para ela o objeto.

        public ICanal canal_atual { get; set; }
        public void ExibeSCanalSintonizado()
        {
            if (canal_atual != null)
                Console.WriteLine(canal_atual.Canal());
            else
                Console.WriteLine("Por favor, selecione um canal!");
        }

        public void PlayTv()
        {
            if (canal_atual != null)
                Console.WriteLine(canal_atual.Status());
            else
                Console.WriteLine("Por favor, selecione um canal para assistir algo!");
        }
    }
}
