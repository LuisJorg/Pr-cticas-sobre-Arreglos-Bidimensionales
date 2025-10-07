using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacenar_y_procesar_información
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Ingrese el número de filas: ");
            int filas = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el número de columnas: ");
            int columnas = int.Parse(Console.ReadLine());

            int[,] matriz = new int[filas, columnas];

            // Ingreso de datos
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write($"Elemento [{i},{j}]: ");
                    matriz[i, j] = int.Parse(Console.ReadLine());
                }
            }

            // Mostrar matriz
            Console.WriteLine("\nMatriz ingresada:");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                    Console.Write($"{matriz[i, j]}\t");
                Console.WriteLine();
            }

            // Buscar valor mayor y menor
            int mayor = matriz[0, 0], menor = matriz[0, 0];
            int filaMayor = 0, colMayor = 0, filaMenor = 0, colMenor = 0;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (matriz[i, j] > mayor)
                    {
                        mayor = matriz[i, j];
                        filaMayor = i; colMayor = j;
                    }
                    if (matriz[i, j] < menor)
                    {
                        menor = matriz[i, j];
                        filaMenor = i; colMenor = j;
                    }
                }
            }

            Console.WriteLine($"\nValor mayor: {mayor} en posición [{filaMayor},{colMayor}]");
            Console.WriteLine($"Valor menor: {menor} en posición [{filaMenor},{colMenor}]");

            Console.ReadLine();
        }

    }
    }

