using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TemperaturasArreglo
{
    class Program
    {
        static void Main(string[] args)
        {
            double[] temp = new double[10];
            double suma = 0;
            double max, min;
            int diasSobre30 = 0;

            // Entrada de datos
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Ingrese la temperatura del día {i + 1}: ");
                temp[i] = Convert.ToDouble(Console.ReadLine());
            }

            max = min = temp[0];

            // Procesamiento
            for (int i = 0; i < 10; i++)
            {
                suma += temp[i];
                if (temp[i] > max) max = temp[i];
                if (temp[i] < min) min = temp[i];
                if (temp[i] > 30) diasSobre30++;
            }

            double promedio = suma / 10;

            // Salidas
            Console.WriteLine($"\nTemperatura más alta: {max}");
            Console.WriteLine($"Temperatura más baja: {min}");
            Console.WriteLine($"Promedio de temperaturas: {promedio}");
            Console.WriteLine($"Días con temperatura > 30°C: {diasSobre30}");
            Console.ReadLine();
        }
    }
}
