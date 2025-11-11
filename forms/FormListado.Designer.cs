namespace Modulo_venas.forms
{
    partial class FormListado
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormListado));
            label1 = new Label();
            Button_listado_cerrarSesion = new Button();
            dataGrid_ventas = new DataGridView();
            Button_registrar_venta = new Button();
            input_search_venta = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGrid_ventas).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(269, 26);
            label1.Name = "label1";
            label1.Size = new Size(183, 30);
            label1.TabIndex = 0;
            label1.Text = "Listado de ventas";
            // 
            // Button_listado_cerrarSesion
            // 
            Button_listado_cerrarSesion.Location = new Point(10, 29);
            Button_listado_cerrarSesion.Name = "Button_listado_cerrarSesion";
            Button_listado_cerrarSesion.Size = new Size(111, 32);
            Button_listado_cerrarSesion.TabIndex = 1;
            Button_listado_cerrarSesion.Text = "Cerrar sesión";
            Button_listado_cerrarSesion.UseVisualStyleBackColor = true;
            Button_listado_cerrarSesion.Click += Button_listado_cerrarSesion_Click;
            // 
            // dataGrid_ventas
            // 
            dataGrid_ventas.AllowUserToAddRows = false;
            dataGrid_ventas.AllowUserToOrderColumns = true;
            dataGrid_ventas.BackgroundColor = Color.White;
            dataGrid_ventas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid_ventas.Location = new Point(10, 142);
            dataGrid_ventas.Name = "dataGrid_ventas";
            dataGrid_ventas.ReadOnly = true;
            dataGrid_ventas.Size = new Size(683, 296);
            dataGrid_ventas.TabIndex = 2;
            dataGrid_ventas.CellContentClick += CeldaPresionada;
            // 
            // Button_registrar_venta
            // 
            Button_registrar_venta.Location = new Point(582, 26);
            Button_registrar_venta.Name = "Button_registrar_venta";
            Button_registrar_venta.Size = new Size(111, 32);
            Button_registrar_venta.TabIndex = 4;
            Button_registrar_venta.Text = "Registrar venta";
            Button_registrar_venta.UseVisualStyleBackColor = true;
            Button_registrar_venta.Click += Button_registrar_venta_Click;
            // 
            // input_search_venta
            // 
            input_search_venta.Location = new Point(190, 102);
            input_search_venta.Name = "input_search_venta";
            input_search_venta.PlaceholderText = "Buscar...";
            input_search_venta.Size = new Size(328, 23);
            input_search_venta.TabIndex = 5;
            input_search_venta.TextChanged += Input_search;
            // 
            // FormListado
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Modulo_ventas.Properties.Resources.Ventas;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(705, 466);
            Controls.Add(input_search_venta);
            Controls.Add(Button_registrar_venta);
            Controls.Add(dataGrid_ventas);
            Controls.Add(Button_listado_cerrarSesion);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormListado";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Listado de ventas";
            Load += FormListado_Load;
            ((System.ComponentModel.ISupportInitialize)dataGrid_ventas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button Button_listado_cerrarSesion;
        private DataGridView dataGrid_ventas;
        private Button Button_registrar_venta;
        private TextBox input_search_venta;
    }
}