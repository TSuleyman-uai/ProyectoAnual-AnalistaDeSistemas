namespace UI_Winforms
{
    partial class frmMateriaPrimaIngresar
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
            this.cmbSubtipo = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnColorEliminar = new System.Windows.Forms.Button();
            this.listColores = new System.Windows.Forms.ListBox();
            this.lblCalidadDesc = new System.Windows.Forms.Label();
            this.txtCalidadDesc = new System.Windows.Forms.TextBox();
            this.cmbProveedor = new System.Windows.Forms.ComboBox();
            this.cmbUnidadMedida = new System.Windows.Forms.ComboBox();
            this.cmbCalidad = new System.Windows.Forms.ComboBox();
            this.cmbTipoMP = new System.Windows.Forms.ComboBox();
            this.txtExtra = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtStockRec = new System.Windows.Forms.TextBox();
            this.txtColor = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblMedidaVariable = new System.Windows.Forms.Label();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCantidadComprada = new System.Windows.Forms.TextBox();
            this.lblCantidadComprada = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblSucursal = new System.Windows.Forms.Label();
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.lblUnidadMedida = new System.Windows.Forms.Label();
            this.lblXMedida = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cmbSubtipo
            // 
            this.cmbSubtipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubtipo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSubtipo.FormattingEnabled = true;
            this.cmbSubtipo.Location = new System.Drawing.Point(54, 168);
            this.cmbSubtipo.Name = "cmbSubtipo";
            this.cmbSubtipo.Size = new System.Drawing.Size(185, 23);
            this.cmbSubtipo.TabIndex = 101;
            this.cmbSubtipo.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbSubtipoFormato);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(45, 268);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(205, 14);
            this.label2.TabIndex = 100;
            this.label2.Text = "Presiona ENTER para agregarlo a la lista.";
            // 
            // btnColorEliminar
            // 
            this.btnColorEliminar.BackColor = System.Drawing.Color.Bisque;
            this.btnColorEliminar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnColorEliminar.Location = new System.Drawing.Point(368, 263);
            this.btnColorEliminar.Name = "btnColorEliminar";
            this.btnColorEliminar.Size = new System.Drawing.Size(106, 30);
            this.btnColorEliminar.TabIndex = 98;
            this.btnColorEliminar.Text = "Eliminar color";
            this.btnColorEliminar.UseVisualStyleBackColor = false;
            this.btnColorEliminar.Click += new System.EventHandler(this.btnColorEliminar_Click);
            // 
            // listColores
            // 
            this.listColores.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listColores.FormattingEnabled = true;
            this.listColores.ItemHeight = 15;
            this.listColores.Location = new System.Drawing.Point(273, 214);
            this.listColores.Name = "listColores";
            this.listColores.Size = new System.Drawing.Size(89, 79);
            this.listColores.TabIndex = 97;
            // 
            // lblCalidadDesc
            // 
            this.lblCalidadDesc.AutoSize = true;
            this.lblCalidadDesc.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalidadDesc.Location = new System.Drawing.Point(290, 518);
            this.lblCalidadDesc.Name = "lblCalidadDesc";
            this.lblCalidadDesc.Size = new System.Drawing.Size(101, 20);
            this.lblCalidadDesc.TabIndex = 96;
            this.lblCalidadDesc.Text = "¿Qué ocurrió?";
            this.lblCalidadDesc.Visible = false;
            // 
            // txtCalidadDesc
            // 
            this.txtCalidadDesc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCalidadDesc.Location = new System.Drawing.Point(285, 539);
            this.txtCalidadDesc.Name = "txtCalidadDesc";
            this.txtCalidadDesc.Size = new System.Drawing.Size(232, 23);
            this.txtCalidadDesc.TabIndex = 95;
            this.txtCalidadDesc.Visible = false;
            // 
            // cmbProveedor
            // 
            this.cmbProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProveedor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbProveedor.FormattingEnabled = true;
            this.cmbProveedor.Location = new System.Drawing.Point(55, 345);
            this.cmbProveedor.Name = "cmbProveedor";
            this.cmbProveedor.Size = new System.Drawing.Size(185, 23);
            this.cmbProveedor.TabIndex = 93;
            this.cmbProveedor.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbProveedorFormato);
            this.cmbProveedor.MouseHover += new System.EventHandler(this.cmbProveedor_MouseHover);
            // 
            // cmbUnidadMedida
            // 
            this.cmbUnidadMedida.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnidadMedida.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbUnidadMedida.FormattingEnabled = true;
            this.cmbUnidadMedida.Location = new System.Drawing.Point(252, 412);
            this.cmbUnidadMedida.Name = "cmbUnidadMedida";
            this.cmbUnidadMedida.Size = new System.Drawing.Size(111, 23);
            this.cmbUnidadMedida.TabIndex = 92;
            this.cmbUnidadMedida.SelectedIndexChanged += new System.EventHandler(this.cmbUnidadMedida_SelectedIndexChanged);
            this.cmbUnidadMedida.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbUnidadMedida_Format);
            // 
            // cmbCalidad
            // 
            this.cmbCalidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCalidad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCalidad.FormattingEnabled = true;
            this.cmbCalidad.Location = new System.Drawing.Point(54, 539);
            this.cmbCalidad.Name = "cmbCalidad";
            this.cmbCalidad.Size = new System.Drawing.Size(185, 23);
            this.cmbCalidad.TabIndex = 91;
            this.cmbCalidad.SelectedIndexChanged += new System.EventHandler(this.cmbCalidad_SelectedIndexChanged);
            this.cmbCalidad.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbCalidad_Format);
            // 
            // cmbTipoMP
            // 
            this.cmbTipoMP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoMP.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTipoMP.FormattingEnabled = true;
            this.cmbTipoMP.Location = new System.Drawing.Point(54, 86);
            this.cmbTipoMP.Name = "cmbTipoMP";
            this.cmbTipoMP.Size = new System.Drawing.Size(185, 23);
            this.cmbTipoMP.TabIndex = 90;
            this.cmbTipoMP.SelectedIndexChanged += new System.EventHandler(this.cmbTipoMP_SelectedIndexChanged);
            this.cmbTipoMP.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbTipoFormato);
            // 
            // txtExtra
            // 
            this.txtExtra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExtra.Location = new System.Drawing.Point(54, 757);
            this.txtExtra.Multiline = true;
            this.txtExtra.Name = "txtExtra";
            this.txtExtra.Size = new System.Drawing.Size(260, 70);
            this.txtExtra.TabIndex = 89;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(181, 674);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 18);
            this.label4.TabIndex = 88;
            // 
            // txtStockRec
            // 
            this.txtStockRec.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStockRec.Location = new System.Drawing.Point(54, 686);
            this.txtStockRec.Name = "txtStockRec";
            this.txtStockRec.Size = new System.Drawing.Size(185, 23);
            this.txtStockRec.TabIndex = 87;
            // 
            // txtColor
            // 
            this.txtColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColor.Location = new System.Drawing.Point(54, 242);
            this.txtColor.Name = "txtColor";
            this.txtColor.Size = new System.Drawing.Size(185, 23);
            this.txtColor.TabIndex = 86;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(52, 733);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(187, 20);
            this.label5.TabIndex = 85;
            this.label5.Text = "¿Alguna descripción extra?";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(51, 665);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(145, 20);
            this.label6.TabIndex = 84;
            this.label6.Text = "Stock recomendado:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(52, 324);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(224, 20);
            this.label7.TabIndex = 83;
            this.label7.Text = "Proveedor al que le compramos:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(51, 518);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(63, 20);
            this.label9.TabIndex = 81;
            this.label9.Text = "Calidad:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(51, 221);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(48, 20);
            this.label10.TabIndex = 80;
            this.label10.Text = "Color:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(51, 147);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(64, 20);
            this.label11.TabIndex = 79;
            this.label11.Text = "Subtipo:";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipo.Location = new System.Drawing.Point(51, 65);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(42, 20);
            this.lblTipo.TabIndex = 78;
            this.lblTipo.Text = "Tipo:";
            // 
            // lblTitulo
            // 
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(550, 54);
            this.lblTitulo.TabIndex = 77;
            this.lblTitulo.Text = "Ingresar nueva materia prima";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMedidaVariable
            // 
            this.lblMedidaVariable.AutoSize = true;
            this.lblMedidaVariable.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedidaVariable.Location = new System.Drawing.Point(245, 689);
            this.lblMedidaVariable.Name = "lblMedidaVariable";
            this.lblMedidaVariable.Size = new System.Drawing.Size(33, 20);
            this.lblMedidaVariable.TabIndex = 102;
            this.lblMedidaVariable.Text = "aaa";
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.White;
            this.btnLimpiar.BackgroundImage = global::UI_Winforms.Properties.Resources.limpiar_fondo_bordo;
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.Location = new System.Drawing.Point(325, 857);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(105, 105);
            this.btnLimpiar.TabIndex = 99;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnIngresar
            // 
            this.btnIngresar.BackColor = System.Drawing.Color.YellowGreen;
            this.btnIngresar.BackgroundImage = global::UI_Winforms.Properties.Resources.tick_fondo_verde;
            this.btnIngresar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnIngresar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIngresar.Location = new System.Drawing.Point(108, 857);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(105, 105);
            this.btnIngresar.TabIndex = 94;
            this.btnIngresar.UseVisualStyleBackColor = false;
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(246, 415);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 18);
            this.label1.TabIndex = 106;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(182, 400);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 18);
            this.label3.TabIndex = 105;
            // 
            // txtCantidadComprada
            // 
            this.txtCantidadComprada.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCantidadComprada.Location = new System.Drawing.Point(55, 412);
            this.txtCantidadComprada.Name = "txtCantidadComprada";
            this.txtCantidadComprada.Size = new System.Drawing.Size(185, 23);
            this.txtCantidadComprada.TabIndex = 104;
            // 
            // lblCantidadComprada
            // 
            this.lblCantidadComprada.AutoSize = true;
            this.lblCantidadComprada.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidadComprada.Location = new System.Drawing.Point(52, 391);
            this.lblCantidadComprada.Name = "lblCantidadComprada";
            this.lblCantidadComprada.Size = new System.Drawing.Size(144, 20);
            this.lblCantidadComprada.TabIndex = 103;
            this.lblCantidadComprada.Text = "¿Cuánto se compró?";
            // 
            // txtPrecio
            // 
            this.txtPrecio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrecio.Location = new System.Drawing.Point(55, 475);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(185, 23);
            this.txtPrecio.TabIndex = 108;
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecio.Location = new System.Drawing.Point(52, 454);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(108, 20);
            this.lblPrecio.TabIndex = 107;
            this.lblPrecio.Text = "¿A qué precio?";
            // 
            // lblSucursal
            // 
            this.lblSucursal.AutoSize = true;
            this.lblSucursal.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSucursal.Location = new System.Drawing.Point(51, 596);
            this.lblSucursal.Name = "lblSucursal";
            this.lblSucursal.Size = new System.Drawing.Size(192, 20);
            this.lblSucursal.TabIndex = 109;
            this.lblSucursal.Text = "¿Dónde se guardó el stock?";
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSucursal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(54, 617);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(185, 23);
            this.cmbSucursal.TabIndex = 110;
            this.cmbSucursal.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbSucursal_Format);
            this.cmbSucursal.MouseHover += new System.EventHandler(this.cmbSucursal_MouseHover);
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.YellowGreen;
            this.btnActualizar.BackgroundImage = global::UI_Winforms.Properties.Resources.tick_fondo_verde;
            this.btnActualizar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnActualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.Location = new System.Drawing.Point(108, 857);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(105, 105);
            this.btnActualizar.TabIndex = 111;
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Visible = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // lblUnidadMedida
            // 
            this.lblUnidadMedida.AutoSize = true;
            this.lblUnidadMedida.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnidadMedida.Location = new System.Drawing.Point(249, 391);
            this.lblUnidadMedida.Name = "lblUnidadMedida";
            this.lblUnidadMedida.Size = new System.Drawing.Size(60, 20);
            this.lblUnidadMedida.TabIndex = 112;
            this.lblUnidadMedida.Text = "Unidad:";
            // 
            // lblXMedida
            // 
            this.lblXMedida.AutoSize = true;
            this.lblXMedida.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblXMedida.Location = new System.Drawing.Point(245, 476);
            this.lblXMedida.Name = "lblXMedida";
            this.lblXMedida.Size = new System.Drawing.Size(33, 20);
            this.lblXMedida.TabIndex = 113;
            this.lblXMedida.Text = "aaa";
            // 
            // frmMateriaPrimaIngresar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 975);
            this.Controls.Add(this.lblXMedida);
            this.Controls.Add(this.lblUnidadMedida);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.cmbSucursal);
            this.Controls.Add(this.lblSucursal);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.lblPrecio);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtCantidadComprada);
            this.Controls.Add(this.lblCantidadComprada);
            this.Controls.Add(this.lblMedidaVariable);
            this.Controls.Add(this.cmbSubtipo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnColorEliminar);
            this.Controls.Add(this.listColores);
            this.Controls.Add(this.lblCalidadDesc);
            this.Controls.Add(this.txtCalidadDesc);
            this.Controls.Add(this.btnIngresar);
            this.Controls.Add(this.cmbProveedor);
            this.Controls.Add(this.cmbUnidadMedida);
            this.Controls.Add(this.cmbCalidad);
            this.Controls.Add(this.cmbTipoMP);
            this.Controls.Add(this.txtExtra);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtStockRec);
            this.Controls.Add(this.txtColor);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.lblTipo);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMateriaPrimaIngresar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ingreso de nueva materia prima";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMateriaPrimaIngresar_FormClosing);
            this.Load += new System.EventHandler(this.frmMateriaPrimaIngresar_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbSubtipo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnColorEliminar;
        private System.Windows.Forms.ListBox listColores;
        private System.Windows.Forms.Label lblCalidadDesc;
        private System.Windows.Forms.TextBox txtCalidadDesc;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.ComboBox cmbProveedor;
        private System.Windows.Forms.ComboBox cmbUnidadMedida;
        private System.Windows.Forms.ComboBox cmbCalidad;
        private System.Windows.Forms.ComboBox cmbTipoMP;
        private System.Windows.Forms.TextBox txtExtra;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtStockRec;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblMedidaVariable;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCantidadComprada;
        private System.Windows.Forms.Label lblCantidadComprada;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblSucursal;
        private System.Windows.Forms.ComboBox cmbSucursal;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Label lblUnidadMedida;
        private System.Windows.Forms.Label lblXMedida;
    }
}