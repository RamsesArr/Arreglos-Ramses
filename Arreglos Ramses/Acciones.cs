using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos_Ramses
{
    internal class Acciones
    {
        Pokemon a = new Pokemon();
        Pokemon[] arreglospokemon;
        public void Agregarpokemon()
        {
            Console.WriteLine("Cuantos Pokemon:");
            int num = Convert.ToInt32(Console.ReadLine());
            arreglospokemon = new Pokemon[num];
            for (int i = 0; i < arreglospokemon.Length; i++)
            {
                Console.WriteLine("Nombre");
                a.Nombre = Console.ReadLine();
                Console.WriteLine("Numero");
                a.Numero = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Tipo");
                a.Tipo = Console.ReadLine();
                Console.WriteLine("Color");
                a.Color = Console.ReadLine();
                arreglospokemon[i] = new Pokemon(a.Nombre, a.Numero, a.Tipo, a.Color);
            }
        }

        public void Mostrar()
        {
            foreach (var alu in arreglospokemon)
            {
                Console.WriteLine("--------------------------------------------");
                Console.WriteLine($"Nombre:{alu.Nombre}");
                Console.WriteLine($"Numero:{alu.Numero}");
                Console.WriteLine($"Tipo:{alu.Tipo}");
                Console.WriteLine($"Color:{alu.Color}");
                Console.WriteLine("--------------------------------------------");
            }
        }
    }
}
