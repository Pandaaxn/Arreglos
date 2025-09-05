using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos
{
    internal class Program
    {
        enum Opciones
        {
            AgregarDatos = 1,
            MostrarTodos,
            CalcularSuma,
            CalcularPromedio,
            ObtenerMinimo,
            ObtenerMaximo,
            MostrarPrimero,
            MostrarUltimo,
            OrdenarArreglo,
            MostrarReverso,
            ContarElementos,
            Salir
        }

        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("\n--- MENÚ ---");
                Console.WriteLine("1. Agregar ");
                Console.WriteLine("2. Mostrar ");
                Console.WriteLine("3. suma");
                Console.WriteLine("4. promedio");
                Console.WriteLine("5. min");
                Console.WriteLine("6. max");
                Console.WriteLine("7. Mostrar el primer elemento");
                Console.WriteLine("8. Mostrar el último elemento");
                Console.WriteLine("9. Ordenar");
                Console.WriteLine("10. al revés");
                Console.WriteLine("11. número de elementos");
                Console.WriteLine("12. Salir");
                Console.Write("Seleccione una opción: ");

                if (int.TryParse(Console.ReadLine(), out int opcionSeleccionada) &&
                    Enum.IsDefined(typeof(Opciones), opcionSeleccionada))
                {
                    Opciones opcion = (Opciones)opcionSeleccionada;

                    switch (opcion)
                    {
                        case Opciones.AgregarDatos:
                            acciones.AgregarDatos();
                            break;

                        case Opciones.MostrarTodos:
                            acciones.MostrarTodos();
                            break;

                        case Opciones.CalcularSuma:
                            Console.WriteLine($"Suma: {acciones.CalcularSuma()}");
                            break;

                        case Opciones.CalcularPromedio:
                            Console.WriteLine($"Promedio: {acciones.CalcularPromedio()}");
                            break;

                        case Opciones.ObtenerMinimo:
                            Console.WriteLine($"Valor mínimo: {acciones.ObtenerMinimo()}");
                            break;

                        case Opciones.ObtenerMaximo:
                            Console.WriteLine($"Valor máximo: {acciones.ObtenerMaximo()}");
                            break;

                        case Opciones.MostrarPrimero:
                            Console.WriteLine($"Primer elemento: {acciones.ObtenerPrimero()}");
                            break;

                        case Opciones.MostrarUltimo:
                            Console.WriteLine($"Último elemento: {acciones.ObtenerUltimo()}");
                            break;

                        case Opciones.OrdenarArreglo:
                            acciones.Ordenar();
                            break;

                        case Opciones.MostrarReverso:
                            acciones.MostrarReverso();
                            break;

                        case Opciones.ContarElementos:
                            acciones.ContarElementos();
                            break;

                        case Opciones.Salir:
                            salir = true;
                            Console.WriteLine("Saliendo");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Opción inválida, intente de nuevo.");
                }
            }
        }
    }
}
