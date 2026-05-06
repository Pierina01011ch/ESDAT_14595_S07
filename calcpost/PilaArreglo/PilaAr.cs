using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PilaArreglo
{
    internal class PilaAr
    {
        private Nodo? cima;
        public PilaAr() {
            cima = null;
        }

        public void Push(double dato) //Apilar
        {
            Nodo nuevo = new Nodo(dato);
            nuevo.Siguiente = cima;
            cima = nuevo;
        }

        public bool Vaciado() {
            return cima == null;
        }

        public bool Pop(out double dato) //Desapilar
        {
            if (Vaciado()) {
                dato = 0;
                return false;
            }
            dato = cima.Dato;
            cima = cima.Siguiente;
            return true;
        }

        public int Count() //Contar
        {
            int contador = 0;
            Nodo temp = cima;
            while (temp!=null) {
                contador++;
                temp = temp.Siguiente;
            }
            return contador;
        }
    }
}
