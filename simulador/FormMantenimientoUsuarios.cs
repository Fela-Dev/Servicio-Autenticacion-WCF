using System;
using System.Drawing.Text;
using System.Windows.Forms;
using ClienteWS2;
namespace simulador
{
    public partial class FormMantenimientoUsuarios : Form
    {
        public FormMantenimientoUsuarios()
        {
            InitializeComponent();
        }

        // Botón Buscar: ejemplo simple que completa campos si encuentra la cédula "123456"
        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            try {
                Usuario usuarioConsultado;
                ClienteWS2.Class1 cliente = new ClienteWS2.Class1();
                String xml = cliente.GenerarXml(identificacion: txtBuscarCedula.Text);
                cliente.ConsultaUsuario(xml);
                var cedula = txtBuscarCedula.Text?.Trim();
                if (string.IsNullOrEmpty(cedula))
                {
                    MessageBox.Show("Ingrese una cédula para buscar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBuscarCedula.Focus();

                    return;
                }
                //LLenar campitos 🔥🔥🔥
                usuarioConsultado = cliente.ConsultaUsuario(xml);
                txtIdentificacion.Text = usuarioConsultado.identificacion;
                txtNombre.Text = usuarioConsultado.nombre;
                txtApellido1.Text = usuarioConsultado.apellido1;
                txtApellido2.Text = usuarioConsultado.apellido2;
                txtCorreo.Text = usuarioConsultado.correo;
                txtUsuario.Text = usuarioConsultado.usuario;
                txtContrasena.Text = usuarioConsultado.contrasena;
                cmbEstado.SelectedItem = usuarioConsultado.estado;
                if (usuarioConsultado.tipo == "1")
                {
                    cmbTipo.SelectedItem = "Cliente";
                }
                else if (usuarioConsultado.tipo == "2")
                {
                    cmbTipo.SelectedItem = "Empleado";
                }




            }
            catch(Exception ex)
            {
                MessageBox.Show("Errocito: "+ex.Message);
            }
            }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            /*
             Nuevo
            Actulizar
            Cambiar Estado
            */
            try
            {
                int tipo = 0;
                if (cmbMant.SelectedItem.ToString() == "Nuevo")
                {
                    GuardarUsuario();
                }
                else if (cmbMant.SelectedItem.ToString() == "Actulizar")
                {
                    ActualizarUsuario();
                }
                else if (cmbMant.SelectedItem.ToString() == "Cambiar Estado")

                {
                    MessageBox.Show(cmbMant.SelectedItem.ToString());
                    CambiarEstadoUsuario();
                }
                else
                {
                    MessageBox.Show("?");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }




        }
        private void GuardarUsuario()
        {
            int tipo = 0;
            if (cmbTipo.SelectedItem.ToString() == "Cliente")
            {
                //MessageBox.Show("Seleccione un estado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tipo = 1;
            }
            else if (cmbTipo.SelectedItem.ToString() == "Empleado")
            {
                tipo = 2;
            }
            ClienteWS2.Class1 cliente = new ClienteWS2.Class1();
            String xml = cliente.GenerarXml(
                txtIdentificacion.Text,
                txtNombre.Text,
                txtApellido1.Text,
                txtApellido2.Text,
                txtCorreo.Text,
                txtUsuario.Text,
                txtContrasena.Text,
                cmbEstado.SelectedItem?.ToString() ?? "activo",
                tipo.ToString());

            // Validaciones mínimas
            if (string.IsNullOrWhiteSpace(txtIdentificacion.Text))
            {
                MessageBox.Show("La identificación es obligatoria.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdentificacion.Focus();
                return;
            }

            // Aquí puede construir el XML con la estructura que indicó y enviarlo a su servicio
            var estado = cmbEstado.SelectedItem?.ToString() ?? "";
            //var tipo = cmbTipo.SelectedItem?.ToString() ?? "";
            String m = cliente.InsertarUsuario(xml);
            MessageBox.Show("Listo.\nEstado: " + m, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        private void ActualizarUsuario()
        {
            int tipo = 0;
            if (cmbTipo.SelectedItem.ToString() == "Cliente")
            {
                //MessageBox.Show("Seleccione un estado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tipo = 1;
            }
            else if (cmbTipo.SelectedItem.ToString() == "Empleado")
            {
                tipo = 2;
            }
            ClienteWS2.Class1 cliente = new ClienteWS2.Class1();
            String xml = cliente.GenerarXml(
                txtIdentificacion.Text,
                txtNombre.Text,
                txtApellido1.Text,
                txtApellido2.Text,
                txtCorreo.Text,
                txtUsuario.Text,
                txtContrasena.Text,
                cmbEstado.SelectedItem?.ToString() ?? "activo",
                tipo.ToString());

            // Validaciones mínimas
            if (string.IsNullOrWhiteSpace(txtIdentificacion.Text))
            {
                MessageBox.Show("La identificación es obligatoria.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdentificacion.Focus();
                return;
            }

            // Aquí puede construir el XML con la estructura que indicó y enviarlo a su servicio
            var estado = cmbEstado.SelectedItem?.ToString() ?? "";
            //var tipo = cmbTipo.SelectedItem?.ToString() ?? "";
            String m = cliente.ActualizarUsuario(xml, txtBuscarCedula.Text);
            MessageBox.Show("Listo.\n" + m, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);


        }
        private void CambiarEstadoUsuario()
        {
            int tipo = 0;
            if (cmbTipo.SelectedItem.ToString() == "Cliente")
            {
                //MessageBox.Show("Seleccione un estado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tipo = 1;
            }
            else if (cmbTipo.SelectedItem.ToString() == "Empleado")
            {
                tipo = 2;
            }
            ClienteWS2.Class1 cliente = new ClienteWS2.Class1();
            String xml = cliente.GenerarXml(
                txtIdentificacion.Text,
                txtNombre.Text,
                txtApellido1.Text,
                txtApellido2.Text,
                txtCorreo.Text,
                txtUsuario.Text,
                txtContrasena.Text,
                cmbEstado.SelectedItem?.ToString() ?? "activo",
                tipo.ToString());

            // Validaciones mínimas
            if (string.IsNullOrWhiteSpace(txtIdentificacion.Text))
            {
                MessageBox.Show("La identificación es obligatoria.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdentificacion.Focus();
                return;
            }

            // Aquí puede construir el XML con la estructura que indicó y enviarlo a su servicio
            var estado = cmbEstado.SelectedItem?.ToString() ?? "";
            //var tipo = cmbTipo.SelectedItem?.ToString() ?? "";
            String m = cliente.CambiarEstadoUsuario(xml);
            MessageBox.Show("Listo.\"" + m, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        public void LimpiarCampos()
        {
            txtIdentificacion.Clear();
            txtNombre.Clear();
            txtApellido1.Clear();
            txtApellido2.Clear();
            txtCorreo.Clear();
            txtUsuario.Clear();
            txtContrasena.Clear();
            cmbEstado.SelectedIndex = -1;
            cmbTipo.SelectedIndex = -1;
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FormMantenimientoUsuarios_Load(object sender, EventArgs e)
        {

        }
    }
}
