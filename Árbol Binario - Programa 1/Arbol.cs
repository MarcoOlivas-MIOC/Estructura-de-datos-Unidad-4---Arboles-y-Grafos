//Árbol.cs
using System;
using System.Collections.Generic;
using System.Text;

namespace ÁrbolBinario
{
    public class ArbolBinario
    {
        public Nodo Raiz;

        public void Insertar(int dato)
        {
            Raiz = InsertarNodo(Raiz, dato);
        }

        private Nodo InsertarNodo(Nodo actual, int dato)
        {
            if (actual == null)
                return new Nodo(dato);

            if (dato < actual.Dato)
                actual.Izquierdo = InsertarNodo(actual.Izquierdo, dato);
            else if (dato > actual.Dato)
                actual.Derecho = InsertarNodo(actual.Derecho, dato);

            return actual;
        }

        public bool Buscar(int dato)
        {
            Nodo actual = Raiz;
            while (actual != null)
            {
                if (dato == actual.Dato)
                    return true;
                if (dato < actual.Dato)
                    actual = actual.Izquierdo;
                else
                    actual = actual.Derecho;
            }
            return false;
        }

        public void Eliminar(int dato)
        {
            Raiz = EliminarNodo(Raiz, dato);
        }

        private Nodo EliminarNodo(Nodo actual, int dato)
        {
            if (actual == null)
                return null;

            if (dato < actual.Dato)
                actual.Izquierdo = EliminarNodo(actual.Izquierdo, dato);
            else if (dato > actual.Dato)
                actual.Derecho = EliminarNodo(actual.Derecho, dato);
            else
            {
                if (actual.Izquierdo == null)
                    return actual.Derecho;

                if (actual.Derecho == null)
                    return actual.Izquierdo;

                Nodo Sucesor = actual.Derecho;

                while (Sucesor.Izquierdo != null)
                    Sucesor = Sucesor.Izquierdo;

                actual.Dato = Sucesor.Dato;
                actual.Derecho = EliminarNodo(actual.Derecho, Sucesor.Dato);
            }

            return actual;
        }

        public void PreOrden(Nodo actual)
        {
            if (actual != null)
            {
                Console.Write(actual.Dato + " ");
                PreOrden(actual.Izquierdo);
                PreOrden(actual.Derecho);
            }
        }

        public void InOrden(Nodo actual)
        {
            if (actual != null)
            {
                InOrden(actual.Izquierdo);
                Console.Write(actual.Dato + " ");
                InOrden(actual.Derecho);
            }
        }

        public void PostOrden(Nodo actual)
        {
            if (actual != null)
            {
                PostOrden(actual.Izquierdo);
                PostOrden(actual.Derecho);
                Console.Write(actual.Dato + " ");
            }
        }
    }
}
