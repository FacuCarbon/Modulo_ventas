namespace Modulo_venas.forms
{
    partial class FormRegistrarVenta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRegistrarVenta));
            select_productos = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            select_clientes = new ComboBox();
            input_cantidad_venta = new TextBox();
            label4 = new Label();
            Button_registrar_venta = new Button();
            label1 = new Label();
            input_total_venta_lectura = new TextBox();
            Button_limpiar_campos = new Button();
            SuspendLayout();
            // 
            // select_productos
            // 
            select_productos.FormattingEnabled = true;
            select_productos.Location = new Point(146, 182);
            select_productos.Name = "select_productos";
            select_productos.Size = new Size(223, 23);
            select_productos.TabIndex = 1;
            select_productos.SelectedIndexChanged += Select_producto_change;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(147, 164);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 2;
            label2.Text = "Producto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(147, 77);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 3;
            label3.Text = "Cliente";
            // 
            // select_clientes
            // 
            select_clientes.FormattingEnabled = true;
            select_clientes.Location = new Point(147, 95);
            select_clientes.Name = "select_clientes";
            select_clientes.Size = new Size(222, 23);
            select_clientes.TabIndex = 4;
            // 
            // input_cantidad_venta
            // 
            input_cantidad_venta.Location = new Point(150, 253);
            input_cantidad_venta.Name = "input_cantidad_venta";
            input_cantidad_venta.Size = new Size(100, 23);
            input_cantidad_venta.TabIndex = 5;
            input_cantidad_venta.Text = "1";
            input_cantidad_venta.TextChanged += Cantidad_producto_cambio;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(150, 226);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 6;
            label4.Text = "Cantidad";
            // 
            // Button_registrar_venta
            // 
            Button_registrar_venta.Location = new Point(131, 303);
            Button_registrar_venta.Name = "Button_registrar_venta";
            Button_registrar_venta.Size = new Size(119, 33);
            Button_registrar_venta.TabIndex = 8;
            Button_registrar_venta.Text = "Registrar venta";
            Button_registrar_venta.UseVisualStyleBackColor = true;
            Button_registrar_venta.Click += Button_registrar_venta_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(281, 230);
            label1.Name = "label1";
            label1.Size = new Size(33, 15);
            label1.TabIndex = 10;
            label1.Text = "Total";
            // 
            // input_total_venta_lectura
            // 
            input_total_venta_lectura.Location = new Point(278, 255);
            input_total_venta_lectura.Name = "input_total_venta_lectura";
            input_total_venta_lectura.Size = new Size(100, 23);
            input_total_venta_lectura.TabIndex = 11;
            input_total_venta_lectura.Text = "0";
            // 
            // Button_limpiar_campos
            // 
            Button_limpiar_campos.Location = new Point(273, 301);
            Button_limpiar_campos.Name = "Button_limpiar_campos";
            Button_limpiar_campos.Size = new Size(137, 35);
            Button_limpiar_campos.TabIndex = 12;
            Button_limpiar_campos.Text = "Restrablecer campos";
            Button_limpiar_campos.UseVisualStyleBackColor = true;
            Button_limpiar_campos.Click += Button_limpiar_campos_Click;
            // 
            // FormRegistrarVenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Modulo_ventas.Properties.Resources.Ventas;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(576, 450);
            Controls.Add(Button_limpiar_campos);
            Controls.Add(input_total_venta_lectura);
            Controls.Add(label1);
            Controls.Add(Button_registrar_venta);
            Controls.Add(label4);
            Controls.Add(input_cantidad_venta);
            Controls.Add(select_clientes);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(select_productos);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormRegistrarVenta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registrar venta";
            Load += FormRegistrarVenta_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox select_productos;
        private Label label2;
        private Label label3;
        private ComboBox select_clientes;
        private TextBox input_cantidad_venta;
        private Label label4;
        private Button Button_registrar_venta;
        private Label label1;
        private TextBox input_total_venta_lectura;
        private Button Button_limpiar_campos;
    }
}