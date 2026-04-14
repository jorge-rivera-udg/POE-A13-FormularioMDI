using FormularioMDI.common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FormularioMDI.Forms
{
    public partial class Nodo : Form
    {
        public Libro libro;

        public Nodo()
        {
            InitializeComponent();
        }

        public Nodo(Libro libro)
        {
            this.libro = libro;
            InitializeComponent();
            btnPortada.Enabled = false;
            btnSave.Enabled = false;
            txtTitulo.Text = libro.Titulo;
            txtIsbn.Text = libro.Isbn;
            txtAutor.Text = libro.Autor;
            txtEditorial.Text = libro.Editorial;
            pictureBox1.Image = libro.Portada;
        }

        private void btnPortada_Click(object sender, EventArgs e)
        {
            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Load(openFileDialog1.FileName);
                if (libro == null)
                {
                    libro = new Libro();
                }
                libro.Portada = Image.FromFile(openFileDialog1.FileName);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(libro == null)
            {
                libro = new Libro();
            }
            libro.Titulo = txtTitulo.Text;
            libro.Autor = txtAutor.Text;
            libro.Editorial = txtEditorial.Text;
            libro.Isbn = txtIsbn.Text;
        }
    }
}
