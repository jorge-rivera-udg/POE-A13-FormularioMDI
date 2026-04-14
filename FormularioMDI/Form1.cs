using FormularioMDI.Forms;
using FormularioMDI.common;

namespace FormularioMDI
{
    public partial class Form1 : Form
    {
        private Lista formLista;
        private Cola formCola;
        private Pila formPila;
        private Estructuras estructuras;

        public Form1()
        {
            InitializeComponent();
            estructuras = new Estructuras();
        }

        private void btnLista_Click(object sender, EventArgs e)
        {
            formLista = new Lista(estructuras); 
            formLista.Show();
        }

        private void btnPila_Click(object sender, EventArgs e)
        {
            formPila = new Pila(estructuras); 
            formPila.Show();
        }

        private void btnCola_Click(object sender, EventArgs e)
        {
            formCola = new Cola(estructuras); 
            formCola.Show();
        }
    }
}
