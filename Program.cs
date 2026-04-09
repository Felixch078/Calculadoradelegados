using System.Security.Cryptography.X509Certificates;

namespace delegados
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            double opcion, n1, n2;
            Console.WriteLine("===Calculadora===");
            Console.WriteLine("1. Sumar");
            Console.WriteLine("2. Restar");
            Console.WriteLine("3. Multiplicar");
            Console.WriteLine("4. Dividir");
            Console.Write("Seleccione una opcion: ");
            opcion = int.Parse(Console.ReadLine());

            Console.Write("Ingresa el primer número: ");
            n1 = double.Parse(Console.ReadLine());

            Console.Write("Ingresa el segundo número: ");
            n2 = double.Parse(Console.ReadLine());

            operaciones.operacion resultado;

            switch (opcion)
            {
                case 1:
                    resultado = operaciones.sumar;
                    resultado(n1, n2);
                    break;
                case 2:
                    resultado = operaciones.restar;
                    resultado(n1, n2);
                    break;
                case 3:
                    resultado = operaciones.multiplicar;
                    resultado(n1, n2);
                    break;
                case 4:
                    resultado = operaciones.dividir;
                    resultado(n1, n2);
                    break;
            }
        }
    }
}
