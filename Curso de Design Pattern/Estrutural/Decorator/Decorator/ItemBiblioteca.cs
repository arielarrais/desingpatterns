using System;


namespace Decorator
{
    public abstract class ItemBiblioteca
    {
        public int NumerosCopias { get; set; }
        public abstract void Exibe();
    }
}
