using System;

namespace AbstractFactory
{
    public class ExecutaAbstractFactory
    {
        public static Carro MontarCarro(String tipo)
        {
            CarroFactory cf = null;

            switch(tipo)
            {
                case "luxo":
                    cf = new CarroLuxoFactory();
                    break;
                case "popular":
                    cf = new CarroPopularFactory();
                    break;
            }

            Carro carro = new Carro();
            carro.roda = cf.montaRoda();
            carro.som = cf.montarSom();
            return carro;
        }
    }
}
