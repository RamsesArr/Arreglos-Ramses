using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos_Ramses
{
    internal class Pokemon
    {
        public Pokemon() { }
        public Pokemon(string nombre, int numero, string tipo, string color)
        {
            Nombre = nombre;
            Numero = numero;
            Tipo = tipo;
            Color = color;

        }
        public string Nombre { get; set; }
        public int Numero { get; set; }
        public string Tipo { get; set; }
        public string Color { get; set; }
    }
}