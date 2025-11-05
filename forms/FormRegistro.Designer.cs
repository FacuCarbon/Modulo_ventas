namespace Modulo_venas.forms
{
    partial class FormRegistro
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
            label1 = new Label();
            Link_registro_login = new LinkLabel();
            Button_registro_limpiar = new Button();
            Button_registro_registrar = new Button();
            input_registro_contraseña = new TextBox();
            input_registro_usuario = new TextBox();
            label_registro_contraseña = new Label();
            label_registro_usuario = new Label();
            label_titulo_registro = new Label();
            input_registro_confirmarContraseña = new TextBox();
            label_registro_confirmarContraseña = new Label();
            button_registro_verContraseña = new Button();
            button_registro_verConfirmarContraseña = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(191, 340);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 18;
            label1.Text = "¿Ya tenés cuenta?";
            // 
            // Link_registro_login
            // 
            Link_registro_login.AutoSize = true;
            Link_registro_login.Location = new Point(300, 340);
            Link_registro_login.Name = "Link_registro_login";
            Link_registro_login.Size = new Size(77, 15);
            Link_registro_login.TabIndex = 17;
            Link_registro_login.TabStop = true;
            Link_registro_login.Text = "¡Inicia sesión!";
            Link_registro_login.LinkClicked += Link_registro_login_LinkClicked;
            // 
            // Button_registro_limpiar
            // 
            Button_registro_limpiar.Location = new Point(293, 274);
            Button_registro_limpiar.Name = "Button_registro_limpiar";
            Button_registro_limpiar.Size = new Size(75, 23);
            Button_registro_limpiar.TabIndex = 16;
            Button_registro_limpiar.Text = "Limpiar";
            Button_registro_limpiar.UseVisualStyleBackColor = true;
            Button_registro_limpiar.Click += Button_registro_limpiar_Click;
            // 
            // Button_registro_registrar
            // 
            Button_registro_registrar.Location = new Point(168, 274);
            Button_registro_registrar.Name = "Button_registro_registrar";
            Button_registro_registrar.Size = new Size(75, 23);
            Button_registro_registrar.TabIndex = 15;
            Button_registro_registrar.Text = "Registrar";
            Button_registro_registrar.UseVisualStyleBackColor = true;
            Button_registro_registrar.Click += Button_registro_registrar_Click;
            // 
            // input_registro_contraseña
            // 
            input_registro_contraseña.Location = new Point(235, 174);
            input_registro_contraseña.Name = "input_registro_contraseña";
            input_registro_contraseña.PlaceholderText = "Ingrese su contraseña...";
            input_registro_contraseña.Size = new Size(160, 23);
            input_registro_contraseña.TabIndex = 14;
            // 
            // input_registro_usuario
            // 
            input_registro_usuario.Location = new Point(235, 125);
            input_registro_usuario.Name = "input_registro_usuario";
            input_registro_usuario.PlaceholderText = "Ingrese su usuario...";
            input_registro_usuario.Size = new Size(160, 23);
            input_registro_usuario.TabIndex = 13;
            // 
            // label_registro_contraseña
            // 
            label_registro_contraseña.AutoSize = true;
            label_registro_contraseña.Location = new Point(106, 177);
            label_registro_contraseña.Name = "label_registro_contraseña";
            label_registro_contraseña.Size = new Size(67, 15);
            label_registro_contraseña.TabIndex = 12;
            label_registro_contraseña.Text = "Contraseña";
            // 
            // label_registro_usuario
            // 
            label_registro_usuario.AutoSize = true;
            label_registro_usuario.Location = new Point(104, 128);
            label_registro_usuario.Name = "label_registro_usuario";
            label_registro_usuario.Size = new Size(47, 15);
            label_registro_usuario.TabIndex = 11;
            label_registro_usuario.Text = "Usuario";
            // 
            // label_titulo_registro
            // 
            label_titulo_registro.AutoSize = true;
            label_titulo_registro.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_titulo_registro.Location = new Point(191, 53);
            label_titulo_registro.Name = "label_titulo_registro";
            label_titulo_registro.Size = new Size(137, 30);
            label_titulo_registro.TabIndex = 10;
            label_titulo_registro.Text = "¡Bienvenido!";
            // 
            // input_registro_confirmarContraseña
            // 
            input_registro_confirmarContraseña.Location = new Point(235, 214);
            input_registro_confirmarContraseña.Name = "input_registro_confirmarContraseña";
            input_registro_confirmarContraseña.PlaceholderText = "Confirme su contraseña...";
            input_registro_confirmarContraseña.Size = new Size(160, 23);
            input_registro_confirmarContraseña.TabIndex = 21;
            // 
            // label_registro_confirmarContraseña
            // 
            label_registro_confirmarContraseña.AutoSize = true;
            label_registro_confirmarContraseña.Location = new Point(107, 217);
            label_registro_confirmarContraseña.Name = "label_registro_confirmarContraseña";
            label_registro_confirmarContraseña.Size = new Size(122, 15);
            label_registro_confirmarContraseña.TabIndex = 20;
            label_registro_confirmarContraseña.Text = "Confirmar contraseña";
            // 
            // button_registro_verContraseña
            // 
            button_registro_verContraseña.BackgroundImage = Modulo_ventas.Properties.Resources.Icon_eye_show;
            button_registro_verContraseña.BackgroundImageLayout = ImageLayout.Zoom;
            button_registro_verContraseña.Location = new Point(401, 174);
            button_registro_verContraseña.Name = "button_registro_verContraseña";
            button_registro_verContraseña.Size = new Size(45, 23);
            button_registro_verContraseña.TabIndex = 23;
            button_registro_verContraseña.UseVisualStyleBackColor = true;
            button_registro_verContraseña.Click += button_registro_verContraseña_Click;
            // 
            // button_registro_verConfirmarContraseña
            // 
            button_registro_verConfirmarContraseña.BackgroundImage = Modulo_ventas.Properties.Resources.Icon_eye_show;
            button_registro_verConfirmarContraseña.BackgroundImageLayout = ImageLayout.Zoom;
            button_registro_verConfirmarContraseña.Location = new Point(401, 214);
            button_registro_verConfirmarContraseña.Name = "button_registro_verConfirmarContraseña";
            button_registro_verConfirmarContraseña.Size = new Size(45, 23);
            button_registro_verConfirmarContraseña.TabIndex = 24;
            button_registro_verConfirmarContraseña.UseVisualStyleBackColor = true;
            button_registro_verConfirmarContraseña.Click += button_registro_verConfirmarContraseña_Click;
            // 
            // FormRegistro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(544, 450);
            Controls.Add(button_registro_verConfirmarContraseña);
            Controls.Add(button_registro_verContraseña);
            Controls.Add(input_registro_confirmarContraseña);
            Controls.Add(label_registro_confirmarContraseña);
            Controls.Add(label1);
            Controls.Add(Link_registro_login);
            Controls.Add(Button_registro_limpiar);
            Controls.Add(Button_registro_registrar);
            Controls.Add(input_registro_contraseña);
            Controls.Add(input_registro_usuario);
            Controls.Add(label_registro_contraseña);
            Controls.Add(label_registro_usuario);
            Controls.Add(label_titulo_registro);
            Name = "FormRegistro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro";
            Load += FormRegistro_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private LinkLabel Link_registro_login;
        private Button Button_registro_limpiar;
        private Button Button_registro_registrar;
        private TextBox input_registro_contraseña;
        private TextBox input_registro_usuario;
        private Label label_registro_contraseña;
        private Label label_registro_usuario;
        private Label label_titulo_registro;
        private TextBox input_registro_confirmarContraseña;
        private Label label_registro_confirmarContraseña;
        private Button button_registro_verContraseña;
        private Button button_registro_verConfirmarContraseña;
    }
}