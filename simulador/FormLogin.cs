using System;
using System.Drawing;
using System.Windows.Forms;
using ClienteWS2;
namespace simulador
{
    public partial class FormLogin : Form
    {
        private Label lblTitle;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblContrasena;
        private TextBox txtContrasena;
        private Button btnAcceder;

        public FormLogin()
        {
            // Cambia el nombre del método para evitar ambigüedad
            InicializarComponentes();
        }

        private void InicializarComponentes()
        {
            

            this.Text = "Iniciar sesión";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(360, 200);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblTitle = new Label()
            {
                Text = "Acceso al sistema",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            this.Controls.Add(lblTitle);

            lblUsuario = new Label()
            {
                Text = "Usuario:",
                AutoSize = true,
                Location = new Point(20, 60)
            };
            this.Controls.Add(lblUsuario);

            txtUsuario = new TextBox()
            {
                Name = "txtUsuario",
                Size = new Size(250, 23),
                Location = new Point(100, 56)
            };
            this.Controls.Add(txtUsuario);

            lblContrasena = new Label()
            {
                Text = "Contraseña:",
                AutoSize = true,
                Location = new Point(20, 95)
            };
            this.Controls.Add(lblContrasena);

            txtContrasena = new TextBox()
            {
                Name = "txtContrasena",
                Size = new Size(250, 23),
                Location = new Point(100, 91),
                UseSystemPasswordChar = true
            };
            this.Controls.Add(txtContrasena);

            btnAcceder = new Button()
            {
                Text = "Acceder",
                Size = new Size(90, 30),
                Location = new Point(260, 135)
            };
            btnAcceder.Click += BtnAcceder_Click;
            this.Controls.Add(btnAcceder);

            this.AcceptButton = btnAcceder;
        }

        private void BtnAcceder_Click(object? sender, EventArgs e)
        {
            try
            {
                Class1 servicio = new Class1();
                var usuario = txtUsuario.Text.Trim();
                var contrasena = txtContrasena.Text;



                if (string.IsNullOrEmpty(usuario))
                {
                    MessageBox.Show("Ingrese el nombre de usuario.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsuario.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(contrasena))
                {
                    MessageBox.Show("Ingrese la contraseña.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContrasena.Focus();
                    return;
                }
                String xml =servicio.GenerarXml(usuario: usuario, contrasena: contrasena);
                String id=servicio.ValidarUsuario(xml);
               
                    this.Visible = false;
                   FormPrincipal mainForm = new FormPrincipal(id);
                mainForm.Visible = true;
                MessageBox.Show("Acceso exitoso.", "Bienvenido: "+id, MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch(Exception ex)
            {
                MessageBox.Show("Error: "+ex.Message);
            }
            
            // Aquí va la lógica de autenticación. Actualmente muestra un mensaje de ejemplo.
            //MessageBox.Show($"Intentando acceder como '{usuario}'", "Acceso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Si el acceso es correcto:
            // this.DialogResult = DialogResult.OK;
            // this.Close();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
