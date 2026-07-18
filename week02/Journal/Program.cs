using System;
using System.Formats.Asn1;

class Program
{
    static void Main(string[] args)
    {
        string userAnswer = "-1";

        while(userAnswer != "5")
        {
            Console.WriteLine("Hello, choose a option:");
            Console.WriteLine("1. Write");
            Console.WriteLine("2. Display");
            Console.WriteLine("3. Save");
            Console.WriteLine("4. Load");
            Console.WriteLine("5. Quite");
            Console.WriteLine("Your answer: ");
            userAnswer = Console.ReadLine();
            
        }
        
    }
}