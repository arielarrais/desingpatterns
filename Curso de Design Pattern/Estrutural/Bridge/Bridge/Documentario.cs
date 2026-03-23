using System;

namespace Bridge
{
    public class Documentario: ICanal
    {
        public string Canal()
        {
            return string.Format("Sintonizado no canal de Documentários");
        }

        public string Status()
        {
            return ("Voce está assitindo - A origem de tudo");
        }
    }
}
