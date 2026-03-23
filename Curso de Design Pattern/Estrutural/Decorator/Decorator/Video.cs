using System;

namespace Decorator
{
    public class Video : ItemBiblioteca
    {
        public string Diretor { get; set; }
        public string Titulo { get; set; }
        public int MinutosDuracao { get; set; }

        public Video(string diretor, string titulo, int minutosDuracao, int numcopias)
        {
            this.Diretor = diretor;
            this.Titulo = titulo;
            this.MinutosDuracao = minutosDuracao;
            this.NumerosCopias = numcopias;
        }

        public override void Exibe()
        {
            Console.WriteLine("\nVideo ----");
            Console.WriteLine("Diretor: " + this.Diretor);
            Console.WriteLine("Titulo: " + this.Titulo);
            Console.WriteLine("Duração: " + this.MinutosDuracao);
            Console.WriteLine("#Copias: " + this.NumerosCopias);
        }
    }
}
