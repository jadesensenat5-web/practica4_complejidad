using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ejercicio2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cboDesde_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtMonto.Text, out double monto))
            {
                MessageBox.Show("Por favor, ingresa un número válido.");
                return;
            }
            double tasaUSD = 58.50;
            double tasaEUR = 63.20;

            double montoEnPesos = 0;
            double resultado = 0;
            if (cboDesde.Text == "DOP") montoEnPesos = monto;
            else if (cboDesde.Text == "USD") montoEnPesos = monto * tasaUSD;
            else if (cboDesde.Text == "EUR") montoEnPesos = monto * tasaEUR;
            if (cboHacia.Text == "DOP") resultado = montoEnPesos;
            else if (cboHacia.Text == "USD") resultado = montoEnPesos / tasaUSD;
            else if (cboHacia.Text == "EUR") resultado = montoEnPesos / tasaEUR;
            lblResultado.Text = "Resultado: " + resultado.ToString("N2") + " " + cboHacia.Text;
        }
    }
    }

