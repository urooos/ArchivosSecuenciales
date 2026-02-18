using System.Windows.Forms;

namespace ArchivosSecuenciales
{
    public partial class FormModificar : Form
    {
        public string NuevoNombre      => txtNombre.Text.Trim();
        public string NuevaDescripcion => txtDescripcion.Text.Trim();

        public FormModificar(string nombre, string descripcion)
        {
            InitializeComponent();
            txtNombre.Text      = nombre;
            txtDescripcion.Text = descripcion;
        }

        private void btnGuardar_Click(object sender, System.EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre no puede estar vacío.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }
    }
}
