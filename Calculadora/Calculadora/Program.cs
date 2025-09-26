using System;

namespace Calculadora
{
   internal class Program
   {
      static void Main(string[] args)
      {
         int x = 0;
         bool exit = false;
         string response = "";
         while (true)
         {
            Console.WriteLine("\n-----------------------");

            Console.Write("Insira o numero a ser calculado ou Digite sair para encerrar \n\n    >>> ");
            response = Console.ReadLine();
            Console.Clear();

            if (response.ToLower() == "sair")
            {
               Console.WriteLine("Encerrando");
               break;
            }

            x = Convert.ToInt16(response);
            for (int i = 0; i <= 10; i++)
            {
               Console.WriteLine($"{x} * {i} = {x * i}");
            }
         }
      }
   }
}
