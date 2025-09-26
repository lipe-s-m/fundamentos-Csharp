using System;

namespace HelloWorld
{
   internal class Program
   {
      static void Main(string[] args)
      {
         string nome = "Felipe";
         int idade = 0;
         float peso = 47.50f;
         bool estaComendo = false;
         Int16 response = 0;

         Console.WriteLine($"Ola! Meu nome é {nome}, tenho {idade} anos e peso {peso}kg.");
         while (!estaComendo)
         {
            Console.WriteLine("Voce está comendo? \n(Digite 0 para não, 1 para sim) \n\n    >>> ");
            response = Convert.ToInt16(Console.ReadLine());

            switch (response)
            {
               case 0:
                  Console.WriteLine("Eu não estou comendo agora");
                  break;
               case 1:
                  estaComendo = true;
                  Console.WriteLine("Eu estou comendo, tchau!");
                  break;
               default:
                  Console.WriteLine("Insira um valor entre 0 e 1");
                  break;
            }
         }
      }
   }
}
