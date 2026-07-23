using System;
using FizzBuzz;

namespace FizzBuzzApp
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            var input = "Mary had a little lamb\nLittle lamb, little lamb\nMary had a little lamb\nIt's fleece was white as snow";
            
            var detector = new FizzBuzzDetector();
            var result = detector.getOverlappings(input);

            Console.WriteLine("output string:");
            Console.WriteLine(result.OutputString);
            Console.WriteLine();
            Console.WriteLine($"count: {result.Count}");
        }
    }
}
