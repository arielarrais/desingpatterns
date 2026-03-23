using System;

namespace AbstractFactory
{
    public class CarroPopularFactory : CarroFactory
    {
        public override Roda montaRoda()
        {
            return new RodaSimples();
        }

        public override Som montarSom()
        {
            return new CDPlayer();
        }
    }
}
