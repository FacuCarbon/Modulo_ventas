using Modulo_ventas.entidades;
using Modulo_ventas.servicios;
using Modulo_ventas.utilidades;

namespace Modulo_venas.forms
{
    public partial class FormRegistrarVenta : Form
    {
        public FormRegistrarVenta()
        {
            InitializeComponent();
        }

        public event Action? VentaRegistrada;
        private List<Client> clientes = ServicioClientes.ListadoClientes();
        private List<Product> productos = ServicioProductos.ListadoProductos();

        private void FormRegistrarVenta_Load(object sender, EventArgs e)
        {
            select_clientes.DataSource = clientes;
            select_clientes.DisplayMember = "NombreCompleto";
            select_clientes.ValueMember = "Id";
            select_clientes.SelectedIndex = -1;
            select_clientes.Text = "Seleccione un cliente";
            ////////

            select_productos.DataSource = productos;
            select_productos.DisplayMember = "Descripcion";
            select_productos.ValueMember = "Codigo";
            select_productos.SelectedIndex = -1;
            select_productos.Text = "Seleccione un producto";
        }

        private Product? ProductoSeleccionado()
        {
            if (select_productos.SelectedValue is int Codigo)
                return productos.FirstOrDefault(p => p.Codigo == Codigo);
            return null;
        }

        private Client? ClienteSeleccionado()
        {
            if (select_clientes.SelectedValue is int Id)
                return clientes.FirstOrDefault(c => c.Id == Id);
            return null;
        }

        private int? CantidadSeleccionada()
        {
            int cantidad;
            if (input_cantidad_venta.Text.Trim() == "")
            {
                cantidad = 1;
            }
            else
            {
                cantidad = int.Parse(input_cantidad_venta.Text.Trim());
            }

            return cantidad;
        }

        private void CalcularTotal()
        {
            Product? productoSeleccionado = ProductoSeleccionado();
            int cantidad = CantidadSeleccionada() ?? 1;
            input_total_venta_lectura.Text = productoSeleccionado is not null
                ? (productoSeleccionado.Precio * cantidad).ToString("")
                : "0.00";
        }

        private void Select_producto_change(object sender, EventArgs e)
        {
            CalcularTotal();
        }

        private void Cantidad_producto_cambio(object sender, EventArgs e)
        {
            CalcularTotal();
        }

        private void Button_limpiar_campos_Click(object sender, EventArgs e)
        {
            Utilidades.LimpiarControles(this);
            select_clientes.Text = "Seleccione un cliente";
            select_productos.Text = "Seleccione un producto";
        }

        private void Button_registrar_venta_Click(object sender, EventArgs e)
        {
            Product? producto = ProductoSeleccionado();
            Client? cliente = ClienteSeleccionado();
            int? cantidad = CantidadSeleccionada() ?? 1;

            if (producto is null)
            {
                MessageBox.Show("Tiene que seleccionar un producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (cliente is null)
            {
                MessageBox.Show("Tiene que seleccionar un cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var response = ServicioVentas.RegistrarVenta(cliente.Id, producto.Codigo, cantidad.Value);
             
            if (response.Status)
            {
                MessageBox.Show($"Venta registrada con éxito. Número de venta: {response?.Data?.NumeroVenta}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                VentaRegistrada?.Invoke();
                Utilidades.LimpiarControles(this);
            }
            else
            {
                MessageBox.Show(response?.Message ?? "Error desconocido al registrar la venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    }