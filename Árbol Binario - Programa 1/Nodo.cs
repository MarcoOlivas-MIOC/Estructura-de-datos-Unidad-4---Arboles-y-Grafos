//Nodo.cs
using System;
using System.Collections.Generic;
using System.Text;

namespace ÁrbolBinario
{
    public class Nodo
    {
        public int Dato;
        public Nodo Izquierdo;
        public Nodo Derecho;

        public Nodo(int datos)
        {
            Dato = datos;
            Izquierdo = null;
            Derecho = null;
        }
    }
}
