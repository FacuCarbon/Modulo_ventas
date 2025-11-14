using Modulo_ventas.Properties;

namespace Modulo_ventas.utilidades
{
    public class Utilidades
    {
        public static void LimpiarControles(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                switch (control)
                {
                    case TextBox textBox:
                        textBox.Clear();
                        break;

                    case ComboBox comboBox:
                        comboBox.SelectedIndex = -1;
                        comboBox.Text = string.Empty;
                        break;
                }

                if (control.HasChildren)
                {
                    LimpiarControles(control);
                }
            }
        }

        public static void ToggleContraseña(TextBox controlContraseña, Button buttonToggle)
        {
            bool mostrar_contraseña = controlContraseña.PasswordChar == '•' ? false : true;
            if (!mostrar_contraseña)
            {
                controlContraseña.PasswordChar = '\0';
                buttonToggle.BackgroundImage = Resources.Icon_eye_hidden;
            }
            else
            {
                controlContraseña.PasswordChar = '•';
                buttonToggle.BackgroundImage = Resources.Icon_eye_show;
            }
        }
    }
}