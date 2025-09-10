using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1._2_ejercice_
{
    public partial class Form1 : Form
    {
        Cola colita = new Cola(6);
        public Form1()
        {
        
            

            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtDat.Text))
            {
                colita.Insertar(Convert.ToInt32(txtDat.Text));
                lblCola.Text = colita.MostrarCola();
            }
            else
            {
                MessageBox.Show("error:Coloca un número válido");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
         
            int eliminado = colita.Eliminar();
            if (eliminado != -1)
            {
                MessageBox.Show("se ah eliminado " + eliminado);
            }
            lblCola.Text = colita.MostrarCola();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            int valor = colita.Peek();
            if (valor != -1)
            {
                MessageBox.Show("El peek ahora es: " + valor);
            }
            else
            {
                MessageBox.Show("La cola está vacía,intenta mas tarde");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
            if (colita.Vacia())
            {
                MessageBox.Show("La cola está vacía.");
            }
            else
            {
                MessageBox.Show("La cola no está vacía.");
            }
        
         }
    }
    
}
