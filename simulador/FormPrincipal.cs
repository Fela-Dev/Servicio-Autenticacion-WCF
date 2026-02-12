namespace simulador
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal(String id)
        {
            String usuarioId = id;
            InitializeComponent();
            AjustarContenido(usuarioId);
        }

        private void mantenimientoClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMantenimientoClientes formClientes = new FormMantenimientoClientes();

            this.Hide();
            formClientes.ShowDialog();
            this.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        public void AjustarContenido(String id)
        {
            if (id != "0")
            {

                ingresoProductosAlmacenToolStripMenuItem.Visible = false;

                mantenimientoClientesToolStripMenuItem.Visible = false;
                mantenimientoProductosToolStripMenuItem.Visible = false;
                mantenimientoToolStripMenuItem.Visible = false;

            }
            else
            {

                registroVentaToolStripMenuItem.Visible = false;

            }
        }
        private void registroVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormRegistroVenta formRegistro = new FormRegistroVenta();
            this.Hide();
            formRegistro.ShowDialog();
            this.Show();
        }

        private void mantToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMantenimientoProvedores formMantenimientoProvedores = new FormMantenimientoProvedores();
            this.Hide();
            formMantenimientoProvedores.ShowDialog();
            this.Show();
        }

        private void ingresoProductosAlmacenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCompraProductos formCompraProductos = new FormCompraProductos();
            this.Hide();
            formCompraProductos.ShowDialog();
            this.Show();


        }

        private void mantenimientoProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMantenimientoProductos formMantenimientoProductos = new FormMantenimientoProductos();
            this.Hide();
            formMantenimientoProductos.ShowDialog();
            this.Show();
        }

        private void mantenimientoUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMantenimientoUsuarios formMantenimientoUsuarios = new FormMantenimientoUsuarios();
            this.Hide();
            formMantenimientoUsuarios.ShowDialog();
            this.Show();

        }
    }
}
