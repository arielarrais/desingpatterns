using System;
using System.Collections.Generic;

namespace Decorator
{
    public class Emprestado : Decorator
    {
        //É o Decorador concreto

        protected List<string> emprestados = new List<string>();

        public Emprestado(ItemBiblioteca itemBiblioteca) : base(itemBiblioteca)
        {

        }

        public void EmprestarItem(string nome)
        {
            this.emprestados.Add(nome);
            this.itemBiblioteca.NumerosCopias--;
        }

        public void DevolverItem(string nome)
        {
            this.emprestados.Remove(nome);
            this.itemBiblioteca.NumerosCopias++;
        }

        public override void Exibe()
        {
            base.Exibe();

            foreach (string item in this.emprestados)
            {
                Console.WriteLine("Emprestado: " + item);
            }
        }
    }
}
