using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modulo_ventas.utilidades;
using Modulo_ventas.servicios;

namespace Modulo_venas.forms
{
    public partial class FormRegistro : Form
    {
        public FormRegistro()
        {
            InitializeComponent();
        }

        private void FormRegistro_Load(object sender, EventArgs e)
        {

            input_registro_contraseña.PasswordChar = '•';
            input_registro_confirmarContraseña.PasswordChar = '•';
        }

        private void button_registro_verContraseña_Click(object sender, EventArgs e)
        {
            Utilidades.ToggleContraseña(input_registro_contraseña, button_registro_verContraseña);
        }

        private void button_registro_verConfirmarContraseña_Click(object sender, EventArgs e)
        {
            Utilidades.ToggleContraseña(input_registro_confirmarContraseña, button_registro_verConfirmarContraseña);
        }

        private void Button_registro_limpiar_Click(object sender, EventArgs e)
        {
            Utilidades.LimpiarControles(this);
        }

        private void Link_registro_login_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new FormLogin().Show();
            this.Hide();
        }

        private void Button_registro_registrar_Click(object sender, EventArgs e)
        {
            string usuario = input_registro_usuario.Text.Trim();
            string contraseña = input_registro_contraseña.Text.Trim();
            string confirmarContraseña = input_registro_confirmarContraseña.Text.Trim();

            if (usuario.Length == 0 || contraseña.Length == 0 || confirmarContraseña.Length == 0)
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (contraseña != confirmarContraseña)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Campos incorrectos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            bool usuario_registrado = ServicioUsuarios.RegistrarUsuario(usuario, contraseña);
            if (usuario_registrado)
            {
                MessageBox.Show("¡Bienvenido al modulo ventas!", "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                new FormListado().Show();
                this.Hide();
            } else
            {
                MessageBox.Show("Ocurrió un error al registrar el usuario. Intente de nuevo más tarde, o contacte con soporte.", "Error en el registro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}