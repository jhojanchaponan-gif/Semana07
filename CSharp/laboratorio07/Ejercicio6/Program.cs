using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int ana = 0;
            int carlos = 0;
            int lucia = 0;
            int nulos = 0;

            int voto;

            do
            {
                Console.WriteLine("\n--- SISTEMA DE VOTACIÓN ---");
                Console.WriteLine("1. Ana Torres");
                Console.WriteLine("2. Carlos Mendoza");
                Console.WriteLine("3. Lucía Paredes");
                Console.WriteLine("0. Cerrar votación");

                Console.Write("Ingrese su voto: ");
                voto = int.Parse(Console.ReadLine());

                if (voto == 1)
                {
                    ana++;
                }
                else if (voto == 2)
                {
                    carlos++;
                }
                else if (voto == 3)
                {
                    lucia++;
                }
                else if (voto != 0)
                {
                    nulos++;
                }

            } while (voto != 0);

            int total = ana + carlos + lucia + nulos;

            Console.WriteLine("\n--- RESULTADOS ---");
            Console.WriteLine($"Ana Torres: {ana}");
            Console.WriteLine($"Carlos Mendoza: {carlos}");
            Console.WriteLine($"Lucía Paredes: {lucia}");
            Console.WriteLine($"Votos nulos: {nulos}");
            Console.WriteLine($"Total de votantes: {total}");

            if (ana > carlos && ana > lucia)
            {
                Console.WriteLine("Ganadora: Ana Torres");
            }
            else if (carlos > ana && carlos > lucia)
            {
                Console.WriteLine("Ganador: Carlos Mendoza");
            }
            else if (lucia > ana && lucia > carlos)
            {
                Console.WriteLine("Ganadora: Lucía Paredes");
            }
            else
            {
                Console.WriteLine("Resultado: EMPATE");
            }
        }
    }
}
