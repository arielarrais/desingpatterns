using System;

namespace Builder
{
    class Program
    {
        static void Main(string[] args)
        {
            //Cria o Fabricante
            Fabricante fabricante = new Fabricante();

            //Permite que classe Builder esteja pronta
            ICelular celularBuilder = null;

            //Agora vamos criar um telefone Android
            celularBuilder = new IphoneBuilder();
            fabricante.Construtor(celularBuilder);

            //Console.WriteLine("Um novo celular foi construido: \n\n{0}", celularBuilder.Celular.Nome.ToString());
            Console.WriteLine("Celular Fabricado: " + celularBuilder.Celular.nome);
            Console.WriteLine("Camera: " + celularBuilder.Celular.camera);
            Console.WriteLine("Bateria: " + celularBuilder.Celular.bateria);
            Console.WriteLine("Sistema Operacional: " + celularBuilder.Celular.sistema);
            Console.WriteLine("Tela: " + celularBuilder.Celular.tela);

            Console.ReadKey();
        }
    }
}
