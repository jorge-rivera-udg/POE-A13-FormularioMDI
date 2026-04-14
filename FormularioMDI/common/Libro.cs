using System;
using System.Collections.Generic;
using System.Text;

namespace FormularioMDI.common
{
    public class Libro
    {
        private string titulo;
        private string autor;
        private string editorial;
        private string isbn;
        private Image portada;

        public Libro() { }

        public Libro(string titulo, string autor, string editorial, string isbn)
        {
            Titulo = titulo;
            Autor = autor;
            Editorial = editorial;
            Isbn = isbn;
        }

        public string Titulo { get => titulo; set => titulo = value; }
        public string Autor { get => autor; set => autor = value; }
        public string Editorial { get => editorial; set => editorial = value; }
        public string Isbn { get => isbn; set => isbn = value; }
        public Image Portada { get => portada; set => portada = value; }

        public override string ToString()
        {
            return $"Titulo: {titulo}\nAutor: {autor}\nEditorial: {editorial}, ISBN:{isbn}";
        }
    }
}
