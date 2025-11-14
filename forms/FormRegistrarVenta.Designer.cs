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
            panel1 = new Panel();
            label5 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // select_productos
            // 
            select_productos.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            select_productos.FormattingEnabled = true;
            select_productos.Location = new Point(37, 170);
            select_productos.Name = "select_productos";
            select_productos.Size = new Size(223, 25);
            select_productos.TabIndex = 1;
            select_productos.SelectedIndexChanged += Select_producto_change;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(38, 152);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 2;
            label2.Text = "Producto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(38, 71);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 3;
            label3.Text = "Cliente";
            // 
            // select_clientes
            // 
            select_clientes.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            select_clientes.FormattingEnabled = true;
            select_clientes.Location = new Point(38, 89);
            select_clientes.Name = "select_clientes";
            select_clientes.Size = new Size(222, 25);
            select_clientes.TabIndex = 4;
            // 
            // input_cantidad_venta
            // 
            input_cantidad_venta.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            input_cantidad_venta.Location = new Point(41, 244);
            input_cantidad_venta.Name = "input_cantidad_venta";
            input_cantidad_venta.Size = new Size(100, 25);
            input_cantidad_venta.TabIndex = 5;
            input_cantidad_venta.Text = "1";
            input_cantidad_venta.TextChanged += Cantidad_producto_cambio;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(41, 217);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 6;
            label4.Text = "Cantidad";
            // 
            // Button_registrar_venta
            // 
            Button_registrar_venta.BackColor = Color.White;
            Button_registrar_venta.FlatAppearance.BorderSize = 0;
            Button_registrar_venta.FlatStyle = FlatStyle.Flat;
            Button_registrar_venta.ForeColor = Color.DarkGreen;
            Button_registrar_venta.Location = new Point(22, 294);
            Button_registrar_venta.Name = "Button_registrar_venta";
            Button_registrar_venta.Size = new Size(119, 33);
            Button_registrar_venta.TabIndex = 8;
            Button_registrar_venta.Text = "Registrar venta";
            Button_registrar_venta.UseVisualStyleBackColor = false;
            Button_registrar_venta.Click += Button_registrar_venta_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(172, 221);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 10;
            label1.Text = "Total";
            // 
            // input_total_venta_lectura
            // 
            input_total_venta_lectura.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            input_total_venta_lectura.Location = new Point(169, 246);
            input_total_venta_lectura.Name = "input_total_venta_lectura";
            input_total_venta_lectura.Size = new Size(100, 25);
            input_total_venta_lectura.TabIndex = 11;
            input_total_venta_lectura.Text = "0";
            // 
            // Button_limpiar_campos
            // 
            Button_limpiar_campos.BackColor = Color.White;
            Button_limpiar_campos.FlatAppearance.BorderSize = 0;
            Button_limpiar_campos.FlatStyle = FlatStyle.Flat;
            Button_limpiar_campos.ForeColor = Color.DarkGreen;
            Button_limpiar_campos.Location = new Point(159, 292);
            Button_limpiar_campos.Name = "Button_limpiar_campos";
            Button_limpiar_campos.Size = new Size(137, 35);
            Button_limpiar_campos.TabIndex = 12;
            Button_limpiar_campos.Text = "Restrablecer campos";
            Button_limpiar_campos.UseVisualStyleBackColor = false;
            Button_limpiar_campos.Click += Button_limpiar_campos_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(select_clientes);
            panel1.Controls.Add(Button_limpiar_campos);
            panel1.Controls.Add(select_productos);
            panel1.Controls.Add(input_total_venta_lectura);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(Button_registrar_venta);
            panel1.Controls.Add(input_cantidad_venta);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(37, 32);
            panel1.Name = "panel1";
            panel1.Size = new Size(319, 365);
            panel1.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(47, 29);
            label5.Name = "label5";
            label5.Size = new Size(205, 25);
            label5.TabIndex = 13;
            label5.Text = "Registrar nueva venta";
            // 
            // FormRegistrarVenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Modulo_ventas.Properties.Resources.Ventas;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(391, 431);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormRegistrarVenta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registrar venta";
            Load += FormRegistrarVenta_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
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
        private Panel panel1;
        private Label label5;
    }
}