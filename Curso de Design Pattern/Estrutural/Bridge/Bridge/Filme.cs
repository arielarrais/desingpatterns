using System;

namespace Bridge
{
    public class Filme : ICanal
    {
        public string Canal()
        {
            return string.Format("Sintonizado no canal de filmes");
        }

        public string Status()
        {
            return ("Voce está assitindo - Os Vingadores");
        }
    }
}
