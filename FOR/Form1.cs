using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Clases;

namespace FOR
{
    public partial class Form1 : Form
    {
        ColaPrioridad cp = new ColaPrioridad();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Persona p = new Persona();
            p.nombre=texNombre.Text;
            p.apellidos = textApellitos.Text; 
            p.edad= int .Parse(textEdad.Text);
            p.prioridad=prioridadcheck.Checked;
            
            cp.Encolar(p);

            texNombre.Clear();
            textApellitos.Clear();
            textEdad.Clear();
            prioridadcheck.Checked = false;

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Persona p = cp.Desencolar();
            if (p != null)
            {
                MessageBox.Show(p.ToString());
            }
            else
            {
                MessageBox.Show("Cola Vacía");
            }
        }
    }
}
