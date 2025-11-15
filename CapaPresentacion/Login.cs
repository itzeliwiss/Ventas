using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using CapaNegocio;
using CapaEntidad;

namespace CapaPresentacion
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {

        }

        private void btningresar_Click(object sender, EventArgs e)
        {
            List<Usuario> usuarios = new CN_Usuario().Listar();


            // Búsqueda segura
            Usuario ousuario = usuarios.FirstOrDefault(u =>
                u.Documento.Trim().ToLower() == txtdocumento.Text.Trim().ToLower() &&
                u.Clave.Trim() == txtclave.Text.Trim()); // agrega ToLower si tu clave no es sensible

            if (ousuario != null)
            {
                Inicio form = new Inicio();

                form.Show();
                this.Hide();

            
                form.FormClosing += frm_closing;
            }
            else if (txtdocumento.Text == "" || txtclave.Text == "")
            {
                MessageBox.Show("❌ Espacio vacio, ingresa documento y clave.");
            }
            else
            {
                MessageBox.Show("❌ Usuario no encontrado.");
            }


            
        }
        private void frm_closing(object sender,FormClosingEventArgs e)
        {
            txtdocumento.Text = "";
            txtclave.Text = "";
            this.Show();
        }

        private void txtdocumento_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtclave_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
