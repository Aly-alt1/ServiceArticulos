using FormsArticulos.ServiceProveedores;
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
    public partial class FrmProveedor : Form
    {
        WebProveedoresSoapClient wsProv = new WebProveedoresSoapClient();

        int idSeleccionado = 0;
        public FrmProveedor()
        {
            InitializeComponent();
            ConfigurarGrid();
            CargarProveedores();
        }

        private void ConfigurarGrid()
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void CargarProveedores()
        {
            try
            {
                dataGridView1.DataSource = wsProv.GetTodosProveedores();
                if (dataGridView1.Columns["Id_proveedor"] != null)
                    dataGridView1.Columns["Id_proveedor"].Visible = false;
                dataGridView1.Columns["Rfc"].DisplayIndex = 0;
                dataGridView1.Columns["Razon_social"].DisplayIndex = 1;
                dataGridView1.Columns["Estatus"].DisplayIndex = 2;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRazonSocial.Text) || string.IsNullOrWhiteSpace(txtCalle.Text))
            {
                MessageBox.Show("La Razón Social y la Calle son obligatorias.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Proveedor p = new Proveedor();
                p.Id_proveedor = idSeleccionado;
                p.Rfc = txtRFC.Text;
                p.Razon_social = txtRazonSocial.Text;
                p.Nombre_contacto = txtNombre_Prov.Text;
                p.Tel_principal = txtTelefono.Text;
                p.Tel_movil = txtTel_Movil.Text;
                p.E_mail = txtEmail.Text;

                if (chbActivo.Checked && chbSuspendido.Checked)
                {
                    MessageBox.Show("Se guardará como activo");
                    p.Estatus = "Activo";
                }
                else if (chbSuspendido.Checked)
                {
                    p.Estatus = "Suspendido";
                }
                else
                {
                    p.Estatus = "Activo";
                }

                Direccion_Proveedor d = new Direccion_Proveedor();
                d.Calle = txtCalle.Text;
                d.Colonia = txtColonia.Text;
                d.Cod_postal = txtCod_Postal.Text;
                d.Localidad = txtLocalidad.Text;
                d.Pais = txtPais.Text;
                d.Num_inter = txtNum_Inter.Text;
                d.Num_exter = txtNum_Exter.Text;

                if (wsProv.Guardar(p, d))
                {
                    MessageBox.Show("Datos guardados exitosamente");
                    LimpiarFormulario();
                    CargarProveedores();
                    chbActivo.Checked = false;
                    chbSuspendido.Checked = false;
                }
                else
                {
                    MessageBox.Show("Hubo un problema al guardar en la base de datos");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                int idFila = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["Id_proveedor"].Value);
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

                if (dataGridView1.Columns[e.ColumnIndex].Name == "ColumnaEditar")
                {
                    idSeleccionado = idFila;

                    txtRazonSocial.Text = fila.Cells["Razon_social"].Value?.ToString();
                    txtRFC.Text = fila.Cells["Rfc"].Value?.ToString();
                    txtNombre_Prov.Text = fila.Cells["Nombre_contacto"].Value?.ToString();
                    txtTelefono.Text = fila.Cells["Tel_principal"].Value?.ToString();
                    txtTel_Movil.Text = fila.Cells["Tel_movil"].Value?.ToString();
                    txtEmail.Text = fila.Cells["E_mail"].Value?.ToString();

                    txtCalle.Text = fila.Cells["Calle"].Value?.ToString();
                    txtColonia.Text = fila.Cells["Colonia"].Value?.ToString();
                    txtCod_Postal.Text = fila.Cells["Cod_postal"].Value?.ToString();
                    txtLocalidad.Text = fila.Cells["Localidad"].Value?.ToString();
                    txtPais.Text = fila.Cells["Pais"].Value?.ToString();
                    txtNum_Inter.Text = fila.Cells["Num_inter"].Value?.ToString();
                    txtNum_Exter.Text = fila.Cells["Num_exter"].Value?.ToString();

                    string estatusBD = fila.Cells["Estatus"].Value?.ToString();
                    if (estatusBD == "Activo")
                    {
                        chbActivo.Checked = true;
                        chbSuspendido.Checked = false;
                    }
                    else
                    {
                        chbActivo.Checked = false;
                        chbSuspendido.Checked = true;
                    }

                    txtRazonSocial.ReadOnly = true;
                    txtRFC.ReadOnly = true;
                }

                if (dataGridView1.Columns[e.ColumnIndex].Name == "ColumnaEliminar")
                {
                        bool seBorro = wsProv.Eliminar(idFila);

                        if (seBorro == true)
                        {
                            MessageBox.Show("Se borró correctamente.");
                            LimpiarFormulario();
                            CargarProveedores();
                        }
                        else
                        {
                            MessageBox.Show("No se puede borrar. Seguro tiene productos registrados.");
                        }
                    
                }
            }

        }

        private void LimpiarFormulario()
        {
            idSeleccionado = 0;
            txtRazonSocial.ReadOnly = false;
            txtRFC.ReadOnly = false;

            txtRazonSocial.Clear();
            txtRFC.Clear();
            txtNombre_Prov.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtCalle.Clear();
            txtColonia.Clear();
            txtCod_Postal.Clear();
            txtLocalidad.Clear();
        }
    }
}
