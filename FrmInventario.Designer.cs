namespace FormsArticulos
{
    partial class FrmInventario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelInfo = new System.Windows.Forms.Panel();
            this.cmbIva = new System.Windows.Forms.ComboBox();
            this.txtCod_Interno = new System.Windows.Forms.TextBox();
            this.lblCod_Interno = new System.Windows.Forms.Label();
            this.txtPuntos = new System.Windows.Forms.TextBox();
            this.lblPuntos = new System.Windows.Forms.Label();
            this.txtCod_Asociado = new System.Windows.Forms.TextBox();
            this.lblCod_Asociado = new System.Windows.Forms.Label();
            this.lblPrecio_Venta = new System.Windows.Forms.Label();
            this.lblPresVenta = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.gp_es_kit = new System.Windows.Forms.GroupBox();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.lbl_Fecha_Final = new System.Windows.Forms.Label();
            this.lblFecha_In = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.rbNoKit = new System.Windows.Forms.RadioButton();
            this.rbKitAfirmativo = new System.Windows.Forms.RadioButton();
            this.lblKit = new System.Windows.Forms.Label();
            this.gpArtic_Disponible = new System.Windows.Forms.GroupBox();
            this.rbOculto = new System.Windows.Forms.RadioButton();
            this.rbVisible = new System.Windows.Forms.RadioButton();
            this.lblVisibilidad = new System.Windows.Forms.Label();
            this.gp_articulo_disponible = new System.Windows.Forms.GroupBox();
            this.rbNo_Disponible = new System.Windows.Forms.RadioButton();
            this.rbDisponible = new System.Windows.Forms.RadioButton();
            this.lblDisponibilidad = new System.Windows.Forms.Label();
            this.lblIva = new System.Windows.Forms.Label();
            this.cmbProveedor = new System.Windows.Forms.ComboBox();
            this.lblProveedor = new System.Windows.Forms.Label();
            this.txtStockMin = new System.Windows.Forms.TextBox();
            this.lblStockMin = new System.Windows.Forms.Label();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.lblStockMax = new System.Windows.Forms.Label();
            this.lblUtilidad = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.lblPrecioCompra = new System.Windows.Forms.Label();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.txt_DescripCorta = new System.Windows.Forms.TextBox();
            this.lblDescripcion_Corta = new System.Windows.Forms.Label();
            this.txtArticulo = new System.Windows.Forms.TextBox();
            this.lblDescripcion_Articulo = new System.Windows.Forms.Label();
            this.txtCod_Barras = new System.Windows.Forms.TextBox();
            this.lblCod_Barras = new System.Windows.Forms.Label();
            this.lblInventario = new System.Windows.Forms.Label();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.panelData = new System.Windows.Forms.Panel();
            this.listView1 = new System.Windows.Forms.ListView();
            this.panelBotonesData = new System.Windows.Forms.Panel();
            this.btnStockMin = new System.Windows.Forms.Button();
            this.btnMayor = new System.Windows.Forms.Button();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cmbUtilidad = new System.Windows.Forms.ComboBox();
            this.panelInfo.SuspendLayout();
            this.gp_es_kit.SuspendLayout();
            this.gpArtic_Disponible.SuspendLayout();
            this.gp_articulo_disponible.SuspendLayout();
            this.panelBotones.SuspendLayout();
            this.panelData.SuspendLayout();
            this.panelBotonesData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelInfo
            // 
            this.panelInfo.BackColor = System.Drawing.Color.LightCyan;
            this.panelInfo.Controls.Add(this.cmbUtilidad);
            this.panelInfo.Controls.Add(this.cmbIva);
            this.panelInfo.Controls.Add(this.txtCod_Interno);
            this.panelInfo.Controls.Add(this.lblCod_Interno);
            this.panelInfo.Controls.Add(this.txtPuntos);
            this.panelInfo.Controls.Add(this.lblPuntos);
            this.panelInfo.Controls.Add(this.txtCod_Asociado);
            this.panelInfo.Controls.Add(this.lblCod_Asociado);
            this.panelInfo.Controls.Add(this.lblPrecio_Venta);
            this.panelInfo.Controls.Add(this.lblPresVenta);
            this.panelInfo.Controls.Add(this.cmbCategoria);
            this.panelInfo.Controls.Add(this.lblCategoria);
            this.panelInfo.Controls.Add(this.gp_es_kit);
            this.panelInfo.Controls.Add(this.gpArtic_Disponible);
            this.panelInfo.Controls.Add(this.gp_articulo_disponible);
            this.panelInfo.Controls.Add(this.lblIva);
            this.panelInfo.Controls.Add(this.cmbProveedor);
            this.panelInfo.Controls.Add(this.lblProveedor);
            this.panelInfo.Controls.Add(this.txtStockMin);
            this.panelInfo.Controls.Add(this.lblStockMin);
            this.panelInfo.Controls.Add(this.txtStock);
            this.panelInfo.Controls.Add(this.lblStockMax);
            this.panelInfo.Controls.Add(this.lblUtilidad);
            this.panelInfo.Controls.Add(this.txtPrecio);
            this.panelInfo.Controls.Add(this.lblPrecioCompra);
            this.panelInfo.Controls.Add(this.txtCantidad);
            this.panelInfo.Controls.Add(this.lblCantidad);
            this.panelInfo.Controls.Add(this.txt_DescripCorta);
            this.panelInfo.Controls.Add(this.lblDescripcion_Corta);
            this.panelInfo.Controls.Add(this.txtArticulo);
            this.panelInfo.Controls.Add(this.lblDescripcion_Articulo);
            this.panelInfo.Controls.Add(this.txtCod_Barras);
            this.panelInfo.Controls.Add(this.lblCod_Barras);
            this.panelInfo.Font = new System.Drawing.Font("Cascadia Code SemiLight", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelInfo.ForeColor = System.Drawing.Color.SaddleBrown;
            this.panelInfo.Location = new System.Drawing.Point(40, 45);
            this.panelInfo.Margin = new System.Windows.Forms.Padding(3, 7, 3, 7);
            this.panelInfo.Name = "panelInfo";
            this.panelInfo.Size = new System.Drawing.Size(644, 768);
            this.panelInfo.TabIndex = 0;
            this.panelInfo.Paint += new System.Windows.Forms.PaintEventHandler(this.panelInfo_Paint);
            // 
            // cmbIva
            // 
            this.cmbIva.FormattingEnabled = true;
            this.cmbIva.Location = new System.Drawing.Point(287, 462);
            this.cmbIva.Name = "cmbIva";
            this.cmbIva.Size = new System.Drawing.Size(121, 28);
            this.cmbIva.TabIndex = 35;
            // 
            // txtCod_Interno
            // 
            this.txtCod_Interno.BackColor = System.Drawing.Color.Snow;
            this.txtCod_Interno.ForeColor = System.Drawing.Color.Brown;
            this.txtCod_Interno.Location = new System.Drawing.Point(287, 109);
            this.txtCod_Interno.Name = "txtCod_Interno";
            this.txtCod_Interno.Size = new System.Drawing.Size(192, 25);
            this.txtCod_Interno.TabIndex = 34;
            // 
            // lblCod_Interno
            // 
            this.lblCod_Interno.AutoSize = true;
            this.lblCod_Interno.Font = new System.Drawing.Font("Cascadia Code SemiLight", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCod_Interno.ForeColor = System.Drawing.Color.Brown;
            this.lblCod_Interno.Location = new System.Drawing.Point(20, 109);
            this.lblCod_Interno.Name = "lblCod_Interno";
            this.lblCod_Interno.Size = new System.Drawing.Size(249, 20);
            this.lblCod_Interno.TabIndex = 33;
            this.lblCod_Interno.Text = "Codigo de Barras Interno";
            // 
            // txtPuntos
            // 
            this.txtPuntos.Location = new System.Drawing.Point(439, 462);
            this.txtPuntos.Name = "txtPuntos";
            this.txtPuntos.Size = new System.Drawing.Size(125, 25);
            this.txtPuntos.TabIndex = 32;
            // 
            // lblPuntos
            // 
            this.lblPuntos.AutoSize = true;
            this.lblPuntos.Location = new System.Drawing.Point(435, 435);
            this.lblPuntos.Name = "lblPuntos";
            this.lblPuntos.Size = new System.Drawing.Size(169, 20);
            this.lblPuntos.TabIndex = 31;
            this.lblPuntos.Text = "Puntos Generados";
            // 
            // txtCod_Asociado
            // 
            this.txtCod_Asociado.BackColor = System.Drawing.Color.Snow;
            this.txtCod_Asociado.ForeColor = System.Drawing.Color.Brown;
            this.txtCod_Asociado.Location = new System.Drawing.Point(287, 67);
            this.txtCod_Asociado.Name = "txtCod_Asociado";
            this.txtCod_Asociado.Size = new System.Drawing.Size(192, 25);
            this.txtCod_Asociado.TabIndex = 30;
            // 
            // lblCod_Asociado
            // 
            this.lblCod_Asociado.AutoSize = true;
            this.lblCod_Asociado.Font = new System.Drawing.Font("Cascadia Code SemiLight", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCod_Asociado.ForeColor = System.Drawing.Color.Brown;
            this.lblCod_Asociado.Location = new System.Drawing.Point(20, 67);
            this.lblCod_Asociado.Name = "lblCod_Asociado";
            this.lblCod_Asociado.Size = new System.Drawing.Size(259, 20);
            this.lblCod_Asociado.TabIndex = 29;
            this.lblCod_Asociado.Text = "Codigo de Barras Asociado";
            // 
            // lblPrecio_Venta
            // 
            this.lblPrecio_Venta.AutoSize = true;
            this.lblPrecio_Venta.Location = new System.Drawing.Point(494, 296);
            this.lblPrecio_Venta.Name = "lblPrecio_Venta";
            this.lblPrecio_Venta.Size = new System.Drawing.Size(69, 20);
            this.lblPrecio_Venta.TabIndex = 28;
            this.lblPrecio_Venta.Text = "label1";
            this.lblPrecio_Venta.Click += new System.EventHandler(this.lblPrecio_Venta_Click);
            // 
            // lblPresVenta
            // 
            this.lblPresVenta.AutoSize = true;
            this.lblPresVenta.Location = new System.Drawing.Point(472, 273);
            this.lblPresVenta.Name = "lblPresVenta";
            this.lblPresVenta.Size = new System.Drawing.Size(149, 20);
            this.lblPresVenta.TabIndex = 27;
            this.lblPresVenta.Text = "Precio Venta: ";
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Location = new System.Drawing.Point(200, 388);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(232, 28);
            this.cmbCategoria.TabIndex = 26;
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(35, 388);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(99, 20);
            this.lblCategoria.TabIndex = 25;
            this.lblCategoria.Text = "Categoria";
            // 
            // gp_es_kit
            // 
            this.gp_es_kit.Controls.Add(this.dateTimePicker2);
            this.gp_es_kit.Controls.Add(this.lbl_Fecha_Final);
            this.gp_es_kit.Controls.Add(this.lblFecha_In);
            this.gp_es_kit.Controls.Add(this.dateTimePicker1);
            this.gp_es_kit.Controls.Add(this.rbNoKit);
            this.gp_es_kit.Controls.Add(this.rbKitAfirmativo);
            this.gp_es_kit.Controls.Add(this.lblKit);
            this.gp_es_kit.Location = new System.Drawing.Point(246, 547);
            this.gp_es_kit.Name = "gp_es_kit";
            this.gp_es_kit.Size = new System.Drawing.Size(358, 186);
            this.gp_es_kit.TabIndex = 24;
            this.gp_es_kit.TabStop = false;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(152, 150);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(200, 25);
            this.dateTimePicker2.TabIndex = 6;
            // 
            // lbl_Fecha_Final
            // 
            this.lbl_Fecha_Final.AutoSize = true;
            this.lbl_Fecha_Final.Location = new System.Drawing.Point(6, 154);
            this.lbl_Fecha_Final.Name = "lbl_Fecha_Final";
            this.lbl_Fecha_Final.Size = new System.Drawing.Size(119, 20);
            this.lbl_Fecha_Final.TabIndex = 5;
            this.lbl_Fecha_Final.Text = "Fecha Final";
            // 
            // lblFecha_In
            // 
            this.lblFecha_In.AutoSize = true;
            this.lblFecha_In.Location = new System.Drawing.Point(6, 113);
            this.lblFecha_In.Name = "lblFecha_In";
            this.lblFecha_In.Size = new System.Drawing.Size(129, 20);
            this.lblFecha_In.TabIndex = 4;
            this.lblFecha_In.Text = "Fecha Inicio";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(152, 113);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 25);
            this.dateTimePicker1.TabIndex = 3;
            // 
            // rbNoKit
            // 
            this.rbNoKit.AutoSize = true;
            this.rbNoKit.Location = new System.Drawing.Point(33, 72);
            this.rbNoKit.Name = "rbNoKit";
            this.rbNoKit.Size = new System.Drawing.Size(260, 24);
            this.rbNoKit.TabIndex = 2;
            this.rbNoKit.TabStop = true;
            this.rbNoKit.Text = "No cuenta con Promocion";
            this.rbNoKit.UseVisualStyleBackColor = true;
            // 
            // rbKitAfirmativo
            // 
            this.rbKitAfirmativo.AutoSize = true;
            this.rbKitAfirmativo.Location = new System.Drawing.Point(33, 41);
            this.rbKitAfirmativo.Name = "rbKitAfirmativo";
            this.rbKitAfirmativo.Size = new System.Drawing.Size(230, 24);
            this.rbKitAfirmativo.TabIndex = 1;
            this.rbKitAfirmativo.TabStop = true;
            this.rbKitAfirmativo.Text = "Promocion Disponible";
            this.rbKitAfirmativo.UseVisualStyleBackColor = true;
            // 
            // lblKit
            // 
            this.lblKit.AutoSize = true;
            this.lblKit.Location = new System.Drawing.Point(29, 11);
            this.lblKit.Name = "lblKit";
            this.lblKit.Size = new System.Drawing.Size(229, 20);
            this.lblKit.TabIndex = 0;
            this.lblKit.Text = "Promocion del Articulo";
            // 
            // gpArtic_Disponible
            // 
            this.gpArtic_Disponible.Controls.Add(this.rbOculto);
            this.gpArtic_Disponible.Controls.Add(this.rbVisible);
            this.gpArtic_Disponible.Controls.Add(this.lblVisibilidad);
            this.gpArtic_Disponible.Location = new System.Drawing.Point(24, 619);
            this.gpArtic_Disponible.Name = "gpArtic_Disponible";
            this.gpArtic_Disponible.Size = new System.Drawing.Size(216, 113);
            this.gpArtic_Disponible.TabIndex = 23;
            this.gpArtic_Disponible.TabStop = false;
            // 
            // rbOculto
            // 
            this.rbOculto.AutoSize = true;
            this.rbOculto.Location = new System.Drawing.Point(15, 83);
            this.rbOculto.Name = "rbOculto";
            this.rbOculto.Size = new System.Drawing.Size(90, 24);
            this.rbOculto.TabIndex = 2;
            this.rbOculto.TabStop = true;
            this.rbOculto.Text = "Oculto";
            this.rbOculto.UseVisualStyleBackColor = true;
            // 
            // rbVisible
            // 
            this.rbVisible.AutoSize = true;
            this.rbVisible.Location = new System.Drawing.Point(17, 41);
            this.rbVisible.Name = "rbVisible";
            this.rbVisible.Size = new System.Drawing.Size(100, 24);
            this.rbVisible.TabIndex = 1;
            this.rbVisible.TabStop = true;
            this.rbVisible.Text = "Visible";
            this.rbVisible.UseVisualStyleBackColor = true;
            // 
            // lblVisibilidad
            // 
            this.lblVisibilidad.AutoSize = true;
            this.lblVisibilidad.Location = new System.Drawing.Point(3, 11);
            this.lblVisibilidad.Name = "lblVisibilidad";
            this.lblVisibilidad.Size = new System.Drawing.Size(169, 20);
            this.lblVisibilidad.TabIndex = 0;
            this.lblVisibilidad.Text = "Articulo Visible";
            // 
            // gp_articulo_disponible
            // 
            this.gp_articulo_disponible.Controls.Add(this.rbNo_Disponible);
            this.gp_articulo_disponible.Controls.Add(this.rbDisponible);
            this.gp_articulo_disponible.Controls.Add(this.lblDisponibilidad);
            this.gp_articulo_disponible.Location = new System.Drawing.Point(24, 493);
            this.gp_articulo_disponible.Name = "gp_articulo_disponible";
            this.gp_articulo_disponible.Size = new System.Drawing.Size(216, 120);
            this.gp_articulo_disponible.TabIndex = 22;
            this.gp_articulo_disponible.TabStop = false;
            // 
            // rbNo_Disponible
            // 
            this.rbNo_Disponible.AutoSize = true;
            this.rbNo_Disponible.Location = new System.Drawing.Point(11, 89);
            this.rbNo_Disponible.Name = "rbNo_Disponible";
            this.rbNo_Disponible.Size = new System.Drawing.Size(160, 24);
            this.rbNo_Disponible.TabIndex = 2;
            this.rbNo_Disponible.TabStop = true;
            this.rbNo_Disponible.Text = "No Disponible";
            this.rbNo_Disponible.UseVisualStyleBackColor = true;
            // 
            // rbDisponible
            // 
            this.rbDisponible.AutoSize = true;
            this.rbDisponible.Location = new System.Drawing.Point(11, 43);
            this.rbDisponible.Name = "rbDisponible";
            this.rbDisponible.Size = new System.Drawing.Size(130, 24);
            this.rbDisponible.TabIndex = 1;
            this.rbDisponible.TabStop = true;
            this.rbDisponible.Text = "Disponible";
            this.rbDisponible.UseVisualStyleBackColor = true;
            // 
            // lblDisponibilidad
            // 
            this.lblDisponibilidad.AutoSize = true;
            this.lblDisponibilidad.Location = new System.Drawing.Point(7, 9);
            this.lblDisponibilidad.Name = "lblDisponibilidad";
            this.lblDisponibilidad.Size = new System.Drawing.Size(149, 20);
            this.lblDisponibilidad.TabIndex = 0;
            this.lblDisponibilidad.Text = "Disponibilidad";
            // 
            // lblIva
            // 
            this.lblIva.AutoSize = true;
            this.lblIva.Location = new System.Drawing.Point(332, 435);
            this.lblIva.Name = "lblIva";
            this.lblIva.Size = new System.Drawing.Size(39, 20);
            this.lblIva.TabIndex = 20;
            this.lblIva.Text = "IVA";
            // 
            // cmbProveedor
            // 
            this.cmbProveedor.FormattingEnabled = true;
            this.cmbProveedor.Location = new System.Drawing.Point(210, 337);
            this.cmbProveedor.Name = "cmbProveedor";
            this.cmbProveedor.Size = new System.Drawing.Size(232, 28);
            this.cmbProveedor.TabIndex = 19;
            // 
            // lblProveedor
            // 
            this.lblProveedor.AutoSize = true;
            this.lblProveedor.Location = new System.Drawing.Point(37, 340);
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.Size = new System.Drawing.Size(109, 20);
            this.lblProveedor.TabIndex = 18;
            this.lblProveedor.Text = "Proveedor:";
            // 
            // txtStockMin
            // 
            this.txtStockMin.Location = new System.Drawing.Point(437, 513);
            this.txtStockMin.Name = "txtStockMin";
            this.txtStockMin.Size = new System.Drawing.Size(125, 25);
            this.txtStockMin.TabIndex = 17;
            // 
            // lblStockMin
            // 
            this.lblStockMin.AutoSize = true;
            this.lblStockMin.Location = new System.Drawing.Point(433, 490);
            this.lblStockMin.Name = "lblStockMin";
            this.lblStockMin.Size = new System.Drawing.Size(129, 20);
            this.lblStockMin.TabIndex = 16;
            this.lblStockMin.Text = "Stock Minimo";
            // 
            // txtStock
            // 
            this.txtStock.Location = new System.Drawing.Point(287, 513);
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(115, 25);
            this.txtStock.TabIndex = 15;
            // 
            // lblStockMax
            // 
            this.lblStockMax.AutoSize = true;
            this.lblStockMax.Location = new System.Drawing.Point(283, 490);
            this.lblStockMax.Name = "lblStockMax";
            this.lblStockMax.Size = new System.Drawing.Size(129, 20);
            this.lblStockMax.TabIndex = 14;
            this.lblStockMax.Text = "Stock Maximo";
            // 
            // lblUtilidad
            // 
            this.lblUtilidad.AutoSize = true;
            this.lblUtilidad.Location = new System.Drawing.Point(334, 273);
            this.lblUtilidad.Name = "lblUtilidad";
            this.lblUtilidad.Size = new System.Drawing.Size(89, 20);
            this.lblUtilidad.TabIndex = 10;
            this.lblUtilidad.Text = "Utilidad";
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(152, 296);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(135, 25);
            this.txtPrecio.TabIndex = 9;
            // 
            // lblPrecioCompra
            // 
            this.lblPrecioCompra.AutoSize = true;
            this.lblPrecioCompra.Location = new System.Drawing.Point(148, 273);
            this.lblPrecioCompra.Name = "lblPrecioCompra";
            this.lblPrecioCompra.Size = new System.Drawing.Size(139, 20);
            this.lblPrecioCompra.TabIndex = 8;
            this.lblPrecioCompra.Text = "Precio Compra";
            // 
            // txtCantidad
            // 
            this.txtCantidad.Location = new System.Drawing.Point(24, 296);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(85, 25);
            this.txtCantidad.TabIndex = 7;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(20, 273);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(89, 20);
            this.lblCantidad.TabIndex = 6;
            this.lblCantidad.Text = "Cantidad";
            // 
            // txt_DescripCorta
            // 
            this.txt_DescripCorta.Location = new System.Drawing.Point(210, 226);
            this.txt_DescripCorta.Name = "txt_DescripCorta";
            this.txt_DescripCorta.Size = new System.Drawing.Size(202, 25);
            this.txt_DescripCorta.TabIndex = 5;
            // 
            // lblDescripcion_Corta
            // 
            this.lblDescripcion_Corta.AutoSize = true;
            this.lblDescripcion_Corta.Location = new System.Drawing.Point(20, 231);
            this.lblDescripcion_Corta.Name = "lblDescripcion_Corta";
            this.lblDescripcion_Corta.Size = new System.Drawing.Size(179, 20);
            this.lblDescripcion_Corta.TabIndex = 4;
            this.lblDescripcion_Corta.Text = "Descripcion Corta";
            // 
            // txtArticulo
            // 
            this.txtArticulo.Location = new System.Drawing.Point(152, 158);
            this.txtArticulo.Multiline = true;
            this.txtArticulo.Name = "txtArticulo";
            this.txtArticulo.Size = new System.Drawing.Size(357, 53);
            this.txtArticulo.TabIndex = 3;
            // 
            // lblDescripcion_Articulo
            // 
            this.lblDescripcion_Articulo.AutoSize = true;
            this.lblDescripcion_Articulo.Location = new System.Drawing.Point(27, 167);
            this.lblDescripcion_Articulo.Name = "lblDescripcion_Articulo";
            this.lblDescripcion_Articulo.Size = new System.Drawing.Size(119, 20);
            this.lblDescripcion_Articulo.TabIndex = 2;
            this.lblDescripcion_Articulo.Text = "Descripcion";
            // 
            // txtCod_Barras
            // 
            this.txtCod_Barras.BackColor = System.Drawing.Color.Snow;
            this.txtCod_Barras.ForeColor = System.Drawing.Color.Brown;
            this.txtCod_Barras.Location = new System.Drawing.Point(210, 23);
            this.txtCod_Barras.Name = "txtCod_Barras";
            this.txtCod_Barras.Size = new System.Drawing.Size(192, 25);
            this.txtCod_Barras.TabIndex = 1;
            this.txtCod_Barras.TextChanged += new System.EventHandler(this.txtCod_Barras_TextChanged);
            // 
            // lblCod_Barras
            // 
            this.lblCod_Barras.AutoSize = true;
            this.lblCod_Barras.Font = new System.Drawing.Font("Cascadia Code SemiLight", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCod_Barras.ForeColor = System.Drawing.Color.Brown;
            this.lblCod_Barras.Location = new System.Drawing.Point(20, 23);
            this.lblCod_Barras.Name = "lblCod_Barras";
            this.lblCod_Barras.Size = new System.Drawing.Size(169, 20);
            this.lblCod_Barras.TabIndex = 0;
            this.lblCod_Barras.Text = "Codigo de Barras";
            // 
            // lblInventario
            // 
            this.lblInventario.AutoSize = true;
            this.lblInventario.BackColor = System.Drawing.Color.Ivory;
            this.lblInventario.Font = new System.Drawing.Font("Gabriola", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Millimeter, ((byte)(0)));
            this.lblInventario.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblInventario.Location = new System.Drawing.Point(462, -23);
            this.lblInventario.Name = "lblInventario";
            this.lblInventario.Size = new System.Drawing.Size(373, 88);
            this.lblInventario.TabIndex = 1;
            this.lblInventario.Text = "Inventario de Articulos";
            // 
            // panelBotones
            // 
            this.panelBotones.BackColor = System.Drawing.Color.PaleTurquoise;
            this.panelBotones.Controls.Add(this.btnBuscar);
            this.panelBotones.Controls.Add(this.btnGuardar);
            this.panelBotones.ForeColor = System.Drawing.Color.SaddleBrown;
            this.panelBotones.Location = new System.Drawing.Point(700, 68);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.Size = new System.Drawing.Size(503, 81);
            this.panelBotones.TabIndex = 2;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.Beige;
            this.btnBuscar.Font = new System.Drawing.Font("Gabriola", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.Location = new System.Drawing.Point(357, 22);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(108, 35);
            this.btnBuscar.TabIndex = 1;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click_1);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.Beige;
            this.btnGuardar.Font = new System.Drawing.Font("Gabriola", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Location = new System.Drawing.Point(206, 22);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(108, 35);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click_1);
            // 
            // panelData
            // 
            this.panelData.BackColor = System.Drawing.Color.SaddleBrown;
            this.panelData.Controls.Add(this.listView1);
            this.panelData.Controls.Add(this.panelBotonesData);
            this.panelData.Controls.Add(this.dataGridView1);
            this.panelData.ForeColor = System.Drawing.Color.Brown;
            this.panelData.Location = new System.Drawing.Point(700, 167);
            this.panelData.Name = "panelData";
            this.panelData.Size = new System.Drawing.Size(503, 544);
            this.panelData.TabIndex = 3;
            // 
            // listView1
            // 
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(13, 250);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(477, 150);
            this.listView1.TabIndex = 2;
            this.listView1.UseCompatibleStateImageBehavior = false;
            // 
            // panelBotonesData
            // 
            this.panelBotonesData.BackColor = System.Drawing.Color.Ivory;
            this.panelBotonesData.Controls.Add(this.btnStockMin);
            this.panelBotonesData.Controls.Add(this.btnMayor);
            this.panelBotonesData.Controls.Add(this.btnConsultar);
            this.panelBotonesData.ForeColor = System.Drawing.Color.SaddleBrown;
            this.panelBotonesData.Location = new System.Drawing.Point(13, 421);
            this.panelBotonesData.Name = "panelBotonesData";
            this.panelBotonesData.Size = new System.Drawing.Size(477, 104);
            this.panelBotonesData.TabIndex = 1;
            // 
            // btnStockMin
            // 
            this.btnStockMin.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnStockMin.Font = new System.Drawing.Font("Gabriola", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStockMin.Location = new System.Drawing.Point(320, 26);
            this.btnStockMin.Name = "btnStockMin";
            this.btnStockMin.Size = new System.Drawing.Size(141, 44);
            this.btnStockMin.TabIndex = 3;
            this.btnStockMin.Text = "Stock Minimo";
            this.btnStockMin.UseVisualStyleBackColor = false;
            this.btnStockMin.Click += new System.EventHandler(this.btnStockMin_Click_1);
            // 
            // btnMayor
            // 
            this.btnMayor.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnMayor.Font = new System.Drawing.Font("Gabriola", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMayor.Location = new System.Drawing.Point(160, 26);
            this.btnMayor.Name = "btnMayor";
            this.btnMayor.Size = new System.Drawing.Size(141, 44);
            this.btnMayor.TabIndex = 2;
            this.btnMayor.Text = "Precio Maximo";
            this.btnMayor.UseVisualStyleBackColor = false;
            this.btnMayor.Click += new System.EventHandler(this.btnMayor_Click);
            // 
            // btnConsultar
            // 
            this.btnConsultar.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnConsultar.Font = new System.Drawing.Font("Gabriola", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsultar.Location = new System.Drawing.Point(13, 26);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(141, 44);
            this.btnConsultar.TabIndex = 1;
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.UseVisualStyleBackColor = false;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click_1);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.Azure;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(13, 36);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(477, 191);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // cmbUtilidad
            // 
            this.cmbUtilidad.FormattingEnabled = true;
            this.cmbUtilidad.Location = new System.Drawing.Point(322, 296);
            this.cmbUtilidad.Name = "cmbUtilidad";
            this.cmbUtilidad.Size = new System.Drawing.Size(121, 28);
            this.cmbUtilidad.TabIndex = 36;
            // 
            // FrmInventario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 37F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Ivory;
            this.ClientSize = new System.Drawing.Size(1215, 868);
            this.Controls.Add(this.panelInfo);
            this.Controls.Add(this.panelData);
            this.Controls.Add(this.panelBotones);
            this.Controls.Add(this.lblInventario);
            this.Font = new System.Drawing.Font("Gabriola", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 7, 3, 7);
            this.Name = "FrmInventario";
            this.Text = "FrmInventario";
            this.panelInfo.ResumeLayout(false);
            this.panelInfo.PerformLayout();
            this.gp_es_kit.ResumeLayout(false);
            this.gp_es_kit.PerformLayout();
            this.gpArtic_Disponible.ResumeLayout(false);
            this.gpArtic_Disponible.PerformLayout();
            this.gp_articulo_disponible.ResumeLayout(false);
            this.gp_articulo_disponible.PerformLayout();
            this.panelBotones.ResumeLayout(false);
            this.panelData.ResumeLayout(false);
            this.panelBotonesData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelInfo;
        private System.Windows.Forms.Label lblInventario;
        private System.Windows.Forms.Panel panelBotones;
        private System.Windows.Forms.Panel panelData;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panelBotonesData;
        private System.Windows.Forms.Label lblCod_Barras;
        private System.Windows.Forms.TextBox txtCod_Barras;
        private System.Windows.Forms.Label lblDescripcion_Articulo;
        private System.Windows.Forms.Label lblDescripcion_Corta;
        private System.Windows.Forms.TextBox txtArticulo;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.TextBox txt_DescripCorta;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label lblPrecioCompra;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.Label lblUtilidad;
        private System.Windows.Forms.TextBox txtStockMin;
        private System.Windows.Forms.Label lblStockMin;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label lblStockMax;
        private System.Windows.Forms.ComboBox cmbProveedor;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.Label lblIva;
        private System.Windows.Forms.GroupBox gpArtic_Disponible;
        private System.Windows.Forms.GroupBox gp_articulo_disponible;
        private System.Windows.Forms.GroupBox gp_es_kit;
        private System.Windows.Forms.Label lblDisponibilidad;
        private System.Windows.Forms.Label lblKit;
        private System.Windows.Forms.RadioButton rbOculto;
        private System.Windows.Forms.RadioButton rbVisible;
        private System.Windows.Forms.Label lblVisibilidad;
        private System.Windows.Forms.RadioButton rbNo_Disponible;
        private System.Windows.Forms.RadioButton rbDisponible;
        private System.Windows.Forms.RadioButton rbNoKit;
        private System.Windows.Forms.RadioButton rbKitAfirmativo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Button btnStockMin;
        private System.Windows.Forms.Button btnMayor;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label lbl_Fecha_Final;
        private System.Windows.Forms.Label lblFecha_In;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label lblPrecio_Venta;
        private System.Windows.Forms.Label lblPresVenta;
        private System.Windows.Forms.Label lblCod_Asociado;
        private System.Windows.Forms.TextBox txtCod_Interno;
        private System.Windows.Forms.Label lblCod_Interno;
        private System.Windows.Forms.TextBox txtPuntos;
        private System.Windows.Forms.Label lblPuntos;
        private System.Windows.Forms.TextBox txtCod_Asociado;
        private System.Windows.Forms.ComboBox cmbIva;
        private System.Windows.Forms.ComboBox cmbUtilidad;
    }
}