using FormsArticulos.ServiceClasificacion;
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
    public partial class FrmCatalogos : Form
    {
        WebClasificacionSoapClient wsClas = new WebClasificacionSoapClient();
        int idSeleccionado = 0;
        public FrmCatalogos()
        {
            InitializeComponent();
            ConfigurarGrid();
            ConfigurarGridClasificacion();
        }


        private void ConfigurarGrid()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre_Categoria.Text))
            {
                MessageBox.Show("Por favor, ingrese un nombre para la categoría");
                return;
            }

            try
            {
                Clasificacion c = new Clasificacion();
                c.Id_clasificacion = idSeleccionado;
                c.Descripcion = txtNombre_Categoria.Text.Trim();

                if (wsClas.Guardar(c))
                {
                    MessageBox.Show("Categoría guardada correctamente");
                    CargarCategorias();
                }
                else
                {
                    MessageBox.Show("Hubo un error al guardar la categoría.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void btnMostrarDesc_Click(object sender, EventArgs e)
        {
            CargarCategorias();
        }

        private void CargarCategorias()
        {
            try
            {
                var lista = wsClas.GetClasificaciones();
                dataGridView1.DataSource = lista;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clasificaciones: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            
        }

        private void ConfigurarGridClasificacion()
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int idFila = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["Id_clasificacion"].Value);

                if (dataGridView1.Columns[e.ColumnIndex].Name == "ColumnaEditar")
                {
                    idSeleccionado = idFila;
                    txtNombre_Categoria.Text = dataGridView1.Rows[e.RowIndex].Cells["Descripcion"].Value?.ToString();
                    btnAgregar.Text = "Guardar Cambios";
                }

                if (dataGridView1.Columns[e.ColumnIndex].Name == "ColumnaEliminar")
                {
                    EjecutarEliminacion(idFila);
                }
            }
        }
        private void EjecutarEliminacion(int idParaBorrar)
        {
                bool borrado = wsClas.Eliminar(idParaBorrar);

                if (borrado)
                {
                    MessageBox.Show("Clasificación eliminada");

                    CargarCategorias();
                }
                else
                {

                    MessageBox.Show("no se puede eliminar esta clasificación porque ya está asignada a uno o más artículos en el inventario");
                }
            
        }
    }
}
