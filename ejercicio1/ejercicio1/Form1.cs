using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ejercicio1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtApellido_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCedula.Text) || string.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("Por favor, llena los campos principales.");
                return;
            }
            dgvPersonas.Rows.Add(
                txtCedula.Text,
                txtNombre.Text,
                txtApellido.Text,
                dtpFechaNac.Value.ToShortDateString(),
                cboGenero.Text,
                txtDireccion.Text,
                txtTelefono.Text,
                txtEmail.Text,
                txtProfesion.Text,
                cboEstadoCivil.Text,
                txtNacionalidad.Text,
                txtTipoSangre.Text
            );

            txtCedula.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtDireccion.Clear();
            MessageBox.Show("¡Persona registrada con éxito!");
        }
    }
    }

