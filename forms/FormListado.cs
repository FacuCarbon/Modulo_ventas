using Modulo_ventas.entidades;
using Modulo_ventas.Properties;
using Modulo_ventas.servicios;

namespace Modulo_venas.forms
{
    public partial class FormListado : Form
    {
        public FormListado()
        {
            InitializeComponent();
            this.Resize += FormListado_Resize;
        }

        private void FormListado_Load(object sender, EventArgs e)
        {
            CargarVentas(null);
            User? usuario = ServicioUsuarios.UsuarioLogeado;
            if (usuario is not null)
            {
                string username = usuario.Username;
                string role = usuario.Role;

                string usernameCapitalizado = char.ToUpper(username[0]) + username.Substring(1);

                label_username.Text = $"{usernameCapitalizado} - {role}";
            }
            dataGrid_ventas.Paint += dataGrid_ventas_Paint;
        }

        private void FormListado_Resize(object? sender, EventArgs e)
        {
            // Centrar el título
            label1.Left = (this.ClientSize.Width - label1.Width) / 2;

            // Centrar el buscador justo debajo
            input_search_venta.Left = (this.ClientSize.Width - input_search_venta.Width) / 2;

            // Mantener los botones a los bordes
            Button_listado_cerrarSesion.Left = 20;
            label_username.Left = 20;
            Button_registrar_venta.Left = this.ClientSize.Width - Button_registrar_venta.Width - 40;
        }

        private void dataGrid_ventas_Paint(object? sender, PaintEventArgs e)
        {
            if (dataGrid_ventas.Rows.Count == 0)
            {
                string query = input_search_venta.Text.Trim();
                string mensaje;
                if (query.Length == 0)
                {
                    mensaje = "Todavía no hay ventas registradas.";
                }
                else
                {
                    mensaje = $"No se encontraron resultados para '{query}'";
                }
                using (Font font = new Font("Segoe UI", 12, FontStyle.Italic))
                using (SolidBrush brush = new SolidBrush(Color.Gray))
                {
                    SizeF textSize = e.Graphics.MeasureString(mensaje, font);
                    float x = (dataGrid_ventas.Width - textSize.Width) / 2;
                    float y = (dataGrid_ventas.Height - textSize.Height) / 2;
                    e.Graphics.DrawString(mensaje, font, brush, x, y);
                }
            }
        }

        private void Button_listado_cerrarSesion_Click(object sender, EventArgs e)
        {
            ServicioUsuarios.CerrarSesion();
            new FormLogin().Show();
            this.Hide();
        }

        private void Button_registrar_venta_Click(object sender, EventArgs e)
        {
            var frm = new FormRegistrarVenta();
            frm.VentaRegistrada += () => CargarVentas(input_search_venta.Text.Trim());
            frm.Show(this);
        }

        private void CargarVentas(string? query = null)
        {
            List<DetalleVenta> ventas = ServicioVentas.ListadoVentas(query);
            dataGrid_ventas.DataSource = ventas;
            dataGrid_ventas.Columns["NumeroVenta"].HeaderText = "Número venta";
            dataGrid_ventas.Columns["ClienteId"].Visible = false;
            dataGrid_ventas.Columns["CodigoProducto"].Visible = false;
            dataGrid_ventas.Columns["Precio"].DefaultCellStyle.Format = "C2";
            dataGrid_ventas.Columns["ClienteNombre"].HeaderText = "Cliente";
            dataGrid_ventas.Columns["ProductoDescripcion"].HeaderText = "Producto";
            dataGrid_ventas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid_ventas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            //

            if (!dataGrid_ventas.Columns.Contains("BotonEliminarVenta"))
            {
                var colEliminar = new DataGridViewImageColumn
                {
                    HeaderText = "Acciones",
                    Name = "BotonEliminarVenta",
                    Image = Resources.Icon_trash,
                    ImageLayout = DataGridViewImageCellLayout.Zoom,
                    ToolTipText = "Eliminar venta"
                };
                colEliminar.Width = 25;
                colEliminar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                colEliminar.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGrid_ventas.Columns.Add(colEliminar);
            }
        }

        private void Input_search(object sender, EventArgs e)
        {
            string query = input_search_venta.Text.Trim();
            if (query.Length >= 3)
            {
                CargarVentas(query);
            }
            else
            {
                CargarVentas(null);
            }
        }

        private void CeldaPresionada(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dataGrid_ventas.Columns["BotonEliminarVenta"].Index)
            {
                string? valueNumeroVenta = dataGrid_ventas.Rows[e.RowIndex]?.Cells["NumeroVenta"]?.Value?.ToString();
                string? cliente = dataGrid_ventas.Rows[e.RowIndex]?.Cells["ClienteNombre"]?.Value?.ToString();

                if (valueNumeroVenta is null) return;

                DialogResult confirm = MessageBox.Show(
                    $"¿Eliminar la venta de {cliente}?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm == DialogResult.Yes)
                {
                    int numeroVenta = Convert.ToInt32(valueNumeroVenta);

                    var response = ServicioVentas.EliminarVenta(Convert.ToInt32(numeroVenta));

                    if (response.Status)
                    {
                        MessageBox.Show($"La venta {response?.Data?.NumeroVenta ?? numeroVenta} fue eliminada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        List<DetalleVenta> ventas = ServicioVentas.ListadoVentas(null);
                        dataGrid_ventas.DataSource = ventas;
                    }
                    else
                    {
                        MessageBox.Show(response?.Message ?? "Error al eliminar la venta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}