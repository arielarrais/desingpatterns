using System;

namespace AbstractFactory
{
    public class CarroLuxoFactory : CarroFactory
    {
        public override Roda montaRoda()
        {
            return new RodaLigaLeve();
        }

        public override Som montarSom()
        {
            return new BluetoohPlayer();
        }
    }
}
