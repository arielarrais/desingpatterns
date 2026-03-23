using System;

namespace Command
{
    class Program
    {
        static void Main(string[] args)
        {
            Receiver receiver = new Receiver();

            //Responsavel por saber quem vai executar o metodo de quem
            Command command = new ConcreteCommand(receiver);
            Invoker invoker = new Invoker();

            invoker.SetCommand(command);

            //Concentra a exeutação de tudo dentro do Invoker
            invoker.ExecuteCommand();

            Console.ReadKey();
        }
    }
}
