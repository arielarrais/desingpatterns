using System;
using System.Collections.Generic;

namespace Flyweight
{
    public class Fabrica_Flyweight
    {
        private Dictionary<string, Tartaruga>
            lista_de_tartaruagas = new Dictionary<string, Tartaruga>();

        public Tartaruga GetTartaruga(string cor)
        {
            Tartaruga t = null;

            if(lista_de_tartaruagas.ContainsKey(cor))
            {
                t = lista_de_tartaruagas[cor];
            }
            else
            {
                switch(cor)
                {
                    case "azul":     t = new Azul(); break;
                    case "verde":    t = new Verde(); break;
                    case "vermelha": t = new Vermelha(); break;
                    case "laranja":  t = new Laranja(); break;
                }

                lista_de_tartaruagas.Add(cor, t);
            }

            return t;
        }
    }
}
