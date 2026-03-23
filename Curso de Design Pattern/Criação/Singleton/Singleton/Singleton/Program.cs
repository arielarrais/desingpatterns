using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Runtime.Serialization.Json;
using System.Linq;

using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;


namespace Singleton
{
    class Program
    {
        static void Main(string[] args)
        {
            //BolaSemSingleton jogador_1 = new BolaSemSingleton();
            //Singleton jogador_1 = Singleton.GetInstancia;
            //jogador_1.Mensagem("Jogador 1 : A bolda esta comigo no meio do campo.");

            ////BolaSemSingleton jogador_2 = new BolaSemSingleton();
            //Singleton jogador_2 = Singleton.GetInstancia;
            //jogador_2.Mensagem("Jogador 2 : Recebeu a bola.");

            ////BolaSemSingleton jogador_3 = new BolaSemSingleton();
            //Singleton jogador_3 = Singleton.GetInstancia;
            //jogador_3.Mensagem("Jogador 3 : recebeu o lançamento na linda de fundo.");

            //Console.ReadKey();



            string json = @"{""status"":""success"",""data"":[{""id"":""1"",""employee_name"":""Tiger Nixon"",""employee_salary"":""320800"",""employee_age"":""61"",""profile_image"":""""},{""id"":""2"",""employee_name"":""Garrett Winters"",""employee_salary"":""170750"",""employee_age"":""63"",""profile_image"":""""},{""id"":""3"",""employee_name"":""Ashton Cox"",""employee_salary"":""86000"",""employee_age"":""66"",""profile_image"":""""},{""id"":""4"",""employee_name"":""Cedric Kelly"",""employee_salary"":""433060"",""employee_age"":""22"",""profile_image"":""""},{""id"":""5"",""employee_name"":""Airi Satou"",""employee_salary"":""162700"",""employee_age"":""33"",""profile_image"":""""},{""id"":""6"",""employee_name"":""Brielle Williamson"",""employee_salary"":""372000"",""employee_age"":""61"",""profile_image"":""""},{""id"":""7"",""employee_name"":""Herrod Chandler"",""employee_salary"":""137500"",""employee_age"":""59"",""profile_image"":""""},{""id"":""8"",""employee_name"":""Rhona Davidson"",""employee_salary"":""327900"",""employee_age"":""55"",""profile_image"":""""},{""id"":""9"",""employee_name"":""Colleen Hurst"",""employee_salary"":""205500"",""employee_age"":""39"",""profile_image"":""""},{""id"":""10"",""employee_name"":""Sonya Frost"",""employee_salary"":""103600"",""employee_age"":""23"",""profile_image"":""""},{""id"":""11"",""employee_name"":""Jena Gaines"",""employee_salary"":""90560"",""employee_age"":""30"",""profile_image"":""""},{""id"":""12"",""employee_name"":""Quinn Flynn"",""employee_salary"":""342000"",""employee_age"":""22"",""profile_image"":""""},{""id"":""13"",""employee_name"":""Charde Marshall"",""employee_salary"":""470600"",""employee_age"":""36"",""profile_image"":""""},{""id"":""14"",""employee_name"":""Haley Kennedy"",""employee_salary"":""313500"",""employee_age"":""43"",""profile_image"":""""},{""id"":""15"",""employee_name"":""Tatyana Fitzpatrick"",""employee_salary"":""385750"",""employee_age"":""19"",""profile_image"":""""},{""id"":""16"",""employee_name"":""Michael Silva"",""employee_salary"":""198500"",""employee_age"":""66"",""profile_image"":""""},{""id"":""17"",""employee_name"":""Paul Byrd"",""employee_salary"":""725000"",""employee_age"":""64"",""profile_image"":""""},{""id"":""18"",""employee_name"":""Gloria Little"",""employee_salary"":""237500"",""employee_age"":""59"",""profile_image"":""""},{""id"":""19"",""employee_name"":""Bradley Greer"",""employee_salary"":""132000"",""employee_age"":""41"",""profile_image"":""""},{""id"":""20"",""employee_name"":""Dai Rios"",""employee_salary"":""217500"",""employee_age"":""35"",""profile_image"":""""},{""id"":""21"",""employee_name"":""Jenette Caldwell"",""employee_salary"":""345000"",""employee_age"":""30"",""profile_image"":""""},{""id"":""22"",""employee_name"":""Yuri Berry"",""employee_salary"":""675000"",""employee_age"":""40"",""profile_image"":""""},{""id"":""23"",""employee_name"":""Caesar Vance"",""employee_salary"":""106450"",""employee_age"":""21"",""profile_image"":""""},{""id"":""24"",""employee_name"":""Doris Wilder"",""employee_salary"":""85600"",""employee_age"":""23"",""profile_image"":""""}]}";

            JObject jsonObj = JObject.Parse(json);

            Console.WriteLine(jsonObj["status"].ToString());

            Console.WriteLine(jsonObj["data"][0]["employee_name"].ToString());


            //Tasks
            //Print the name of the all the employees
            foreach (var record in jsonObj["data"])
            {
                Console.WriteLine(record["employee_name"]);
            }

            //Print employess in the age of 60 and 61
            foreach (var record in jsonObj["data"])
            {
                if (record["employee_age"].ToString().Equals("60"))
                    Console.WriteLine(record);

                if (record["employee_age"].ToString().Equals("61"))
                    Console.WriteLine(record);
            }

            //Print the name of the employee with highest salary




            //string root = "Ariel Arrais";

            //string value = string.Empty;

            //for (int i = 0; i < root.Length; i++)
            //{
            //    value = string.Concat(Enumerable.Repeat(root, i));

            //    if(value.Contains(root.Substring(i+1, 1)) && i > 1)
            //    {
            //        Console.WriteLine(root.Substring(i + 1, 1));
            //    }

            //}






            //TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

            //string coins = "HHHHH"; // Console.ReadLine();

            //Console.WriteLine(coins);

            //int result = minimumCoinFlips(coins);

            ////textWriter.WriteLine(result);

            ////textWriter.Flush();
            ////textWriter.Close();

            //Console.WriteLine(result.ToString());

            //Console.ReadKey();




            MicrosoftTest();

            Console.ReadKey();

        }

        public static int minimumCoinFlips(string coins)
        {

            //List list = new List<> 
            int result = 0;

            //string var = coins.ToUpper();

            //if (var.Length > 0 && coins.Length <= (10^5))
            //{
            //    for (int i = 0; i < var.Length; i++)
            //    {
            //        if (i >= 5)
            //            break;

            //        if (var.Substring(i, 1) != "H" && var.Substring(i, 1) != "T")
            //            break;

            //        if (i % 2 == 0)
            //        {
            //            if(i == var.Length -1)
            //            {
            //                if (var.Substring(i, 1) != "H")
            //                    result++;
            //            }
            //            else
            //            if (var.Substring(i, 2) != "HH")
            //            {
            //                result++;
            //                i++;
            //            }
            //        }
            //    }
            //}

            return result;

          

   



        }

        public static void  MicrosoftTest()
        {

            List<int> n = new List<int>();

            string received = "0,0,1,1,0,0,1,1,1,0,0,1,1,1,0,0,0,0,0,0,0,1,1";

            foreach (var item in received.Split(','))
            {
                n.Add(Convert.ToInt32(item));
            }

            for (int i = 13; i < n.Count(); i++)
            {

                if (i == 18)
                    break;

                Console.WriteLine(n[i].ToString());

            }

     

        }

    }
}
