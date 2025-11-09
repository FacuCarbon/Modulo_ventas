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
using Modulo_ventas.entidades;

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

        private void FormListado_Load(object sender, EventArgs e)
        {
            List<DetalleVenta> ventas = ServicioVentas.ListadoVentas(null);
            dataGrid_ventas.DataSource = ventas;
            dataGrid_ventas.Columns["NumeroVenta"].HeaderText = "Número venta";
            dataGrid_ventas.Columns["ClienteId"].Visible = false;
            dataGrid_ventas.Columns["CodigoProducto"].Visible = false;
            dataGrid_ventas.Columns["Precio"].DefaultCellStyle.Format = "C2";
            dataGrid_ventas.Columns["ClienteNombre"].HeaderText = "Cliente";
            dataGrid_ventas.Columns["ProductoDescripcion"].HeaderText = "Producto";
            dataGrid_ventas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid_ventas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        }

        private void Input_search(object sender, EventArgs e)
        {
            string query = input_search_venta.Text;
            List<DetalleVenta> ventas = ServicioVentas.ListadoVentas(query);
            dataGrid_ventas.DataSource = ventas;

        }
    }
}