using Modulo_ventas.utilidades;
using Modulo_ventas.servicios;

namespace Modulo_venas.forms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        public void FormLogin_Load(object sender, EventArgs e)
        {
            input_login_contraseña.PasswordChar = '•';
        }

        private void Button_login_limpiar_Click(object sender, EventArgs e)
        {
            Utilidades.LimpiarControles(this);

            intentos = 3;
            Button_login_ingresar.Enabled = true;
        }

        private void Link_login_registro_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new FormRegistro().Show();
            //this.Hide();
        }

        private void Button_login_verContraseña_Click(object sender, EventArgs e)
        {
            Utilidades.ToggleContraseña(input_login_contraseña, button_login_verContraseña);
        }


        private int intentos = 3;

        private void Button_login_ingresar_Click(object sender, EventArgs e)
        {
            string usuario = input_login_usuario.Text.Trim();
            string contraseña = input_login_contraseña.Text.Trim();

            // Verificar si los campos estan vacios
            if (usuario.Length == 0 || contraseña.Length == 0)
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (intentos > 0)
            {
                bool acceso_usuario = ServicioUsuarios.IniciarSesion(usuario, contraseña);
                if (acceso_usuario)
                {
                    MessageBox.Show("¡Ingreso exitoso!", "Bienvenido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    new FormListado().Show();
                    this.Hide();
                }
                else
                {
                    intentos--;
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error de autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    if (intentos == 0)
                    {
                        MessageBox.Show("Excediste el número de intentos permitidos. Contactese con soporte.", "Acceso bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        Button_login_ingresar.Enabled = false;
                    }
                }
            }
        }

        private void label_titulo_login_Click(object sender, EventArgs e)
        {

        }
    }
}