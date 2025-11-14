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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormListado));
            label1 = new Label();
            Button_listado_cerrarSesion = new Button();
            dataGrid_ventas = new DataGridView();
            Button_registrar_venta = new Button();
            input_search_venta = new TextBox();
            panel1 = new Panel();
            label_username = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGrid_ventas).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(262, 19);
            label1.Name = "label1";
            label1.Size = new Size(183, 30);
            label1.TabIndex = 0;
            label1.Text = "Listado de ventas";
            // 
            // Button_listado_cerrarSesion
            // 
            Button_listado_cerrarSesion.BackColor = Color.LightCoral;
            Button_listado_cerrarSesion.FlatAppearance.BorderSize = 0;
            Button_listado_cerrarSesion.FlatStyle = FlatStyle.Flat;
            Button_listado_cerrarSesion.ForeColor = Color.White;
            Button_listado_cerrarSesion.Location = new Point(28, 44);
            Button_listado_cerrarSesion.Name = "Button_listado_cerrarSesion";
            Button_listado_cerrarSesion.Padding = new Padding(5);
            Button_listado_cerrarSesion.Size = new Size(111, 32);
            Button_listado_cerrarSesion.TabIndex = 1;
            Button_listado_cerrarSesion.Text = "Cerrar sesión";
            Button_listado_cerrarSesion.UseVisualStyleBackColor = false;
            Button_listado_cerrarSesion.Click += Button_listado_cerrarSesion_Click;
            // 
            // dataGrid_ventas
            // 
            dataGrid_ventas.AllowUserToAddRows = false;
            dataGrid_ventas.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = Color.LightGray;
            dataGrid_ventas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGrid_ventas.BackgroundColor = Color.White;
            dataGrid_ventas.BorderStyle = BorderStyle.None;
            dataGrid_ventas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.MediumAquamarine;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGrid_ventas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGrid_ventas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.MediumAquamarine;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGrid_ventas.DefaultCellStyle = dataGridViewCellStyle3;
            dataGrid_ventas.EnableHeadersVisualStyles = false;
            dataGrid_ventas.Location = new Point(3, 135);
            dataGrid_ventas.Name = "dataGrid_ventas";
            dataGrid_ventas.ReadOnly = true;
            dataGrid_ventas.Size = new Size(683, 296);
            dataGrid_ventas.TabIndex = 2;
            dataGrid_ventas.CellContentClick += CeldaPresionada;
            // 
            // Button_registrar_venta
            // 
            Button_registrar_venta.BackColor = Color.White;
            Button_registrar_venta.FlatAppearance.BorderSize = 0;
            Button_registrar_venta.FlatStyle = FlatStyle.Flat;
            Button_registrar_venta.ForeColor = Color.DarkGreen;
            Button_registrar_venta.Location = new Point(553, 44);
            Button_registrar_venta.Name = "Button_registrar_venta";
            Button_registrar_venta.Padding = new Padding(5);
            Button_registrar_venta.Size = new Size(111, 32);
            Button_registrar_venta.TabIndex = 4;
            Button_registrar_venta.Text = "Registrar venta";
            Button_registrar_venta.UseVisualStyleBackColor = false;
            Button_registrar_venta.Click += Button_registrar_venta_Click;
            // 
            // input_search_venta
            // 
            input_search_venta.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            input_search_venta.Location = new Point(183, 95);
            input_search_venta.Name = "input_search_venta";
            input_search_venta.PlaceholderText = "Buscar...";
            input_search_venta.Size = new Size(328, 25);
            input_search_venta.TabIndex = 5;
            input_search_venta.TextChanged += Input_search;
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label_username);
            panel1.Controls.Add(dataGrid_ventas);
            panel1.Controls.Add(input_search_venta);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(Button_registrar_venta);
            panel1.Controls.Add(Button_listado_cerrarSesion);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(701, 460);
            panel1.TabIndex = 6;
            // 
            // label_username
            // 
            label_username.AutoSize = true;
            label_username.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_username.Location = new Point(25, 13);
            label_username.Name = "label_username";
            label_username.Size = new Size(0, 15);
            label_username.TabIndex = 6;
            // 
            // FormListado
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Modulo_ventas.Properties.Resources.Ventas;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(724, 481);
            Controls.Add(panel1);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormListado";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Listado de ventas";
            Load += FormListado_Load;
            ((System.ComponentModel.ISupportInitialize)dataGrid_ventas).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button Button_listado_cerrarSesion;
        private DataGridView dataGrid_ventas;
        private Button Button_registrar_venta;
        private TextBox input_search_venta;
        private Panel panel1;
        private Label label_username;
    }
}