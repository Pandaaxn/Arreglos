using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos
{
    internal class Acciones
    {
        private double[] numeros;

        public void AgregarDatos()
        {
            Console.Write("¿Cuántos números vas a agregar ");
            int numElementos = Convert.ToInt32(Console.ReadLine());
            numeros = new double[numElementos];

            for (int i = 0; i < numeros.Length; i++)
            {
                Console.Write($"Número {i + 1}: ");
                numeros[i] = Convert.ToDouble(Console.ReadLine());
            }
        }

        public void MostrarTodos()
        {
            Console.WriteLine("Elementos del arreglo:");
            foreach (var num in numeros)
            {
                Console.WriteLine(num);
            }
        }

        public double CalcularSuma()
        {
            return numeros.Sum();
        }

        public double CalcularPromedio()
        {
            return numeros.Average();
        }

        public double ObtenerMinimo()
        {
            return numeros.Min();
        }

        public double ObtenerMaximo()
        {
            return numeros.Max();
        }

        public double ObtenerPrimero()
        {
            return numeros.First();
        }

        public double ObtenerUltimo()
        {
            return numeros.Last();
        }

        public void Ordenar()
        {
            Array.Sort(numeros);
            Console.WriteLine("Arreglo ordenado de menor a mayor.");
        }

        public void MostrarReverso()
        {
            Console.WriteLine("Arreglo en orden inverso:");
            for (int i = numeros.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(numeros[i]);
            }
        }

        public void ContarElementos()
        {
            Console.WriteLine($"Número de elementos: {numeros.Length}");
        }
    }

}
