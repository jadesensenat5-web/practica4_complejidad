using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ejercicio3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(txtLimite.Text, out long limite))
            {
                MessageBox.Show("Por favor, ingresa un número entero válido.");
                return;
            }
            long a = 0;
            long b = 1;
            string resultado = "0"; 
            while (b <= limite)
            {
                resultado += ", " + b; 
                long temporal = a;
                a = b;
                b = temporal + b;
            }
            txtResultado.Text = resultado;
        }
    }
    }

