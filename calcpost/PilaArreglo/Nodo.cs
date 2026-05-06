using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PilaArreglo
{
    internal class Nodo
    {
        public double Dato;
        public Nodo? Siguiente;

        public Nodo(double dato) {
            Dato = dato;
            Siguiente = null;
        }
    }
}
