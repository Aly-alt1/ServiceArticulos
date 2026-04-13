using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormsArticulos
{
    public partial class Form1 : Form
    {
        ServiceArticulos.WebArticulosSoapClient wsArt = new ServiceArticulos.WebArticulosSoapClient();
        public Form1()
        {
            InitializeComponent();
            Cargar();
        }

        private void menuArticulosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmInventario frmInvenario = new FrmInventario();
            frmInvenario.Visible = true;
            Cargar();
        }

        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCatalogos frmCatalogos = new FrmCatalogos();
            frmCatalogos.Visible = true;
            Cargar();
        }

        private void menuProveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmProveedor frmProveedor = new FrmProveedor();
            frmProveedor.Visible = true;
            Cargar();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void Cargar()
        {
            try
            {
                dataGridView1.Columns.Clear();
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.ReadOnly = true;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

                var datosCompletos = wsArt.GetVistaMenu();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = datosCompletos;
            }
            catch (Exception ex)
            {
               MessageBox.Show("Error al cargar la base de datos principal");
            }
        }
    }
}
