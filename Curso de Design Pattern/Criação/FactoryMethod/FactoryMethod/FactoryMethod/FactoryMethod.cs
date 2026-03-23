using System;

namespace FactoryMethod
{
    public class FactoryMethod
    {
        public IPersonagem Escolher_Personagem(string personagem)
        {
            switch(personagem)
            {
                case "Liu Kang": return new LiuKang();
                case "SubZero": return new LiuKang();
                case "Scorpion": return new LiuKang();
                default: return null;
            }
        }
    }
}
