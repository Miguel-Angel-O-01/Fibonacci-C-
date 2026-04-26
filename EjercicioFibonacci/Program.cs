using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioFibonacci
{
    using System;

    public static class EjercicioFibonacci
    {
        public static ulong CalculateFibonacci(uint n)
        {

            if (n == 0 || n == 1)
            {
                return n;
            }

            ulong prev2 = 0; 
            ulong prev1 = 1; 
            ulong current = 0;

            
            for (uint i = 2; i <= n; i++)
            {
                current = prev1 + prev2; 
                prev2 = prev1;           
                prev1 = current;
            }

            return current;
        }
    }

    class Program
    {
        static void Main()
        {
            uint target = 10;
            Console.WriteLine($"El {target}mo número de Fibonacci es: {EjercicioFibonacci.CalculateFibonacci(target)}");

            target = 50;
            Console.WriteLine($"El {target}mo número de Fibonacci es: {EjercicioFibonacci.CalculateFibonacci(target)}");

            
            target = 93;
            Console.WriteLine($"El {target}ro número de Fibonacci es: {EjercicioFibonacci.CalculateFibonacci(target)}");
        }
    }
}
