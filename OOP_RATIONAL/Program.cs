using System;

namespace OOP_RATIONAL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Rational r1 = new Rational(1, 2); 
            Rational r2 = new Rational(2, 3); 
            Rational r3 = new Rational(2, 4); 

            Console.WriteLine($"r1 = {r1}");
            Console.WriteLine($"r2 = {r2}");
            Console.WriteLine($"r3 = {r3}");
            

            Console.WriteLine($"r1 > r2:  {r1 > r2}");   
            Console.WriteLine($"r1 < r2:  {r1 < r2}");  
            Console.WriteLine($"r2 >= r1: {r2 >= r1}");  
            Console.WriteLine($"r1 <= r2: {r1 <= r2}");  

            Console.WriteLine($"r1 == r3: {r1 == r3}");  
            Console.WriteLine($"r1 != r2: {r1 != r2}");  

            Console.ReadLine(); 
        }
    }
}