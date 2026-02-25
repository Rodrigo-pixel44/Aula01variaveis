using System;
using System.Security.Cryptography.X509Certificates;

namespace aula01variaveis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConcaternarPalavras();
            VerificarAulaEtec();
        }
        
        /*{
            
            Console.WriteLine("Hello World!");

            Console.WriteLine("digite o seu nome");
            string nome = Console.ReadLine();

            string frase1 = $"Olá {nome}, hoje é {DateTime.Now}";

            Console.WriteLine("===========");

            Console.WriteLine("Quanto custa um dólar em reais");
            decimal valordolarreais = decimal.Parse (Console.ReadLine());
            string frase2 = string.Format("Dolar {0:c} em {1:dd/MM/yyyy}", valordolarreais, DateTime.Now);
            Console.WriteLine(frase2);
            Console.WriteLine("==================");


            string cabecalho = string.Format("{0:dddd}, {0:dd}, de {0:MMM} de {0:yy} - {0:HH:mm:ss}", DateTime.Now);
             Console.WriteLine(cabecalho);
            Console.ReadKey();
    
        }*/

         //antes do fechamento da chave da classe


         public static void ConcaternarPalavras()
   
        {
            Console.WriteLine("Hello World!");

            Console.WriteLine("digite o seu nome");
            string nome = Console.ReadLine();

            string frase1 = $"Olá {nome}, hoje é {DateTime.Now}";

            Console.WriteLine("===========");

            Console.WriteLine("Quanto custa um dólar em reais");
            decimal valordolarreais = decimal.Parse(Console.ReadLine());
            string frase2 = string.Format("Dolar {0:c} em {1:dd/MM/yyyy}", valordolarreais, DateTime.Now);
            Console.WriteLine(frase2);
            Console.WriteLine("==================");


            string cabecalho = string.Format("{0:dddd}, {0:dd}, de {0:MMM} de {0:yy} - {0:HH:mm:ss}", DateTime.Now);
            Console.WriteLine(cabecalho);
            Console.ReadKey();

        }
     public static void VerificarAulaEtec()
        {
            Console.WriteLine("Digite a data");
            DateTime data = DateTime.Parse(Console.ReadLine());

            if(data.DayOfWeek == DayOfWeek.Saturday || data.DayOfWeek == DayOfWeek.Sunday)
            {
                Console.WriteLine("Final de semaana! Hoje não tem aula! REvisarei exercicios.");
            }
            else
            {
                Console.WriteLine("Dia da semana! Bora pra Etec!");
            }
        }


    }
}