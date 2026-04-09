using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaSimple
    {
        private Nodo primero; // Apunta al primer nodo de la lista

        // Método para insertar un elemento al final de la lista
        public void Ingresar(int elemento)
        {
            Nodo nuevo = new Nodo(); // Se crea un nuevo nodo
            nuevo.valor = elemento; // Se asigna el valor al nodo

            if (primero == null)
            {
                primero = nuevo; // Si la lista está vacía, el nuevo es el primero
            }
            else
            {
                Nodo actual = primero;
                // Recorre hasta el último nodo
                while (actual.siguiente != null)
                {
                    actual = actual.siguiente;
                }
                actual.siguiente = nuevo; // Inserta el nuevo nodo al final
            }
        }

        // Método para mostrar todos los elementos de la lista
        public void Mostrar()
        {
            Nodo temporal = primero;
            while (temporal != null)
            {
                Console.WriteLine(temporal.valor); // Imprime el valor del nodo
                temporal = temporal.siguiente; // Avanza al siguiente nodo
            }
        }

        // Método para eliminar un elemento de la lista
        public bool Eliminar(int elemento)
        {
            Nodo temporal = primero;
            Nodo anterior = null;

            while (temporal != null)
            {
                if (temporal.valor == elemento) // Si encuentra el elemento
                {
                    if (temporal == primero)
                    {
                        primero = temporal.siguiente; // Elimina el primero
                    }
                    else
                    {
                        anterior.siguiente = temporal.siguiente; // Salta el nodo eliminado
                    }
                    return true; // Eliminación exitosa
                }
                anterior = temporal;
                temporal = temporal.siguiente;
            }
            return false; // No se encontró el elemento
        }

        // Método de ordenamiento por Burbuja
        public void OrdenarBurbuja()
        {
            Nodo temp_i = primero;

            // Recorre toda la lista
            while (temp_i != null)
            {
                Nodo temp_j = primero;

                // Compara nodo actual con el siguiente
                while (temp_j.siguiente != null)
                {
                    if (temp_j.valor > temp_j.siguiente.valor)
                    {
                        // Intercambia valores
                        int aux = temp_j.valor;
                        temp_j.valor = temp_j.siguiente.valor;
                        temp_j.siguiente.valor = aux;
                    }
                    temp_j = temp_j.siguiente;
                }
                temp_i = temp_i.siguiente; // Avanza al siguiente nodo
            }
        }

        // Método principal para ordenar con QuickSort
        public void OrdenarQuickSort()
        {
            primero = QuickSort(primero); // Se actualiza el inicio de la lista
        }

        // Método recursivo de QuickSort
        private Nodo QuickSort(Nodo inicio)
        {
            // Caso base: lista vacía o un solo elemento
            if (inicio == null || inicio.siguiente == null)
            {
                return inicio;
            }

            Nodo pivote = inicio; // Se toma el primer nodo como pivote
            Nodo menor = null;    // Lista de menores
            Nodo mayor = null;    // Lista de mayores

            Nodo actual = inicio.siguiente;
            pivote.siguiente = null; // Se desconecta el pivote

            // Divide la lista en menores y mayores
            while (actual != null)
            {
                Nodo siguiente = actual.siguiente;

                if (actual.valor < pivote.valor)
                {
                    actual.siguiente = menor;
                    menor = actual; // Inserta en lista menor
                }
                else
                {
                    actual.siguiente = mayor;
                    mayor = actual; // Inserta en lista mayor
                }
                actual = siguiente;
            }

            // Ordena recursivamente ambas listas
            menor = QuickSort(menor);
            mayor = QuickSort(mayor);

            // Une las listas: menor → pivote → mayor
            if (menor != null)
            {
                inicio = menor;
                Nodo temp = menor;

                // Va al final de la lista menor
                while (temp.siguiente != null)
                {
                    temp = temp.siguiente;
                }
                temp.siguiente = pivote; // Une con el pivote
            }
            else
            {
                inicio = pivote; // Si no hay menores, el pivote es el inicio
            }

            pivote.siguiente = mayor; // Une con la lista mayor
            return inicio; // Retorna la nueva lista ordenada
        }

        // Método de búsqueda binaria (usando arreglo auxiliar)
        public int BusquedaBinaria(int valor)
        {
            int longitud = 0;
            Nodo actual = primero;

            // Cuenta cuántos nodos hay en la lista
            while (actual != null)
            {
                longitud++;
                actual = actual.siguiente;
            }

            // Crea un arreglo con el tamaño de la lista
            int[] arreglo = new int[longitud];
            actual = primero;
            int index = 0;

            // Copia los valores de la lista al arreglo
            while (actual != null)
            {
                arreglo[index] = actual.valor;
                actual = actual.siguiente;
                index++;
            }

            int izquierda = 0;
            int derecha = longitud - 1;

            // Algoritmo de búsqueda binaria
            while (izquierda <= derecha)
            {
                int medio = izquierda + (derecha - izquierda) / 2;

                if (arreglo[medio] == valor)
                {
                    return medio; // Elemento encontrado
                }
                else if (arreglo[medio] < valor)
                {
                    izquierda = medio + 1; // Busca en la derecha
                }
                else
                {
                    derecha = medio - 1; // Busca en la izquierda
                }
            }

            return -1; // No encontrado
        }
        public void BusquedaPorPocicion(int posicion)
        {
            Nodo actual = primero;
            int a = 0;

            while (actual != null)
            {
                if(a == posicion)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("El valor en la posición " + posicion + " es: " + actual.valor);
                    return; // Este return sirve para que al momento de encontrar el elemento, se salga del método
                }
                actual = actual.siguiente;
                a++;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("No se encontró un elemento en la posición " + posicion);
        }
    }
}
