using System;

using System;
using System.Collections.Generic;
//using System.Web.Script.Serialization;

namespace Singleton
{
    public sealed class Singleton
    {
        private static Singleton instancia = null;

        public static Singleton GetInstancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new Singleton();
                    Console.WriteLine("Bola em jogo!");
                }
                    

                return instancia;
            }
        }

        public void Mensagem(string msg)
        {
            Console.WriteLine(msg);
        }
    }

    class ProgramTESTE
    {
        //static void Main(string[] args)
        //{
        //    JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();

        //    string json = @"{ ""nome"" : ""Jose Carlos"", ""sobrenome"" : ""Macoratti"", ""email"": ""macoratti@yahoo.com"" }";

        //    dynamic resultado = serializer.DeserializeObject(json);

        //    Console.WriteLine("  ==  Resultado da leitura do arquivo JSON  == ");
        //    Console.WriteLine("");

        //    foreach (KeyValuePair<string, object> entry in resultado)
        //    {
        //        var key = entry.Key;
        //        var value = entry.Value as string;
        //        Console.WriteLine(String.Format("{0} : {1}", key, value));
        //    }

        //    Console.WriteLine("");
        //    Console.WriteLine(serializer.Serialize(resultado));
        //    Console.WriteLine("");
        //    Console.ReadKey();
        //}
    }
}
