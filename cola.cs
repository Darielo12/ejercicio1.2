using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._2_ejercice_
{
    internal class Cola
    {
        private int[] elementos;
        private int frent;
        private int fin;
        private int max;

        
        public Cola(int tamaño)
        {
            max = tamaño;
            elementos = new int[max];
            frent = -1;
            fin = -1;
        }

        
        public void Insertar(int dato)
        {
            if (Llena())
            {
                Console.WriteLine("La cola está llena,intente mas tarde");
                return;
            }

            if (Vacia())
            {
                frent = 0;
            }

            fin++;
            elementos[fin] = dato;
        }

        
        public int Eliminar()
        {
            if (Vacia())
            {
                Console.WriteLine("La cola está vacía,ingresa un valor :)");
                return -1;
            }

            int dato = elementos[frent];

            if (frent == fin) 
            {
                frent = -1;
                fin = -1;
            }
            else
            {
                frent++;
            }

            return dato;
        }

        
        public int Peek()
        {
            return Vacia() ? -1 : elementos[frent];
        }

        
        public bool Vacia()
        {
            return frent == -1 && fin == -1;
        }

        
        public bool Llena()
        {
            return fin == max - 1;
        }

        // Mostrar cola
        public string MostrarCola()
        {
            if (Vacia())
            {
                return "La cola está vacía.";
            }

            string resultado = "Cola: [";
            for (int i = frent; i <= fin; i++)
            {
                resultado += elementos[i];
                if (i < fin) resultado += ", ";
            }
            resultado += "]";
            return resultado;
        }
    }
}