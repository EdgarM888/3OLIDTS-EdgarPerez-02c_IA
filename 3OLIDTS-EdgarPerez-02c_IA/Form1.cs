using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3OLIDTS_EdgarPerez_02c_IA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Evento al cargar el formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            lblMensaje.Text = "Bienvenido, ingrese su nombre y presione Aceptar.";
        }

        // Evento cuando cambia el texto en el TextBox
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (txtNombre.Text.Length > 20)
            {
                MessageBox.Show("El nombre no debe superar los 20 caracteres.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Text = txtNombre.Text.Substring(0, 20);
            }
        }

        // Evento al hacer clic en el Label (no se suele usar, pero lo dejo funcional)
        private void label1_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Este es un Label, no un botón 😅",
                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        // Evento del botón Cancelar
        private void button2_Click_1(object sender, EventArgs e)
        {
            txtNombre.Clear();
            lblMensaje.Text = "Ingrese su nombre y presione Aceptar.";
            txtNombre.Focus();
        }


        // Evento del botón Aceptar
        private void btnAceptar_Click_1(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Por favor, ingrese un nombre.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lblMensaje.Text = $"¡Hola, {nombre}! Bienvenido a la aplicación.";
        }

    }
}
