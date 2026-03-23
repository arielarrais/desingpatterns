using System;

namespace Decorator
{
    class Program
    {
        static void Main(string[] args)
        {
            //Criar um livro
            Livro livro = new Livro("João", "DesignPattners", 10);
            livro.Exibe();

            //Criar um Video
            Video video = new Video("Rodrigo", "Video Aulas Avançadas", 25, 3);
            video.Exibe();

            //Vou emprestar um videop e mostrar na tela
            Console.WriteLine("\nEmprestando um video: ");

            Emprestado emprestado = new Emprestado(video);
            emprestado.EmprestarItem("Carlos");
            emprestado.EmprestarItem("Maria");

            emprestado.Exibe();

            Console.WriteLine("\nDevolvendo um video: ");

            emprestado.DevolverItem("Carlos");
            emprestado.Exibe();

            Console.ReadKey();
        }
    }
}
