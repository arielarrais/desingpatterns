using System;

namespace AbstractFactory
{
    public abstract class CarroFactory
    {
        public abstract Roda montaRoda();
        public abstract Som montarSom();
    }
}
