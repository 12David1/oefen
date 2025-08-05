 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oefen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a sentence");
            string sentence = Console.ReadLine();
            Console.WriteLine("enter a word");
            string input = Console.ReadLine();
            if (input.Length == 0)
            {
                Console.WriteLine("enter a word");
                return;

            }
            string wordTofind = input;
            int index = sentence.IndexOf(wordTofind);
            if (index != -1)
            {
                Console.WriteLine("Word "+wordTofind+"was found at "+index);
            }
            else
            {
                Console.Write("error");


            }
        }
    }
}
