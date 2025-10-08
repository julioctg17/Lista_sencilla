using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_sencilla
{
    public class Lista
    {
        private Nodo inicio;

        public Lista()
        {
            inicio = null;
        }

        public void InsertarInicio(int valor)
        {
            Nodo nuevo = new Nodo(valor);
            nuevo.siguiente = inicio;
            inicio = nuevo;
        }

        public void InsertarFinal(int valor)
        {
            Nodo nuevo = new Nodo(valor);
            if (inicio == null)
            {
                inicio = nuevo;
            }
            else
            {
                Nodo actual = inicio;
                while (actual.siguiente != null)
                    actual = actual.siguiente;
                actual.siguiente = nuevo;
            }
        }

        public string[] Mostrar()
        {
            if (inicio == null)
                return new string[] { "La lista está vacía." };

            var elementos = new List<string>();
            Nodo actual = inicio;
            while (actual != null)
            {
                elementos.Add(actual.dato.ToString());
                actual = actual.siguiente;
            }
            return elementos.ToArray();
        }
    }
}
