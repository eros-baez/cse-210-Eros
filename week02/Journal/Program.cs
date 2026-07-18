using System;
using System.Formats.Asn1;

class Program
{
    static void Main(string[] args)
    {
        string userAnswer = "-1";

        while(userAnswer != "5")
        {
            Console.Write("Hello, choose a option:");
            Console.Write("1. Write");
            Console.Write("2. Display");
            Console.Write("3. Save");
            Console.Write("4. Load");
            Console.Write("5. Quite");
            Console.WriteLine("Your answer: ");
            userAnswer = Console.ReadLine();
            
        }
        
    }
}