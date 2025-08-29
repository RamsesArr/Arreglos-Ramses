using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos_Ramses
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Acciones acc = new Acciones();
            while (true)
            {
                switch (Menu())
                {
                    case 1:
                        acc.Agregarpokemon();
                        break;
                        case 2:
                        acc.Mostrar();
                            break;

                    default:
                        break;
                }
            }


        }

        static int Menu()
        {
            Console.WriteLine("1) Agregar");
            Console.WriteLine("2) Mostrar");
            int opc = Convert.ToInt32(Console.ReadLine());
            return opc;
        }
    }
}
