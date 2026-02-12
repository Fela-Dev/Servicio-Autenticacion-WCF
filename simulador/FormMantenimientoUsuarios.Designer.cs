namespace simulador
{
    partial class FormMantenimientoUsuarios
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
            lblTitle = new Label();
            labelIdentificacion = new Label();
            labelNombre = new Label();
            labelApellido1 = new Label();
            labelApellido2 = new Label();
            labelCorreo = new Label();
            labelUsuario = new Label();
            labelContrasena = new Label();
            labelEstado = new Label();
            labelTipo = new Label();
            labelBuscar = new Label();
            btnBuscar = new Button();
            btnGuardar = new Button();
            txtIdentificacion = new TextBox();
            txtApellido1 = new TextBox();
            txtNombre = new TextBox();
            txtApellido2 = new TextBox();
            txtCorreo = new TextBox();
            txtBuscarCedula = new TextBox();
            txtUsuario = new TextBox();
            txtContrasena = new TextBox();
            cmbEstado = new ComboBox();
            cmbTipo = new ComboBox();
            cmbMant = new ComboBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(390, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(170, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Mantenimiento Usuarios";
            // 
            // labelIdentificacion
            // 
            labelIdentificacion.AutoSize = true;
            labelIdentificacion.Location = new Point(26, 133);
            labelIdentificacion.Name = "labelIdentificacion";
            labelIdentificacion.Size = new Size(102, 20);
            labelIdentificacion.TabIndex = 1;
            labelIdentificacion.Text = "Identificación:";
            // 
            // labelNombre
            // 
            labelNombre.AutoSize = true;
            labelNombre.Location = new Point(26, 191);
            labelNombre.Name = "labelNombre";
            labelNombre.Size = new Size(67, 20);
            labelNombre.TabIndex = 2;
            labelNombre.Text = "Nombre:";
            // 
            // labelApellido1
            // 
            labelApellido1.AutoSize = true;
            labelApellido1.Location = new Point(26, 252);
            labelApellido1.Name = "labelApellido1";
            labelApellido1.Size = new Size(81, 20);
            labelApellido1.TabIndex = 3;
            labelApellido1.Text = "Apellido 1:";
            // 
            // labelApellido2
            // 
            labelApellido2.AutoSize = true;
            labelApellido2.Location = new Point(33, 332);
            labelApellido2.Name = "labelApellido2";
            labelApellido2.Size = new Size(81, 20);
            labelApellido2.TabIndex = 4;
            labelApellido2.Text = "Apellido 2:";
            // 
            // labelCorreo
            // 
            labelCorreo.AutoSize = true;
            labelCorreo.Location = new Point(255, 131);
            labelCorreo.Name = "labelCorreo";
            labelCorreo.Size = new Size(57, 20);
            labelCorreo.TabIndex = 5;
            labelCorreo.Text = "Correo:";
            // 
            // labelUsuario
            // 
            labelUsuario.AutoSize = true;
            labelUsuario.Location = new Point(255, 192);
            labelUsuario.Name = "labelUsuario";
            labelUsuario.Size = new Size(62, 20);
            labelUsuario.TabIndex = 6;
            labelUsuario.Text = "Usuario:";
            // 
            // labelContrasena
            // 
            labelContrasena.AutoSize = true;
            labelContrasena.Location = new Point(255, 312);
            labelContrasena.Name = "labelContrasena";
            labelContrasena.Size = new Size(86, 20);
            labelContrasena.TabIndex = 7;
            labelContrasena.Text = "Contraseña:";
            // 
            // labelEstado
            // 
            labelEstado.AutoSize = true;
            labelEstado.Location = new Point(551, 196);
            labelEstado.Name = "labelEstado";
            labelEstado.Size = new Size(57, 20);
            labelEstado.TabIndex = 8;
            labelEstado.Text = "Estado:";
            // 
            // labelTipo
            // 
            labelTipo.AutoSize = true;
            labelTipo.Location = new Point(551, 257);
            labelTipo.Name = "labelTipo";
            labelTipo.Size = new Size(42, 20);
            labelTipo.TabIndex = 9;
            labelTipo.Text = "Tipo:";
            // 
            // labelBuscar
            // 
            labelBuscar.AutoSize = true;
            labelBuscar.Location = new Point(218, 76);
            labelBuscar.Name = "labelBuscar";
            labelBuscar.Size = new Size(58, 20);
            labelBuscar.TabIndex = 10;
            labelBuscar.Text = "Cédula:";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(522, 75);
            btnBuscar.Margin = new Padding(3, 4, 3, 4);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(86, 31);
            btnBuscar.TabIndex = 11;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(682, 425);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(86, 31);
            btnGuardar.TabIndex = 12;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtIdentificacion
            // 
            txtIdentificacion.Location = new Point(97, 129);
            txtIdentificacion.Margin = new Padding(3, 4, 3, 4);
            txtIdentificacion.Name = "txtIdentificacion";
            txtIdentificacion.Size = new Size(114, 27);
            txtIdentificacion.TabIndex = 13;
            // 
            // txtApellido1
            // 
            txtApellido1.Location = new Point(97, 257);
            txtApellido1.Margin = new Padding(3, 4, 3, 4);
            txtApellido1.Name = "txtApellido1";
            txtApellido1.Size = new Size(114, 27);
            txtApellido1.TabIndex = 14;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(97, 203);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(114, 27);
            txtNombre.TabIndex = 15;
            // 
            // txtApellido2
            // 
            txtApellido2.Location = new Point(97, 337);
            txtApellido2.Margin = new Padding(3, 4, 3, 4);
            txtApellido2.Name = "txtApellido2";
            txtApellido2.Size = new Size(114, 27);
            txtApellido2.TabIndex = 18;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(319, 147);
            txtCorreo.Margin = new Padding(3, 4, 3, 4);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(228, 27);
            txtCorreo.TabIndex = 17;
            // 
            // txtBuscarCedula
            // 
            txtBuscarCedula.Location = new Point(319, 65);
            txtBuscarCedula.Margin = new Padding(3, 4, 3, 4);
            txtBuscarCedula.Name = "txtBuscarCedula";
            txtBuscarCedula.Size = new Size(171, 27);
            txtBuscarCedula.TabIndex = 16;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(319, 200);
            txtUsuario.Margin = new Padding(3, 4, 3, 4);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(114, 27);
            txtUsuario.TabIndex = 19;
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(319, 312);
            txtContrasena.Margin = new Padding(3, 4, 3, 4);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(171, 27);
            txtContrasena.TabIndex = 20;
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Items.AddRange(new object[] { "Activo", "Inactivo" });
            cmbEstado.Location = new Point(653, 196);
            cmbEstado.Margin = new Padding(3, 4, 3, 4);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(138, 28);
            cmbEstado.TabIndex = 21;
            // 
            // cmbTipo
            // 
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Empleado", "Cliente" });
            cmbTipo.Location = new Point(653, 260);
            cmbTipo.Margin = new Padding(3, 4, 3, 4);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(138, 28);
            cmbTipo.TabIndex = 22;
            // 
            // cmbMant
            // 
            cmbMant.FormattingEnabled = true;
            cmbMant.Items.AddRange(new object[] { "Nuevo", "Actulizar", "Cambiar Estado" });
            cmbMant.Location = new Point(522, 425);
            cmbMant.Margin = new Padding(3, 4, 3, 4);
            cmbMant.Name = "cmbMant";
            cmbMant.Size = new Size(138, 28);
            cmbMant.TabIndex = 23;
            cmbMant.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // FormMantenimientoUsuarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(cmbMant);
            Controls.Add(cmbTipo);
            Controls.Add(cmbEstado);
            Controls.Add(txtContrasena);
            Controls.Add(txtUsuario);
            Controls.Add(txtBuscarCedula);
            Controls.Add(txtCorreo);
            Controls.Add(txtApellido2);
            Controls.Add(txtNombre);
            Controls.Add(txtApellido1);
            Controls.Add(txtIdentificacion);
            Controls.Add(btnGuardar);
            Controls.Add(btnBuscar);
            Controls.Add(labelBuscar);
            Controls.Add(labelTipo);
            Controls.Add(labelEstado);
            Controls.Add(labelContrasena);
            Controls.Add(labelUsuario);
            Controls.Add(labelCorreo);
            Controls.Add(labelApellido2);
            Controls.Add(labelApellido1);
            Controls.Add(labelNombre);
            Controls.Add(labelIdentificacion);
            Controls.Add(lblTitle);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormMantenimientoUsuarios";
            Text = "Mantenimiento Usuarios";
            Load += FormMantenimientoUsuarios_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label labelIdentificacion;
        private Label labelNombre;
        private Label labelApellido1;
        private Label labelApellido2;
        private Label labelCorreo;
        private Label labelUsuario;
        private Label labelContrasena;
        private Label labelEstado;
        private Label labelTipo;
        private Label labelBuscar;
        private Button btnBuscar;
        private Button btnGuardar;
        private TextBox txtIdentificacion;
        private TextBox txtApellido1;
        private TextBox txtNombre;
        private TextBox txtApellido2;
        private TextBox txtCorreo;
        private TextBox txtBuscarCedula;
        private TextBox txtUsuario;
        private TextBox txtContrasena;
        private ComboBox cmbEstado;
        private ComboBox cmbTipo;
        private ComboBox cmbMant;
    }
}