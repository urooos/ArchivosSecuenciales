using System.Windows.Forms;

namespace ArchivosSecuenciales
{
    public partial class FormBuscar : Form
    {
        public string Termino => txtBuscar.Text.Trim();

        public FormBuscar()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, System.EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
