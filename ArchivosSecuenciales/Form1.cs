using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ArchivosSecuenciales
{
    public partial class Form1 : Form
    {
        private string? archivoActual = null;
        private List<Registro> registros = new();

        public Form1()
        {
            InitializeComponent();
        }

        // ── Helpers ───────────────────────────────────────────────────
        private void ActualizarLista()
        {
            listView.Items.Clear();
            foreach (var r in registros)
            {
                var item = new ListViewItem(r.Nombre);
                item.SubItems.Add(r.Descripcion);
                item.Tag = r;
                listView.Items.Add(item);
            }
        }

        private void ActualizarTitulo()
        {
            lblArchivoActual.Text = archivoActual != null
                ? $"📄 {archivoActual}"
                : "Sin archivo abierto";
        }

        private bool VerificarArchivo()
        {
            if (archivoActual == null)
            {
                MessageBox.Show("Primero crea o abre un archivo.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void GuardarEnDisco()
        {
            if (archivoActual == null) return;
            var lineas = registros.Select(r => $"{EscaparCampo(r.Nombre)}|{EscaparCampo(r.Descripcion)}");
            File.WriteAllLines(archivoActual, lineas);
        }

        private void CargarDesdeDisco(string ruta)
        {
            registros.Clear();
            if (!File.Exists(ruta)) return;
            foreach (var linea in File.ReadAllLines(ruta))
            {
                var partes = linea.Split('|');
                if (partes.Length >= 2)
                    registros.Add(new Registro(DesescaparCampo(partes[0]), DesescaparCampo(partes[1])));
            }
        }

        private static string EscaparCampo(string s) =>
            s.Replace("\\", "\\\\").Replace("|", "\\|").Replace("\n", "\\n");

        private static string DesescaparCampo(string s) =>
            s.Replace("\\n", "\n").Replace("\\|", "|").Replace("\\\\", "\\");

        // ── Menú: Archivo ─────────────────────────────────────────────
        private void mnuCrear_Click(object sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog { Filter = "Archivos de texto|*.txt|Todos|*.*", Title = "Crear archivo" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            archivoActual = dlg.FileName;
            registros.Clear();
            File.WriteAllText(archivoActual, "");
            ActualizarLista();
            ActualizarTitulo();
            MessageBox.Show("Archivo creado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuAbrir_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog { Filter = "Archivos de texto|*.txt|Todos|*.*", Title = "Abrir archivo" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            archivoActual = dlg.FileName;
            CargarDesdeDisco(archivoActual);
            ActualizarLista();
            ActualizarTitulo();
        }

        private void mnuGuardar_Click(object sender, EventArgs e)
        {
            if (!VerificarArchivo()) return;
            GuardarEnDisco();
            MessageBox.Show("Archivo guardado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuRenombrar_Click(object sender, EventArgs e)
        {
            if (!VerificarArchivo()) return;
            using var dlg = new SaveFileDialog
            {
                Filter = "Archivos de texto|*.txt|Todos|*.*",
                Title = "Renombrar archivo",
                FileName = Path.GetFileName(archivoActual!)
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            GuardarEnDisco();
            File.Move(archivoActual!, dlg.FileName, overwrite: true);
            archivoActual = dlg.FileName;
            ActualizarTitulo();
            MessageBox.Show("Archivo renombrado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuMover_Click(object sender, EventArgs e)
        {
            if (!VerificarArchivo()) return;
            using var dlg = new SaveFileDialog
            {
                Filter = "Archivos de texto|*.txt|Todos|*.*",
                Title = "Mover archivo a...",
                FileName = Path.GetFileName(archivoActual!)
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            GuardarEnDisco();
            File.Move(archivoActual!, dlg.FileName, overwrite: true);
            archivoActual = dlg.FileName;
            ActualizarTitulo();
            MessageBox.Show("Archivo movido.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuCopiar_Click(object sender, EventArgs e)
        {
            if (!VerificarArchivo()) return;
            GuardarEnDisco();
            using var dlg = new SaveFileDialog
            {
                Filter = "Archivos de texto|*.txt|Todos|*.*",
                Title = "Copiar archivo como...",
                FileName = "copia_" + Path.GetFileName(archivoActual!)
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            File.Copy(archivoActual!, dlg.FileName, overwrite: true);
            MessageBox.Show($"Archivo copiado en:\n{dlg.FileName}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuPropiedades_Click(object sender, EventArgs e)
        {
            if (!VerificarArchivo()) return;
            var fi = new FileInfo(archivoActual!);
            var info = $"Ruta completa:      {fi.FullName}\n" +
                       $"Nombre:             {fi.Name}\n" +
                       $"Directorio:         {fi.DirectoryName}\n" +
                       $"Extensión:          {fi.Extension}\n" +
                       $"Tamaño:             {fi.Length:N0} bytes\n" +
                       $"Creado:             {fi.CreationTime}\n" +
                       $"Modificado:         {fi.LastWriteTime}\n" +
                       $"Último acceso:      {fi.LastAccessTime}\n" +
                       $"Solo lectura:       {fi.IsReadOnly}\n" +
                       $"Registros cargados: {registros.Count}";

            using var frm = new FormPropiedades(info);
            frm.ShowDialog(this);
        }

        // ── Registros ─────────────────────────────────────────────────
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!VerificarArchivo()) return;
            var nombre = txtNombre.Text.Trim();
            var desc   = txtDescripcion.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("El campo Nombre es obligatorio.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }
            registros.Add(new Registro(nombre, desc));
            GuardarEnDisco();
            ActualizarLista();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtNombre.Focus();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (!VerificarArchivo()) return;
            if (listView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecciona un registro para borrar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var item = listView.SelectedItems[0];
            if (MessageBox.Show($"¿Borrar el registro «{item.Text}»?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            registros.Remove((Registro)item.Tag!);
            GuardarEnDisco();
            ActualizarLista();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!VerificarArchivo()) return;

            using var frm = new FormBuscar();
            if (frm.ShowDialog(this) != DialogResult.OK) return;

            var termino = frm.Termino.ToLower();

            foreach (ListViewItem i in listView.Items)
                i.BackColor = System.Drawing.Color.White;

            var encontrados = listView.Items.Cast<ListViewItem>()
                .Where(i => i.Text.ToLower().Contains(termino))
                .ToList();

            if (encontrados.Count == 0)
            {
                MessageBox.Show("No se encontraron registros con ese nombre.", "Sin resultados",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            listView.SelectedItems.Clear();
            foreach (var item in encontrados)
            {
                item.BackColor = System.Drawing.Color.FromArgb(255, 255, 180);
                item.Selected  = true;
            }
            listView.EnsureVisible(encontrados[0].Index);
            MessageBox.Show($"Se encontraron {encontrados.Count} registro(s).", "Resultado",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void listView_DoubleClick(object sender, EventArgs e)
        {
            if (!VerificarArchivo()) return;
            if (listView.SelectedItems.Count == 0) return;

            var item = listView.SelectedItems[0];
            var reg  = (Registro)item.Tag!;

            using var frm = new FormModificar(reg.Nombre, reg.Descripcion);
            if (frm.ShowDialog(this) != DialogResult.OK) return;

            reg.Nombre      = frm.NuevoNombre;
            reg.Descripcion = frm.NuevaDescripcion;
            GuardarEnDisco();
            ActualizarLista();
        }
    }

    // ── Modelo ────────────────────────────────────────────────────────
    public class Registro
    {
        public string Nombre      { get; set; }
        public string Descripcion { get; set; }
        public Registro(string nombre, string descripcion)
        {
            Nombre      = nombre;
            Descripcion = descripcion;
        }
    }
}
