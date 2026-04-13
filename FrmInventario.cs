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
    public partial class FrmInventario : Form
    {

        ServiceArticulos.WebArticulosSoapClient wsArt = new ServiceArticulos.WebArticulosSoapClient();
        ServiceClasificacion.WebClasificacionSoapClient wsClas = new ServiceClasificacion.WebClasificacionSoapClient();
        ServiceProveedores.WebProveedoresSoapClient wsProv = new ServiceProveedores.WebProveedoresSoapClient();

        public FrmInventario()
        {
            InitializeComponent();
            CargarCatalogos();
            listView1.View = View.List;
            ConfigurarGridBotones();
            CargarComboIVA();
            CargarComboUtilidad();
        }

        private void CargarCatalogos()
        {
            try
            {
                cmbCategoria.DataSource = wsClas.GetClasificaciones();
                cmbCategoria.DisplayMember = "Descripcion";
                cmbCategoria.ValueMember = "Id_clasificacion";

                cmbProveedor.DataSource = wsProv.GetProveedoresActivos();
                cmbProveedor.DisplayMember = "Razon_social";
                cmbProveedor.ValueMember = "Id_proveedor";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar combos: " + ex.Message);
            }
        }

        private void CargarComboUtilidad()
        {
            cmbUtilidad.Items.Clear();
            cmbUtilidad.Items.Add("5");
            cmbUtilidad.Items.Add("10");
            cmbUtilidad.Items.Add("15");
            cmbUtilidad.Items.Add("20");
            cmbUtilidad.Items.Add("25");
            cmbUtilidad.Items.Add("30");
            cmbUtilidad.SelectedIndex = 0;
        }
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCod_Barras.Text))
            {
                ActualizarGrid();
                return;
            }

            var lista = wsArt.GetVistaGlobal().Where(x => x.Codigo == txtCod_Barras.Text).ToList();
            dataGridView1.DataSource = lista;
        }
        private void CargarComboIVA()
        {
            cmbIva.Items.Clear();
            cmbIva.Items.Add("0");
            cmbIva.Items.Add("0.5");
            cmbIva.Items.Add("0.10");
            cmbIva.Items.Add("0.15");
            cmbIva.Items.Add("0.16");
            cmbIva.Items.Add("0.20");
            cmbIva.Items.Add("0.25");
            cmbIva.Items.Add("0.30");

            cmbIva.SelectedIndex = 4;
        }
        private void btnStockMin_Click_1(object sender, EventArgs e)
        {
            try { 
            var stockCritico = wsArt.GetStockMin();

            listView1.Items.Clear();
            listView1.Items.Add("--- Articulos que se necesitan rellenar ---");

            if (stockCritico == null || stockCritico.Length == 0)
            {
                listView1.Items.Add("No hay");
                return;
            }

            foreach (var art in stockCritico)
            {
                listView1.Items.Add(art.Descripcion + " | Stock: " + art.Stock);
            }
        }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar stock mínimo");
            }
        }
   

        private void ConfigurarGridBotones()
        {
            dataGridView1.Columns.Clear();

            DataGridViewButtonColumn btnEditar = new DataGridViewButtonColumn();
            btnEditar.Name = "ColumnaEditar";
            btnEditar.HeaderText = "Editar";
            btnEditar.Text = "Editar";
            btnEditar.UseColumnTextForButtonValue = true;
            dataGridView1.Columns.Add(btnEditar);

            DataGridViewButtonColumn btnEliminar = new DataGridViewButtonColumn();
            btnEliminar.Name = "ColumnaEliminar";
            btnEliminar.HeaderText = "Eliminar";
            btnEliminar.Text = "Borrar";
            btnEliminar.UseColumnTextForButtonValue = true;
            dataGridView1.Columns.Add(btnEliminar);
        }

        private void ActualizarGrid()
        {
            
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.ReadOnly = true;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;

                var lista = wsArt.GetVistaGlobal();
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = lista;
            
        }

        private void LimpiarFormulario()
        {
            txtCod_Barras.Clear();
            txtCod_Barras.ReadOnly = false;
            txtCod_Asociado.Clear();
            txtCod_Interno.Clear();
            txtArticulo.Clear();
            txt_DescripCorta.Clear();
            txtPrecio.Clear();
            cmbIva.SelectedIndex = 4;
            txtCantidad.Clear();
            txtPuntos.Clear();
            txtStock.Clear();
            txtStockMin.Clear();
            lblPrecio_Venta.Text = "label1";

            rbDisponible.Checked = false;
            rbNo_Disponible.Checked = false;
            rbVisible.Checked = false;
            rbOculto.Checked = false;
            rbKitAfirmativo.Checked = false;
            rbNoKit.Checked = true;

            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
        }

        private void panelInfo_Paint(object sender, PaintEventArgs e) { }
        private void txtCod_Barras_TextChanged(object sender, EventArgs e) { }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCod_Barras.Text) || string.IsNullOrWhiteSpace(txtPrecio.Text))
                {
                    MessageBox.Show("El código de barras y el precio son obligatorios.");
                    return;
                }

                ServiceArticulos.Articulos art = new ServiceArticulos.Articulos();

                art.Cod_barras = txtCod_Barras.Text;
                art.Cod_asociado = txtCod_Asociado.Text;
                art.Cod_interno = txtCod_Interno.Text;
                art.Descripcion = txtArticulo.Text;
                art.Descripcion_corta = txt_DescripCorta.Text;

                art.Precio_compra = decimal.Parse(txtPrecio.Text);
                art.Utilidad = decimal.Parse(cmbUtilidad.Text);
                art.Iva = 16;

                art.Cantidad_um = string.IsNullOrWhiteSpace(txtCantidad.Text) ? 0 : decimal.Parse(txtCantidad.Text);
                art.Puntos = string.IsNullOrWhiteSpace(txtPuntos.Text) ? 0 : int.Parse(txtPuntos.Text);
                art.Stock = string.IsNullOrWhiteSpace(txtStock.Text) ? 0 : int.Parse(txtStock.Text);
                art.Stock_min = string.IsNullOrWhiteSpace(txtStockMin.Text) ? 0 : int.Parse(txtStockMin.Text);

                art.Id_proveedor = (int)cmbProveedor.SelectedValue;
                art.Id_clasificacion = (int)cmbCategoria.SelectedValue;

                art.Articulo_disponible = rbDisponible.Checked;
                art.Visible = rbVisible.Checked;
                art.Kit = rbKitAfirmativo.Checked;

                if (rbKitAfirmativo.Checked)
                {
                    art.Kit_fecha_inicio = dateTimePicker1.Value;
                    art.Kit_fecha_final = dateTimePicker2.Value;
                }


                if (wsArt.Guardar(art))
                {
                    MessageBox.Show("Artículo guardado");
                    LimpiarFormulario();
                    ActualizarGrid();

                }
                else
                {
                    MessageBox.Show("El servicio no pudo guardar el artículo.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: Verifique que los campos numéricos (precio, stock, cantidad, etc.) estén bien escritos.");
            }
        }
   
        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCod_Barras.Text)) return;

            var art = wsArt.BuscarPorCodigo(txtCod_Barras.Text);
            if (art != null)
            {

                listView1.Items.Clear();
                listView1.Items.Add("resultados " + art.Descripcion + " | Stock actual: " + art.Stock);
            }
            else
            {
                MessageBox.Show("No se encontro el artículo");
            }
        }

        private void lblPrecio_Venta_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtPrecio.Text) || string.IsNullOrEmpty(cmbUtilidad.Text)) return;

                decimal compra = decimal.Parse(txtPrecio.Text);
                decimal utilidad = decimal.Parse(cmbUtilidad.Text);
                decimal iva = 16;

                decimal resultado = (compra + (compra * (utilidad / 100))) * (1 + (iva / 100));

                lblPrecio_Venta.Text = resultado.ToString("C2");
            }
            catch
            {

            }
        }

        private void btnMayor_Click(object sender, EventArgs e)
        {
            try
            {
                var listaPrecio = wsArt.GetPorPrecio();

                listView1.Items.Clear();
                listView1.Items.Add("--- ORDENADOS POR MAYOR ---");

                if (listaPrecio == null || listaPrecio.Length == 0)
                {
                    listView1.Items.Add("No hay artículos registrados");
                    return;
                }

                foreach (var art in listaPrecio)
                {
                    listView1.Items.Add(art.Descripcion + " | Precio de Compra $" + art.Precio_compra);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar los precios.");
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string codigoSeleccionado = dataGridView1.Rows[e.RowIndex].Cells["Codigo"].Value.ToString();

                if (dataGridView1.Columns[e.ColumnIndex].Name == "ColumnaEditar")
                {
                    txtCod_Barras.Text = codigoSeleccionado;
                    btnBuscar_Click_1(null, null);
                }

                if (dataGridView1.Columns[e.ColumnIndex].Name == "ColumnaEliminar")
                {
                    bool seBorro = wsArt.Eliminar(codigoSeleccionado);

                        if (seBorro == true)
                        {
                            MessageBox.Show("Se borró");
                            LimpiarFormulario();
                            ActualizarGrid();
                        }
                        else
                        {
                            MessageBox.Show("No se puede borrar. El proveedor de este artículo está asociado");
                        }
                    
                }
            }
        }

        private void btnConsultar_Click_1(object sender, EventArgs e)
        {
            ActualizarGrid();
        }
    }
}
