using System;

namespace Composite
{
    class Program
    {
        static void Main(string[] args)
        {
            Composite root = new Composite("ROOT");
            root.Add(new Folha("Folha A"));
            root.Add(new Folha("Folha B"));

            Composite comp = new Composite("Composite X");
            comp.Add(new Folha("Folha XA"));
            comp.Add(new Folha("Folha XB"));

            root.Add(comp);
            root.Add(new Folha("Folha C"));

            Folha folha = new Folha("Folha D");
            root.Add(folha);
            root.Remover(folha);


            root.Mostrar(1);

            Console.ReadKey();
        }
    }
}
