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
    public partial class Lista : Form
    {
        private Estructuras estructuras;
        private LinkedList<Libro> lista;
        private Libro libro;

        public Lista(LinkedList<Libro> lista)
        {
            InitializeComponent();
            this.lista = lista;
            initLista();
        }

        public Lista(Estructuras e)
        {
            InitializeComponent();
            estructuras = e;
            lista = e.Lista;
            initLista();
        }

        private void btnPortada_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Load(openFileDialog1.FileName);
            }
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

        private void clearFields()
        {
            txtAutor.Text = "";
            txtEditorial.Text = "";
            txtIsbn.Text = "";
            txtTitulo.Text = "";
            pictureBox1.Image = null;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                if (row.Cells[0].Value != null)
                {
                    lblLibro.Text = row.Cells[0].Value.ToString();
                }
                if (row.Cells[1].Value != null)
                {
                    pictureBox2.Image = (Image)row.Cells[1].Value;
                }
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (libro != null)
            {
                //lista.AddFirst(libro);
                estructuras.Lista.AddFirst((Libro)libro);
                initLista();
            }
            else
            {
                MessageBox.Show("No hay libro para agregar");
            }
        }

        private void btnInsertLast_Click(object sender, EventArgs e)
        {
            if (libro != null)
            {
                estructuras.Lista.AddLast(libro);
                initLista();
            }
        }

        private void initLista()
        {
            dataGridView1.Rows.Clear();
            foreach (var item in estructuras.Lista)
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

        private void btnShow_Click(object sender, EventArgs e)
        {
            libro = estructuras.Lista.First();
            showBook();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtTitulo.Text != string.Empty)
            {
                libro = estructuras.FindList(txtTitulo.Text);
                if (libro != null) {
                    showBook();
                    clearFields();
                } else
                {
                    MessageBox.Show("No se encontro el libro");
                }
            }
            else
            {
                MessageBox.Show("Escriba el titulo (parcial) del libro a buscar");
            }
        }

        private void showBook()
        {
            lblLibro.Text = libro.ToString();
            pictureBox2.Image = libro.Portada!=null?(Image)libro.Portada : null;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            estructuras.Lista = new LinkedList<Libro>();
            dataGridView1.Rows.Clear();
        }

        private void btnDeleteEnd_Click(object sender, EventArgs e)
        {
            estructuras.Lista.RemoveLast();
            initLista();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            estructuras.Lista.RemoveFirst();
            initLista();
        }
    }
}
