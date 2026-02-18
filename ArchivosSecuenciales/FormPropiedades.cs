using System.Windows.Forms;

namespace ArchivosSecuenciales
{
    public partial class FormPropiedades : Form
    {
        public FormPropiedades(string info)
        {
            InitializeComponent();
            txtInfo.Text = info;
        }

        private void btnCerrar_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
    }
}
