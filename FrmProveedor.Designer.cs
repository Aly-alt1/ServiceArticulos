namespace FormsArticulos
{
    partial class FrmProveedor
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ColumnaEditar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.ColumnaEliminar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtTel_Movil = new System.Windows.Forms.TextBox();
            this.lblMovil = new System.Windows.Forms.Label();
            this.gbEstado = new System.Windows.Forms.GroupBox();
            this.chbSuspendido = new System.Windows.Forms.CheckBox();
            this.chbActivo = new System.Windows.Forms.CheckBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtRazonSocial = new System.Windows.Forms.TextBox();
            this.lblRazonSocial = new System.Windows.Forms.Label();
            this.txtRFC = new System.Windows.Forms.TextBox();
            this.lblRFC = new System.Windows.Forms.Label();
            this.txtNombre_Prov = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblProveedor = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblCodPostal = new System.Windows.Forms.Label();
            this.txtCod_Postal = new System.Windows.Forms.TextBox();
            this.lblPais = new System.Windows.Forms.Label();
            this.txtPais = new System.Windows.Forms.TextBox();
            this.lblLocalidad = new System.Windows.Forms.Label();
            this.txtLocalidad = new System.Windows.Forms.TextBox();
            this.txtColonia = new System.Windows.Forms.TextBox();
            this.lblColonia = new System.Windows.Forms.Label();
            this.txtNum_Exter = new System.Windows.Forms.TextBox();
            this.lblNum_Exter = new System.Windows.Forms.Label();
            this.txtNum_Inter = new System.Windows.Forms.TextBox();
            this.lblNumInter = new System.Windows.Forms.Label();
            this.txtCalle = new System.Windows.Forms.TextBox();
            this.lblCalle = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.gbEstado.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.SaddleBrown;
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel2.Location = new System.Drawing.Point(673, 71);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(514, 288);
            this.panel2.TabIndex = 5;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnaEditar,
            this.ColumnaEliminar});
            this.dataGridView1.Location = new System.Drawing.Point(16, 13);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(480, 205);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // ColumnaEditar
            // 
            this.ColumnaEditar.HeaderText = "Editar";
            this.ColumnaEditar.MinimumWidth = 6;
            this.ColumnaEditar.Name = "ColumnaEditar";
            this.ColumnaEditar.Text = "Editar";
            this.ColumnaEditar.UseColumnTextForButtonValue = true;
            this.ColumnaEditar.Width = 125;
            // 
            // ColumnaEliminar
            // 
            this.ColumnaEliminar.HeaderText = "Eliminar";
            this.ColumnaEliminar.MinimumWidth = 6;
            this.ColumnaEliminar.Name = "ColumnaEliminar";
            this.ColumnaEliminar.Text = "Eliminar";
            this.ColumnaEliminar.UseColumnTextForButtonValue = true;
            this.ColumnaEliminar.Width = 125;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.LightYellow;
            this.btnGuardar.Font = new System.Drawing.Font("Cascadia Mono SemiBold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.ForeColor = System.Drawing.Color.SaddleBrown;
            this.btnGuardar.Location = new System.Drawing.Point(28, 21);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(222, 40);
            this.btnGuardar.TabIndex = 1;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightCyan;
            this.panel1.Controls.Add(this.txtTel_Movil);
            this.panel1.Controls.Add(this.lblMovil);
            this.panel1.Controls.Add(this.gbEstado);
            this.panel1.Controls.Add(this.lblEmail);
            this.panel1.Controls.Add(this.txtEmail);
            this.panel1.Controls.Add(this.txtTelefono);
            this.panel1.Controls.Add(this.lblTelefono);
            this.panel1.Controls.Add(this.txtRazonSocial);
            this.panel1.Controls.Add(this.lblRazonSocial);
            this.panel1.Controls.Add(this.txtRFC);
            this.panel1.Controls.Add(this.lblRFC);
            this.panel1.Controls.Add(this.txtNombre_Prov);
            this.panel1.Controls.Add(this.lblNombre);
            this.panel1.Font = new System.Drawing.Font("Cascadia Mono SemiLight", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(47, 71);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(605, 351);
            this.panel1.TabIndex = 4;
            // 
            // txtTel_Movil
            // 
            this.txtTel_Movil.Location = new System.Drawing.Point(270, 211);
            this.txtTel_Movil.Name = "txtTel_Movil";
            this.txtTel_Movil.Size = new System.Drawing.Size(271, 27);
            this.txtTel_Movil.TabIndex = 12;
            // 
            // lblMovil
            // 
            this.lblMovil.AutoSize = true;
            this.lblMovil.Font = new System.Drawing.Font("Cascadia Mono SemiLight", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMovil.Location = new System.Drawing.Point(84, 216);
            this.lblMovil.Name = "lblMovil";
            this.lblMovil.Size = new System.Drawing.Size(150, 22);
            this.lblMovil.TabIndex = 11;
            this.lblMovil.Text = "Telefono Movil";
            // 
            // gbEstado
            // 
            this.gbEstado.Controls.Add(this.chbSuspendido);
            this.gbEstado.Controls.Add(this.chbActivo);
            this.gbEstado.Controls.Add(this.lblEstado);
            this.gbEstado.Location = new System.Drawing.Point(108, 280);
            this.gbEstado.Name = "gbEstado";
            this.gbEstado.Size = new System.Drawing.Size(433, 64);
            this.gbEstado.TabIndex = 10;
            this.gbEstado.TabStop = false;
            // 
            // chbSuspendido
            // 
            this.chbSuspendido.AutoSize = true;
            this.chbSuspendido.Location = new System.Drawing.Point(277, 19);
            this.chbSuspendido.Name = "chbSuspendido";
            this.chbSuspendido.Size = new System.Drawing.Size(132, 26);
            this.chbSuspendido.TabIndex = 2;
            this.chbSuspendido.Text = "Suspendido";
            this.chbSuspendido.UseVisualStyleBackColor = true;
            // 
            // chbActivo
            // 
            this.chbActivo.AutoSize = true;
            this.chbActivo.Location = new System.Drawing.Point(145, 19);
            this.chbActivo.Name = "chbActivo";
            this.chbActivo.Size = new System.Drawing.Size(92, 26);
            this.chbActivo.TabIndex = 1;
            this.chbActivo.Text = "Activo";
            this.chbActivo.UseVisualStyleBackColor = true;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(56, 20);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(70, 22);
            this.lblEstado.TabIndex = 0;
            this.lblEstado.Text = "Estado";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(164, 255);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(60, 22);
            this.lblEmail.TabIndex = 9;
            this.lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(270, 255);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(271, 27);
            this.txtEmail.TabIndex = 8;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(270, 171);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(271, 27);
            this.txtTelefono.TabIndex = 7;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Font = new System.Drawing.Font("Cascadia Mono SemiLight", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelefono.Location = new System.Drawing.Point(144, 171);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(90, 22);
            this.lblTelefono.TabIndex = 6;
            this.lblTelefono.Text = "Telefono";
            // 
            // txtRazonSocial
            // 
            this.txtRazonSocial.Location = new System.Drawing.Point(270, 126);
            this.txtRazonSocial.Name = "txtRazonSocial";
            this.txtRazonSocial.Size = new System.Drawing.Size(271, 27);
            this.txtRazonSocial.TabIndex = 5;
            // 
            // lblRazonSocial
            // 
            this.lblRazonSocial.AutoSize = true;
            this.lblRazonSocial.Font = new System.Drawing.Font("Cascadia Mono SemiLight", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRazonSocial.Location = new System.Drawing.Point(104, 126);
            this.lblRazonSocial.Name = "lblRazonSocial";
            this.lblRazonSocial.Size = new System.Drawing.Size(130, 22);
            this.lblRazonSocial.TabIndex = 4;
            this.lblRazonSocial.Text = "Razon Social";
            // 
            // txtRFC
            // 
            this.txtRFC.Location = new System.Drawing.Point(270, 82);
            this.txtRFC.Name = "txtRFC";
            this.txtRFC.Size = new System.Drawing.Size(271, 27);
            this.txtRFC.TabIndex = 3;
            // 
            // lblRFC
            // 
            this.lblRFC.AutoSize = true;
            this.lblRFC.Font = new System.Drawing.Font("Cascadia Mono SemiLight", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRFC.Location = new System.Drawing.Point(194, 87);
            this.lblRFC.Name = "lblRFC";
            this.lblRFC.Size = new System.Drawing.Size(40, 22);
            this.lblRFC.TabIndex = 2;
            this.lblRFC.Text = "RFC";
            // 
            // txtNombre_Prov
            // 
            this.txtNombre_Prov.Location = new System.Drawing.Point(270, 37);
            this.txtNombre_Prov.Name = "txtNombre_Prov";
            this.txtNombre_Prov.Size = new System.Drawing.Size(271, 27);
            this.txtNombre_Prov.TabIndex = 1;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Cascadia Mono SemiLight", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(39, 37);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(210, 22);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre del Proveedor";
            // 
            // lblProveedor
            // 
            this.lblProveedor.AutoSize = true;
            this.lblProveedor.Font = new System.Drawing.Font("Gabriola", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Millimeter, ((byte)(0)));
            this.lblProveedor.Location = new System.Drawing.Point(497, -4);
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.Size = new System.Drawing.Size(214, 88);
            this.lblProveedor.TabIndex = 3;
            this.lblProveedor.Text = "Proveedores";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.PaleTurquoise;
            this.panel3.Controls.Add(this.lblCodPostal);
            this.panel3.Controls.Add(this.txtCod_Postal);
            this.panel3.Controls.Add(this.lblPais);
            this.panel3.Controls.Add(this.txtPais);
            this.panel3.Controls.Add(this.lblLocalidad);
            this.panel3.Controls.Add(this.txtLocalidad);
            this.panel3.Controls.Add(this.txtColonia);
            this.panel3.Controls.Add(this.lblColonia);
            this.panel3.Controls.Add(this.txtNum_Exter);
            this.panel3.Controls.Add(this.lblNum_Exter);
            this.panel3.Controls.Add(this.txtNum_Inter);
            this.panel3.Controls.Add(this.lblNumInter);
            this.panel3.Controls.Add(this.txtCalle);
            this.panel3.Controls.Add(this.lblCalle);
            this.panel3.Font = new System.Drawing.Font("Cascadia Mono SemiLight", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel3.Location = new System.Drawing.Point(47, 444);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(605, 351);
            this.panel3.TabIndex = 11;
            // 
            // lblCodPostal
            // 
            this.lblCodPostal.AutoSize = true;
            this.lblCodPostal.Location = new System.Drawing.Point(84, 291);
            this.lblCodPostal.Name = "lblCodPostal";
            this.lblCodPostal.Size = new System.Drawing.Size(140, 22);
            this.lblCodPostal.TabIndex = 13;
            this.lblCodPostal.Text = "Codigo Postal";
            // 
            // txtCod_Postal
            // 
            this.txtCod_Postal.Location = new System.Drawing.Point(270, 291);
            this.txtCod_Postal.Name = "txtCod_Postal";
            this.txtCod_Postal.Size = new System.Drawing.Size(271, 27);
            this.txtCod_Postal.TabIndex = 12;
            // 
            // lblPais
            // 
            this.lblPais.AutoSize = true;
            this.lblPais.Location = new System.Drawing.Point(174, 245);
            this.lblPais.Name = "lblPais";
            this.lblPais.Size = new System.Drawing.Size(50, 22);
            this.lblPais.TabIndex = 11;
            this.lblPais.Text = "Pais";
            // 
            // txtPais
            // 
            this.txtPais.Location = new System.Drawing.Point(270, 245);
            this.txtPais.Name = "txtPais";
            this.txtPais.Size = new System.Drawing.Size(271, 27);
            this.txtPais.TabIndex = 10;
            // 
            // lblLocalidad
            // 
            this.lblLocalidad.AutoSize = true;
            this.lblLocalidad.Location = new System.Drawing.Point(124, 202);
            this.lblLocalidad.Name = "lblLocalidad";
            this.lblLocalidad.Size = new System.Drawing.Size(100, 22);
            this.lblLocalidad.TabIndex = 9;
            this.lblLocalidad.Text = "Localidad";
            // 
            // txtLocalidad
            // 
            this.txtLocalidad.Location = new System.Drawing.Point(270, 202);
            this.txtLocalidad.Name = "txtLocalidad";
            this.txtLocalidad.Size = new System.Drawing.Size(271, 27);
            this.txtLocalidad.TabIndex = 8;
            // 
            // txtColonia
            // 
            this.txtColonia.Location = new System.Drawing.Point(270, 155);
            this.txtColonia.Name = "txtColonia";
            this.txtColonia.Size = new System.Drawing.Size(271, 27);
            this.txtColonia.TabIndex = 7;
            // 
            // lblColonia
            // 
            this.lblColonia.AutoSize = true;
            this.lblColonia.Font = new System.Drawing.Font("Cascadia Mono SemiLight", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblColonia.Location = new System.Drawing.Point(144, 155);
            this.lblColonia.Name = "lblColonia";
            this.lblColonia.Size = new System.Drawing.Size(80, 22);
            this.lblColonia.TabIndex = 6;
            this.lblColonia.Text = "Colonia";
            // 
            // txtNum_Exter
            // 
            this.txtNum_Exter.Location = new System.Drawing.Point(270, 110);
            this.txtNum_Exter.Name = "txtNum_Exter";
            this.txtNum_Exter.Size = new System.Drawing.Size(271, 27);
            this.txtNum_Exter.TabIndex = 5;
            // 
            // lblNum_Exter
            // 
            this.lblNum_Exter.AutoSize = true;
            this.lblNum_Exter.Font = new System.Drawing.Font("Cascadia Mono SemiLight", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNum_Exter.Location = new System.Drawing.Point(74, 110);
            this.lblNum_Exter.Name = "lblNum_Exter";
            this.lblNum_Exter.Size = new System.Drawing.Size(160, 22);
            this.lblNum_Exter.TabIndex = 4;
            this.lblNum_Exter.Text = "Numero Exterior";
            // 
            // txtNum_Inter
            // 
            this.txtNum_Inter.Location = new System.Drawing.Point(270, 66);
            this.txtNum_Inter.Name = "txtNum_Inter";
            this.txtNum_Inter.Size = new System.Drawing.Size(271, 27);
            this.txtNum_Inter.TabIndex = 3;
            // 
            // lblNumInter
            // 
            this.lblNumInter.AutoSize = true;
            this.lblNumInter.Font = new System.Drawing.Font("Cascadia Mono SemiLight", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumInter.Location = new System.Drawing.Point(74, 66);
            this.lblNumInter.Name = "lblNumInter";
            this.lblNumInter.Size = new System.Drawing.Size(160, 22);
            this.lblNumInter.TabIndex = 2;
            this.lblNumInter.Text = "Numero Interior";
            // 
            // txtCalle
            // 
            this.txtCalle.Location = new System.Drawing.Point(270, 21);
            this.txtCalle.Name = "txtCalle";
            this.txtCalle.Size = new System.Drawing.Size(271, 27);
            this.txtCalle.TabIndex = 1;
            // 
            // lblCalle
            // 
            this.lblCalle.AutoSize = true;
            this.lblCalle.Font = new System.Drawing.Font("Cascadia Mono SemiLight", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalle.Location = new System.Drawing.Point(74, 21);
            this.lblCalle.Name = "lblCalle";
            this.lblCalle.Size = new System.Drawing.Size(160, 22);
            this.lblCalle.TabIndex = 0;
            this.lblCalle.Text = "Nombre de Calle";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.SaddleBrown;
            this.panel4.Controls.Add(this.btnGuardar);
            this.panel4.Location = new System.Drawing.Point(689, 444);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(498, 100);
            this.panel4.TabIndex = 12;
            // 
            // FrmProveedor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Ivory;
            this.ClientSize = new System.Drawing.Size(1208, 822);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblProveedor);
            this.ForeColor = System.Drawing.Color.SaddleBrown;
            this.Name = "FrmProveedor";
            this.Text = "FrmProveedor";
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.gbEstado.ResumeLayout(false);
            this.gbEstado.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtNombre_Prov;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.Label lblRazonSocial;
        private System.Windows.Forms.TextBox txtRFC;
        private System.Windows.Forms.Label lblRFC;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtRazonSocial;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.GroupBox gbEstado;
        private System.Windows.Forms.CheckBox chbSuspendido;
        private System.Windows.Forms.CheckBox chbActivo;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblLocalidad;
        private System.Windows.Forms.TextBox txtLocalidad;
        private System.Windows.Forms.TextBox txtColonia;
        private System.Windows.Forms.Label lblColonia;
        private System.Windows.Forms.TextBox txtNum_Exter;
        private System.Windows.Forms.Label lblNum_Exter;
        private System.Windows.Forms.TextBox txtNum_Inter;
        private System.Windows.Forms.Label lblNumInter;
        private System.Windows.Forms.TextBox txtCalle;
        private System.Windows.Forms.Label lblCalle;
        private System.Windows.Forms.Label lblPais;
        private System.Windows.Forms.TextBox txtPais;
        private System.Windows.Forms.Label lblCodPostal;
        private System.Windows.Forms.TextBox txtCod_Postal;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.TextBox txtTel_Movil;
        private System.Windows.Forms.Label lblMovil;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnaEditar;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnaEliminar;
    }
}