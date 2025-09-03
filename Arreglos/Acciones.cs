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
        private double[]arrnombres;
        public void AgregarNombres()
        {
            Console.WriteLine("Cuantos nombres vas a agregar?");
            int numelementos = Convert.ToInt32(Console.ReadLine());
            arrnombres = new double[numelementos];

            for (int i = 0; i < arrnombres.Length; i++)
            {
                Console.WriteLine("Nombre");
                arrnombres[i] = Convert.ToString();
            }
        }
        public void MosNombre()
        {
            foreach (var i in arrnombres)
            {
                Console.WriteLine($"Nombre´{i}");
            }

        }

        public double Suma()
        {
            return arrnombres.Sum();

        }
        public double Promedio()
        {
            return arrnombres.Average();
        
        }
         



    }

}
