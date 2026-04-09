using System;
using System.Collections.Generic;
using System.Text;

namespace delegados
{
    internal class operaciones
    {    
        public delegate void operacion(double n1, double n2);
        public static void sumar(double n1, double n2)
        {
            Console.WriteLine($"El resultado de la suma es {n1 + n2}");
        }
        public static void restar(double n1, double n2)
        {
            Console.WriteLine($"El resultado de la resta es {n1 - n2}");
        }
        public static void multiplicar(double n1, double n2)
        {
            Console.WriteLine($"El resultado de la multiplicacion es {n1 * n2}");
        }
        public static void dividir(double n1, double n2)
        {
            Console.WriteLine($"El resultado de la division es {n1 / n2}");
        }
    }
}

