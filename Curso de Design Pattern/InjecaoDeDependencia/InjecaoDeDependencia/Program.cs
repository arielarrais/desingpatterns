using System;

namespace InjecaoDeDependencia
{
    class Program
    {
        static void Main(string[] args)
        {
            EnderecoA endA = new EnderecoA();
            endA.Rua = "Rua Endereço A";
            endA.Numero = 1;

            EnderecoB endB = new EnderecoB();
            endB.Cidade = "São Paulo";
            endB.UF = "SP";

            Empresa empresa1 = new Empresa(endA);
            Empresa empresa2 = new Empresa(endB);
        }
    }
}
