using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Semana02_Ciclo04_Practica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion = 0;
            ListaSimple AE = new ListaSimple();

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[========== MENU ==========]");
                Thread.Sleep(500);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("1. Insertar ");
                Console.WriteLine("2. Mostrar ");
                Console.WriteLine("3. Eliminar ");
                Console.WriteLine("4. Ordenar Burbuja ");
                Console.WriteLine("5. Ordenar QuickSort");
                Console.WriteLine("6. Buscar ");
                Console.WriteLine("7. Buscar por posición ");
                Console.WriteLine("0. Salir ");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Ingrese una opcion: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese un numero: ");
                        int numero = int.Parse(Console.ReadLine());
                        AE.Ingresar(numero);
                        break;
                    case 2:
                        Console.WriteLine("Lista de elementos: ");
                        AE.Mostrar();
                        Console.ReadKey();
                        break;
                    case 3:
                        Console.Write("Ingrese el numero a eliminar: ");
                        int eliminar = int.Parse(Console.ReadLine());
                        AE.Eliminar(eliminar);
                        Console.ReadKey();
                        break;
                    case 4:
                        Console.WriteLine("Lista ordenada con Burbuja.");
                        AE.OrdenarBurbuja();
                        AE.Mostrar();
                        Console.ReadKey();
                        break;
                    case 5:
                        Console.WriteLine("Lista ordenada con QuickSort.");
                        AE.OrdenarQuickSort();
                        AE.Mostrar();
                        Console.ReadKey();
                        break;
                    case 6:
                        Console.Write("Ingrese el numero a buscar: "); 
                        int buscar = int.Parse(Console.ReadLine()); // Lee y convierte a entero

                        AE.OrdenarQuickSort(); // Requisito para que se pueda utilizar la búsqueda binaria

                        Console.WriteLine("Lista ordenada:"); 
                        AE.Mostrar(); 

                        int pos = AE.BusquedaBinaria(buscar); // Ejecuta la búsqueda binaria

                        if (pos != -1)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Elemento encontrado en la posicion: " + (pos + 0)); // Muestra la posición (sumamos 0 para que inicie en 0)
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Elemento no encontrado");
                        }
                        Console.ReadKey(); // Espera una tecla antes de volver al menú
                        break;
                    case 7:
                        Console.Write("Ingrese la posición a buscar: ");
                        int posicion = int.Parse(Console.ReadLine());

                        AE.BusquedaPorPocicion(posicion);
                        AE.Mostrar();

                        Console.ReadKey();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        Thread.Sleep(1000);
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente nuevamente.");
                        Thread.Sleep(1000);
                        break;
                }
            } while (opcion != 0);
        }
    }
}
