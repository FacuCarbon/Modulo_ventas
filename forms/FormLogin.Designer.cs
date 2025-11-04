namespace Modulo_venas.forms
{
    partial class FormLogin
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
            label_titulo_login = new Label();
            label_login_usuario = new Label();
            label_login_contraseña = new Label();
            input_login_usuario = new TextBox();
            input_login_contraseña = new TextBox();
            Button_login_ingresar = new Button();
            Button_login_limpiar = new Button();
            Link_login_registro = new LinkLabel();
            label1 = new Label();
            button_login_verContraseña = new Button();
            SuspendLayout();
            // 
            // label_titulo_login
            // 
            label_titulo_login.AutoSize = true;
            label_titulo_login.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_titulo_login.Location = new Point(114, 45);
            label_titulo_login.Name = "label_titulo_login";
            label_titulo_login.Size = new Size(264, 30);
            label_titulo_login.TabIndex = 0;
            label_titulo_login.Text = "¡Bienvenido nuevamente!";
            // 
            // label_login_usuario
            // 
            label_login_usuario.AutoSize = true;
            label_login_usuario.Location = new Point(112, 120);
            label_login_usuario.Name = "label_login_usuario";
            label_login_usuario.Size = new Size(47, 15);
            label_login_usuario.TabIndex = 1;
            label_login_usuario.Text = "Usuario";
            // 
            // label_login_contraseña
            // 
            label_login_contraseña.AutoSize = true;
            label_login_contraseña.Location = new Point(114, 169);
            label_login_contraseña.Name = "label_login_contraseña";
            label_login_contraseña.Size = new Size(67, 15);
            label_login_contraseña.TabIndex = 2;
            label_login_contraseña.Text = "Contraseña";
            // 
            // input_login_usuario
            // 
            input_login_usuario.Location = new Point(194, 117);
            input_login_usuario.Name = "input_login_usuario";
            input_login_usuario.PlaceholderText = "Ingrese su usuario...";
            input_login_usuario.Size = new Size(160, 23);
            input_login_usuario.TabIndex = 3;
            // 
            // input_login_contraseña
            // 
            input_login_contraseña.Location = new Point(194, 166);
            input_login_contraseña.Name = "input_login_contraseña";
            input_login_contraseña.PlaceholderText = "Ingrese su contraseña...";
            input_login_contraseña.Size = new Size(160, 23);
            input_login_contraseña.TabIndex = 4;
            // 
            // Button_login_ingresar
            // 
            Button_login_ingresar.Location = new Point(130, 220);
            Button_login_ingresar.Name = "Button_login_ingresar";
            Button_login_ingresar.Size = new Size(75, 23);
            Button_login_ingresar.TabIndex = 5;
            Button_login_ingresar.Text = "Ingresar";
            Button_login_ingresar.UseVisualStyleBackColor = true;
            Button_login_ingresar.Click += Button_login_ingresar_Click;
            // 
            // Button_login_limpiar
            // 
            Button_login_limpiar.Location = new Point(255, 220);
            Button_login_limpiar.Name = "Button_login_limpiar";
            Button_login_limpiar.Size = new Size(75, 23);
            Button_login_limpiar.TabIndex = 6;
            Button_login_limpiar.Text = "Limpiar";
            Button_login_limpiar.UseVisualStyleBackColor = true;
            Button_login_limpiar.Click += Button_login_limpiar_Click;
            // 
            // Link_login_registro
            // 
            Link_login_registro.AutoSize = true;
            Link_login_registro.Location = new Point(239, 290);
            Link_login_registro.Name = "Link_login_registro";
            Link_login_registro.Size = new Size(65, 15);
            Link_login_registro.TabIndex = 7;
            Link_login_registro.TabStop = true;
            Link_login_registro.Text = "¡Registrate!";
            Link_login_registro.LinkClicked += Link_login_registro_LinkClicked;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(130, 290);
            label1.Name = "label1";
            label1.Size = new Size(103, 15);
            label1.TabIndex = 8;
            label1.Text = "¿No tenés cuenta?";
            // 
            // button_login_verContraseña
            // 
            button_login_verContraseña.BackgroundImage = Modulo_ventas.Properties.Resources.Icon_eye_show;
            button_login_verContraseña.BackgroundImageLayout = ImageLayout.Zoom;
            button_login_verContraseña.Location = new Point(360, 166);
            button_login_verContraseña.Name = "button_login_verContraseña";
            button_login_verContraseña.Size = new Size(45, 23);
            button_login_verContraseña.TabIndex = 9;
            button_login_verContraseña.UseVisualStyleBackColor = true;
            button_login_verContraseña.Click += Button_login_verContraseña_Click;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(529, 450);
            Controls.Add(button_login_verContraseña);
            Controls.Add(label1);
            Controls.Add(Link_login_registro);
            Controls.Add(Button_login_limpiar);
            Controls.Add(Button_login_ingresar);
            Controls.Add(input_login_contraseña);
            Controls.Add(input_login_usuario);
            Controls.Add(label_login_contraseña);
            Controls.Add(label_login_usuario);
            Controls.Add(label_titulo_login);
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += FormLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_titulo_login;
        private Label label_login_usuario;
        private Label label_login_contraseña;
        private TextBox input_login_usuario;
        private TextBox input_login_contraseña;
        private Button Button_login_ingresar;
        private Button Button_login_limpiar;
        private LinkLabel Link_login_registro;
        private Label label1;
        private Button button_login_verContraseña;
    }
}