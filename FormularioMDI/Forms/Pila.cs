using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using FormularioMDI.common;

namespace FormularioMDI.Forms
{
    public partial class Pila : Form
    {

        private Stack<Libro> pila;
        private Estructuras est;
        private Libro libro;
        public Pila()
        {
            InitializeComponent();
        }

        public Pila(Estructuras est)
        {
            this.est = est;
            InitializeComponent();
            initLista();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Validador.Cadenas(txtAutor.Text, txtEditorial.Text, txtIsbn.Text, txtTitulo.Text))
            {
                libro = new Libro(txtTitulo.Text, txtAutor.Text, txtEditorial.Text, txtIsbn.Text);
                if (pictureBox1.Image != null)
                {
                    libro.Portada = pictureBox1.Image;
                }
                clearFields();
                showBook();
            }

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Load(openFileDialog1.FileName);
            }
        }

        private void btnPush_Click(object sender, EventArgs e)
        {
            if (libro != null)
            {
                //lista.AddFirst(libro);
                est.Pila.Push(libro);
                initLista();
            }
            else
            {
                MessageBox.Show("No hay libro para agregar");
            }

        }

        private void btnPop_Click(object sender, EventArgs e)
        {
            if(est.Pila.Count > 0)
            {
                est.Pila.Pop();
                initLista();
            }
            else
            {
                MessageBox.Show("No hay elementos para eliminar");
            }
        }

        private void btnPeek_Click(object sender, EventArgs e)
        {
            if(est.Pila.Count > 0)
            {
                libro = est.Pila.Peek();
                showBook();
            }
            else
            {
                MessageBox.Show("No hay elementos para Mostrar");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            est.Pila.Clear();
            dataGridView1.Rows.Clear();
        }

        private void initLista()
        {
            dataGridView1.Rows.Clear();
            foreach (var item in est.Pila)
            {
                if (item.Portada != null)
                {
                    dataGridView1.Rows.Add(item, item.Portada);
                }
                else
                {
                    dataGridView1.Rows.Add(item);
                }
            }
        }
        private void clearFields()
        {
            txtAutor.Text = "";
            txtEditorial.Text = "";
            txtIsbn.Text = "";
            txtTitulo.Text = "";
            pictureBox1.Image = null;
        }

        private void showBook()
        {
            lblResults.Text = libro.ToString();
            pictureBox2.Image = libro.Portada != null ? (Image)libro.Portada : null;
        }

    }
}
