using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modulo_ventas.servicios;

namespace Modulo_venas.forms
{
    public partial class FormListado : Form
    {
        public FormListado()
        {
            InitializeComponent();
        }

        private void Button_listado_cerrarSesion_Click(object sender, EventArgs e)
        {
            ServicioUsuarios.CerrarSesion();
            new FormLogin().Show();
            this.Hide();
        }

        private void Button_registrar_venta_Click(object sender, EventArgs e)
        {
            new FormRegistrarVenta().Show();
        }
    }
}
