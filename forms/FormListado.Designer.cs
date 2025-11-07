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
            dataGridView1 = new DataGridView();
            label2 = new Label();
            Button_registrar_venta = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(182, 50);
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
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(10, 93);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(539, 345);
            dataGridView1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(156, 228);
            label2.Name = "label2";
            label2.Size = new Size(246, 20);
            label2.TabIndex = 3;
            label2.Text = "Próximamente listado de ventas...";
            // 
            // Button_registrar_venta
            // 
            Button_registrar_venta.Location = new Point(438, 29);
            Button_registrar_venta.Name = "Button_registrar_venta";
            Button_registrar_venta.Size = new Size(111, 32);
            Button_registrar_venta.TabIndex = 4;
            Button_registrar_venta.Text = "Registrar venta";
            Button_registrar_venta.UseVisualStyleBackColor = true;
            Button_registrar_venta.Click += Button_registrar_venta_Click;
            // 
            // FormListado
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Modulo_ventas.Properties.Resources.Ventas;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(570, 466);
            Controls.Add(Button_registrar_venta);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(Button_listado_cerrarSesion);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormListado";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Listado de ventas";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button Button_listado_cerrarSesion;
        private DataGridView dataGridView1;
        private Label label2;
        private Button Button_registrar_venta;
    }
}