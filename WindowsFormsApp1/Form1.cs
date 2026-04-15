using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;   

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Stack pila = new Stack();
        private void push_Click(object sender, EventArgs e)
        {

            pila.Push(Convert.ToString(textBox2.Text));
            recorrepila();

        }

        private void btnpop_Click(object sender, EventArgs e)
        {
            if (pila.Count > 0)
            {
                pila.Pop();
                recorrepila();

            }
        }

        public void recorrepila()
        {

            if (pila.Count == 0)
            {
                MessageBox.Show("Pila vaciada");
                return;
            }
            listBox1.Items.Clear();
            foreach (string dato in pila)
            {
                listBox1.Items.Add(dato);
            }
        }
        public void Pop()
        {
            if (pila.Count == 0)
            {
                MessageBox.Show("No hay datos");
                return;
            }
            else
            {
                pila.Pop();
                recorrepila();
            }

        }
        private void vaciarPila_Click(object sender, EventArgs e)
        {
            if (pila.Count > 0)
            {
                pila.Clear();
                recorrepila();

            } 
        }
       
    }
}
