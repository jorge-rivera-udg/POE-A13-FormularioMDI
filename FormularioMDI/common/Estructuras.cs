using System;
using System.Collections.Generic;
using System.Text;

namespace FormularioMDI.common
{
    public class Estructuras
    {
        private LinkedList<Libro> lista;
        private Queue<Libro> cola;
        private Stack<Libro> pila;

        public Estructuras()
        {
            Lista = new LinkedList<Libro>();
            Pila = new Stack<Libro>();
            Cola = new Queue<Libro>();
        }

        public LinkedList<Libro> Lista { get => lista; set => lista = value; }
        public Queue<Libro> Cola { get => cola; set => cola = value; }
        public Stack<Libro> Pila { get => pila; set => pila = value; }

        public Libro FindList(string Titulo)
        {
            foreach (var libro in Lista)
            {
                if (libro.Titulo.ToLower().Contains(Titulo.ToLower()))
                {
                    return libro;
                }
            }
            return null;
        }
    }
}
