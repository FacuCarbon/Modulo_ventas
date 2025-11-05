using Modulo_ventas.Properties;
namespace Modulo_ventas.utilidades
{
    public class Utilidades
    {
        public static void LimpiarControles(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox textbox)
                    textbox.Clear();
            }
        }

        public static void ToggleContraseña(TextBox controlContraseña, Button buttonToggle)
        {
            bool mostrar_contraseña = controlContraseña.PasswordChar == '•' ? false : true;
            if (!mostrar_contraseña)
            {
                controlContraseña.PasswordChar = '\0';
                buttonToggle.BackgroundImage = Resources.Icon_eye_hidden;
                //buttonToggle.Text = "Ocultar";
            }
            else
            {
                controlContraseña.PasswordChar = '•';
                buttonToggle.BackgroundImage = Resources.Icon_eye_show;
                //buttonToggle.Text = "Ver";
            }
        }
    }
}