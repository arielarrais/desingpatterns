using System;

namespace Bridge
{
    public class Culinaria: ICanal
    {
        public string Canal()
        {
            return string.Format("Sintonizado no canal de Culinaria");
        }

        public string Status()
        {
            return ("Voce está assitindo - Receita de bolo de laranja");
        }
    }
}
