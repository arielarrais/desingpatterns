using System;

namespace Mediator
{
    public abstract class Colega
    {
        protected Mediator mediador;

        public Colega(Mediator mediador)
        {
            this.mediador = mediador;
        }
    }
}
