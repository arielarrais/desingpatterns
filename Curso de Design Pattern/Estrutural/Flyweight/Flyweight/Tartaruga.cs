using System;

namespace Flyweight
{
    public abstract class Tartaruga
    {
        //Caracteristicas que não vão mudar
        protected string condicao;
        protected string acao;
        
        //Caracteristicas que vão mudar
        public string cor { get; set; }

        public abstract void Mostra(string cor);
    }
}
