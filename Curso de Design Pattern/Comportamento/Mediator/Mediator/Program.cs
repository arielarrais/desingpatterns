using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator
{
    class Program
    {
        static void Main(string[] args)
        {
            MediatorConcret m = new MediatorConcret();

            ColegaConcret1 c1 = new ColegaConcret1(m);
            ColegaConcret2 c2 = new ColegaConcret2(m);

            m.Colega1 = c1;
            m.Colega2 = c2;

            c1.Enviar("Como voce está");
            c2.Enviar("Bem, obrigado");

            Console.ReadKey();
        }
    }
}
