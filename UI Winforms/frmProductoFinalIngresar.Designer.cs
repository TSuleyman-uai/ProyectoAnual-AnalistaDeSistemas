namespace UI_Winforms
{
    partial class frmProductoFinalIngresar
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
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.cmbMP = new System.Windows.Forms.ComboBox();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.txtColor = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblMPUtilizadas = new System.Windows.Forms.Label();
            this.lblColor = new System.Windows.Forms.Label();
            this.lblTipoProducto = new System.Windows.Forms.Label();
            this.lblExtra = new System.Windows.Forms.Label();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.cmbMedidas = new System.Windows.Forms.ComboBox();
            this.lblMedidas = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btnColorEliminar = new System.Windows.Forms.Button();
            this.listColores = new System.Windows.Forms.ListBox();
            this.txtExtra = new System.Windows.Forms.TextBox();
            this.btnCalcularPrecio = new System.Windows.Forms.Button();
            this.btnMedidaEliminar = new System.Windows.Forms.Button();
            this.listMedidas = new System.Windows.Forms.ListBox();
            this.btnMPEliminar = new System.Windows.Forms.Button();
            this.listMPUtilizadas = new System.Windows.Forms.ListBox();
            this.cmbSubtipo = new System.Windows.Forms.ComboBox();
            this.lblSubtipo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMPCantidad = new System.Windows.Forms.TextBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.txtCantidadStock = new System.Windows.Forms.TextBox();
            this.lblCantidadStock = new System.Windows.Forms.Label();
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.lblSucursal = new System.Windows.Forms.Label();
            this.lblUnidades = new System.Windows.Forms.Label();
            this.btnIngresarMedida = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnLimpiar.BackgroundImage = global::UI_Winforms.Properties.Resources.limpiar_fondo_bordo;
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.Location = new System.Drawing.Point(347, 946);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(105, 105);
            this.btnLimpiar.TabIndex = 47;
            this.btnLimpiar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnIngresar
            // 
            this.btnIngresar.BackColor = System.Drawing.Color.YellowGreen;
            this.btnIngresar.BackgroundImage = global::UI_Winforms.Properties.Resources.tick_fondo_verde;
            this.btnIngresar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnIngresar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIngresar.Location = new System.Drawing.Point(118, 946);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(105, 105);
            this.btnIngresar.TabIndex = 46;
            this.btnIngresar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnIngresar.UseVisualStyleBackColor = false;
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
            // 
            // cmbMP
            // 
            this.cmbMP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMP.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMP.FormattingEnabled = true;
            this.cmbMP.Location = new System.Drawing.Point(53, 418);
            this.cmbMP.Name = "cmbMP";
            this.cmbMP.Size = new System.Drawing.Size(187, 23);
            this.cmbMP.TabIndex = 45;
            this.cmbMP.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbMateriaPrimaFormato);
            this.cmbMP.MouseHover += new System.EventHandler(this.cmbMP_MouseHover);
            // 
            // cmbTipo
            // 
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(54, 138);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(186, 23);
            this.cmbTipo.TabIndex = 44;
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipoProducto_SelectedIndexChanged);
            this.cmbTipo.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbTipoFormato);
            // 
            // txtPrecio
            // 
            this.txtPrecio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrecio.Location = new System.Drawing.Point(53, 653);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(187, 23);
            this.txtPrecio.TabIndex = 42;
            // 
            // txtColor
            // 
            this.txtColor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColor.Location = new System.Drawing.Point(53, 319);
            this.txtColor.Name = "txtColor";
            this.txtColor.Size = new System.Drawing.Size(187, 23);
            this.txtColor.TabIndex = 41;
            this.txtColor.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtColor_KeyDown);
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(54, 255);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(186, 23);
            this.txtNombre.TabIndex = 38;
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecio.Location = new System.Drawing.Point(51, 630);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(53, 20);
            this.lblPrecio.TabIndex = 36;
            this.lblPrecio.Text = "PrecioUnitario:";
            // 
            // lblMPUtilizadas
            // 
            this.lblMPUtilizadas.AutoSize = true;
            this.lblMPUtilizadas.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMPUtilizadas.Location = new System.Drawing.Point(51, 395);
            this.lblMPUtilizadas.Name = "lblMPUtilizadas";
            this.lblMPUtilizadas.Size = new System.Drawing.Size(185, 20);
            this.lblMPUtilizadas.TabIndex = 35;
            this.lblMPUtilizadas.Text = "Materias primas utilizadas:";
            // 
            // lblColor
            // 
            this.lblColor.AutoSize = true;
            this.lblColor.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblColor.Location = new System.Drawing.Point(51, 296);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(48, 20);
            this.lblColor.TabIndex = 34;
            this.lblColor.Text = "Color:";
            // 
            // lblTipoProducto
            // 
            this.lblTipoProducto.AutoSize = true;
            this.lblTipoProducto.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoProducto.Location = new System.Drawing.Point(51, 115);
            this.lblTipoProducto.Name = "lblTipoProducto";
            this.lblTipoProducto.Size = new System.Drawing.Size(42, 20);
            this.lblTipoProducto.TabIndex = 33;
            this.lblTipoProducto.Text = "Tipo:";
            // 
            // lblExtra
            // 
            this.lblExtra.AutoSize = true;
            this.lblExtra.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExtra.Location = new System.Drawing.Point(50, 820);
            this.lblExtra.Name = "lblExtra";
            this.lblExtra.Size = new System.Drawing.Size(127, 20);
            this.lblExtra.TabIndex = 32;
            this.lblExtra.Text = "Descripción extra:";
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodigo.Location = new System.Drawing.Point(54, 62);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(61, 20);
            this.lblCodigo.TabIndex = 30;
            this.lblCodigo.Text = "Código:";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(51, 232);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(67, 20);
            this.lblNombre.TabIndex = 29;
            this.lblNombre.Text = "Nombre:";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(54, 85);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(186, 20);
            this.txtCodigo.TabIndex = 28;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(603, 51);
            this.lblTitulo.TabIndex = 27;
            this.lblTitulo.Text = "Ingresar nuevo producto final";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmbMedidas
            // 
            this.cmbMedidas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMedidas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMedidas.FormattingEnabled = true;
            this.cmbMedidas.Location = new System.Drawing.Point(54, 555);
            this.cmbMedidas.Name = "cmbMedidas";
            this.cmbMedidas.Size = new System.Drawing.Size(186, 23);
            this.cmbMedidas.TabIndex = 49;
            this.cmbMedidas.SelectedIndexChanged += new System.EventHandler(this.cmbMedidas_SelectedIndexChanged);
            this.cmbMedidas.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbMedidasFormato);
            this.cmbMedidas.MouseHover += new System.EventHandler(this.cmbMedidas_MouseHover);
            // 
            // lblMedidas
            // 
            this.lblMedidas.AutoSize = true;
            this.lblMedidas.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedidas.Location = new System.Drawing.Point(51, 532);
            this.lblMedidas.Name = "lblMedidas";
            this.lblMedidas.Size = new System.Drawing.Size(136, 20);
            this.lblMedidas.TabIndex = 48;
            this.lblMedidas.Text = "Medidas utilizadas:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(44, 342);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(205, 14);
            this.label10.TabIndex = 52;
            this.label10.Text = "Presiona ENTER para agregarlo a la lista.";
            // 
            // btnColorEliminar
            // 
            this.btnColorEliminar.BackColor = System.Drawing.Color.Bisque;
            this.btnColorEliminar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnColorEliminar.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnColorEliminar.Location = new System.Drawing.Point(458, 354);
            this.btnColorEliminar.Name = "btnColorEliminar";
            this.btnColorEliminar.Size = new System.Drawing.Size(106, 30);
            this.btnColorEliminar.TabIndex = 51;
            this.btnColorEliminar.Text = "Eliminar color";
            this.btnColorEliminar.UseVisualStyleBackColor = false;
            this.btnColorEliminar.Click += new System.EventHandler(this.btnColorEliminar_Click);
            // 
            // listColores
            // 
            this.listColores.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listColores.FormattingEnabled = true;
            this.listColores.ItemHeight = 15;
            this.listColores.Location = new System.Drawing.Point(296, 305);
            this.listColores.Name = "listColores";
            this.listColores.Size = new System.Drawing.Size(156, 79);
            this.listColores.TabIndex = 50;
            // 
            // txtExtra
            // 
            this.txtExtra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExtra.Location = new System.Drawing.Point(53, 843);
            this.txtExtra.Multiline = true;
            this.txtExtra.Name = "txtExtra";
            this.txtExtra.Size = new System.Drawing.Size(260, 70);
            this.txtExtra.TabIndex = 53;
            // 
            // btnCalcularPrecio
            // 
            this.btnCalcularPrecio.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnCalcularPrecio.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcularPrecio.Location = new System.Drawing.Point(296, 649);
            this.btnCalcularPrecio.Name = "btnCalcularPrecio";
            this.btnCalcularPrecio.Size = new System.Drawing.Size(110, 32);
            this.btnCalcularPrecio.TabIndex = 54;
            this.btnCalcularPrecio.Text = "Calcular precio";
            this.btnCalcularPrecio.UseVisualStyleBackColor = false;
            // 
            // btnMedidaEliminar
            // 
            this.btnMedidaEliminar.BackColor = System.Drawing.Color.Bisque;
            this.btnMedidaEliminar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMedidaEliminar.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnMedidaEliminar.Location = new System.Drawing.Point(458, 570);
            this.btnMedidaEliminar.Name = "btnMedidaEliminar";
            this.btnMedidaEliminar.Size = new System.Drawing.Size(129, 30);
            this.btnMedidaEliminar.TabIndex = 56;
            this.btnMedidaEliminar.Text = "Eliminar medida";
            this.btnMedidaEliminar.UseVisualStyleBackColor = false;
            this.btnMedidaEliminar.Click += new System.EventHandler(this.btnMedidaEliminar_Click);
            // 
            // listMedidas
            // 
            this.listMedidas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listMedidas.FormattingEnabled = true;
            this.listMedidas.ItemHeight = 15;
            this.listMedidas.Location = new System.Drawing.Point(296, 521);
            this.listMedidas.Name = "listMedidas";
            this.listMedidas.Size = new System.Drawing.Size(156, 79);
            this.listMedidas.TabIndex = 55;
            this.listMedidas.MouseHover += new System.EventHandler(this.listMedidas_MouseHover);
            // 
            // btnMPEliminar
            // 
            this.btnMPEliminar.BackColor = System.Drawing.Color.Bisque;
            this.btnMPEliminar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMPEliminar.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnMPEliminar.Location = new System.Drawing.Point(458, 445);
            this.btnMPEliminar.Name = "btnMPEliminar";
            this.btnMPEliminar.Size = new System.Drawing.Size(106, 42);
            this.btnMPEliminar.TabIndex = 58;
            this.btnMPEliminar.Text = "Eliminar materia prima";
            this.btnMPEliminar.UseVisualStyleBackColor = false;
            this.btnMPEliminar.Click += new System.EventHandler(this.btnMPEliminar_Click);
            // 
            // listMPUtilizadas
            // 
            this.listMPUtilizadas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listMPUtilizadas.FormattingEnabled = true;
            this.listMPUtilizadas.ItemHeight = 15;
            this.listMPUtilizadas.Location = new System.Drawing.Point(296, 405);
            this.listMPUtilizadas.Name = "listMPUtilizadas";
            this.listMPUtilizadas.Size = new System.Drawing.Size(156, 79);
            this.listMPUtilizadas.TabIndex = 57;
            this.listMPUtilizadas.SelectedIndexChanged += new System.EventHandler(this.listMPUtilizadas_SelectedIndexChanged);
            this.listMPUtilizadas.MouseHover += new System.EventHandler(this.listMPUtilizadas_MouseHover);
            // 
            // cmbSubtipo
            // 
            this.cmbSubtipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubtipo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSubtipo.FormattingEnabled = true;
            this.cmbSubtipo.Location = new System.Drawing.Point(54, 196);
            this.cmbSubtipo.Name = "cmbSubtipo";
            this.cmbSubtipo.Size = new System.Drawing.Size(186, 23);
            this.cmbSubtipo.TabIndex = 60;
            this.cmbSubtipo.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbSubtipoFormato);
            // 
            // lblSubtipo
            // 
            this.lblSubtipo.AutoSize = true;
            this.lblSubtipo.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtipo.Location = new System.Drawing.Point(54, 173);
            this.lblSubtipo.Name = "lblSubtipo";
            this.lblSubtipo.Size = new System.Drawing.Size(64, 20);
            this.lblSubtipo.TabIndex = 59;
            this.lblSubtipo.Text = "Subtipo:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(46, 498);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(205, 14);
            this.label1.TabIndex = 63;
            this.label1.Text = "Presiona ENTER para agregarlo a la lista.";
            // 
            // txtMPCantidad
            // 
            this.txtMPCantidad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMPCantidad.Location = new System.Drawing.Point(53, 475);
            this.txtMPCantidad.Name = "txtMPCantidad";
            this.txtMPCantidad.Size = new System.Drawing.Size(187, 23);
            this.txtMPCantidad.TabIndex = 62;
            this.txtMPCantidad.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMPCantidad_KeyDown);
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad.Location = new System.Drawing.Point(51, 452);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(133, 20);
            this.lblCantidad.TabIndex = 61;
            this.lblCantidad.Text = "Cantidad utilizada:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(243, 478);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(21, 13);
            this.label2.TabIndex = 64;
            this.label2.Text = "grs";
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.YellowGreen;
            this.btnActualizar.BackgroundImage = global::UI_Winforms.Properties.Resources.tick_fondo_verde;
            this.btnActualizar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnActualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.Location = new System.Drawing.Point(118, 946);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(105, 105);
            this.btnActualizar.TabIndex = 65;
            this.btnActualizar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Visible = false;
            // 
            // txtCantidadStock
            // 
            this.txtCantidadStock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCantidadStock.Location = new System.Drawing.Point(53, 775);
            this.txtCantidadStock.Name = "txtCantidadStock";
            this.txtCantidadStock.Size = new System.Drawing.Size(187, 23);
            this.txtCantidadStock.TabIndex = 67;
            // 
            // lblCantidadStock
            // 
            this.lblCantidadStock.AutoSize = true;
            this.lblCantidadStock.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidadStock.Location = new System.Drawing.Point(51, 752);
            this.lblCantidadStock.Name = "lblCantidadStock";
            this.lblCantidadStock.Size = new System.Drawing.Size(140, 20);
            this.lblCantidadStock.TabIndex = 66;
            this.lblCantidadStock.Text = "¿Cuánto se guardó?";
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSucursal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(54, 715);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(186, 23);
            this.cmbSucursal.TabIndex = 69;
            this.cmbSucursal.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbSucursal_Format);
            // 
            // lblSucursal
            // 
            this.lblSucursal.AutoSize = true;
            this.lblSucursal.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSucursal.Location = new System.Drawing.Point(50, 692);
            this.lblSucursal.Name = "lblSucursal";
            this.lblSucursal.Size = new System.Drawing.Size(192, 20);
            this.lblSucursal.TabIndex = 68;
            this.lblSucursal.Text = "¿Dónde se guardó el stock?";
            // 
            // lblUnidades
            // 
            this.lblUnidades.AutoSize = true;
            this.lblUnidades.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnidades.Location = new System.Drawing.Point(243, 778);
            this.lblUnidades.Name = "lblUnidades";
            this.lblUnidades.Size = new System.Drawing.Size(55, 15);
            this.lblUnidades.TabIndex = 70;
            this.lblUnidades.Text = "unidades";
            // 
            // btnIngresarMedida
            // 
            this.btnIngresarMedida.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnIngresarMedida.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIngresarMedida.Location = new System.Drawing.Point(82, 584);
            this.btnIngresarMedida.Name = "btnIngresarMedida";
            this.btnIngresarMedida.Size = new System.Drawing.Size(119, 29);
            this.btnIngresarMedida.TabIndex = 71;
            this.btnIngresarMedida.Text = "Ingresar medida";
            this.btnIngresarMedida.UseVisualStyleBackColor = false;
            this.btnIngresarMedida.Click += new System.EventHandler(this.btnIngresarMedida_Click);
            // 
            // frmProductoFinalIngresar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(603, 1061);
            this.Controls.Add(this.btnIngresarMedida);
            this.Controls.Add(this.lblUnidades);
            this.Controls.Add(this.cmbSucursal);
            this.Controls.Add(this.lblSucursal);
            this.Controls.Add(this.txtCantidadStock);
            this.Controls.Add(this.lblCantidadStock);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtMPCantidad);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.cmbSubtipo);
            this.Controls.Add(this.lblSubtipo);
            this.Controls.Add(this.btnMPEliminar);
            this.Controls.Add(this.listMPUtilizadas);
            this.Controls.Add(this.btnMedidaEliminar);
            this.Controls.Add(this.listMedidas);
            this.Controls.Add(this.btnCalcularPrecio);
            this.Controls.Add(this.txtExtra);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.btnColorEliminar);
            this.Controls.Add(this.listColores);
            this.Controls.Add(this.cmbMedidas);
            this.Controls.Add(this.lblMedidas);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnIngresar);
            this.Controls.Add(this.cmbMP);
            this.Controls.Add(this.cmbTipo);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.txtColor);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblPrecio);
            this.Controls.Add(this.lblMPUtilizadas);
            this.Controls.Add(this.lblColor);
            this.Controls.Add(this.lblTipoProducto);
            this.Controls.Add(this.lblExtra);
            this.Controls.Add(this.lblCodigo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.lblTitulo);
            this.Name = "frmProductoFinalIngresar";
            this.Text = "frmProductoFinalIngresar";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmProductoFinalIngresar_FormClosing);
            this.Load += new System.EventHandler(this.frmProductoFinalIngresar_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.ComboBox cmbMP;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblMPUtilizadas;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.Label lblTipoProducto;
        private System.Windows.Forms.Label lblExtra;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.ComboBox cmbMedidas;
        private System.Windows.Forms.Label lblMedidas;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnColorEliminar;
        private System.Windows.Forms.ListBox listColores;
        private System.Windows.Forms.TextBox txtExtra;
        private System.Windows.Forms.Button btnCalcularPrecio;
        private System.Windows.Forms.Button btnMedidaEliminar;
        private System.Windows.Forms.ListBox listMedidas;
        private System.Windows.Forms.Button btnMPEliminar;
        private System.Windows.Forms.ListBox listMPUtilizadas;
        private System.Windows.Forms.ComboBox cmbSubtipo;
        private System.Windows.Forms.Label lblSubtipo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMPCantidad;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.TextBox txtCantidadStock;
        private System.Windows.Forms.Label lblCantidadStock;
        private System.Windows.Forms.ComboBox cmbSucursal;
        private System.Windows.Forms.Label lblSucursal;
        private System.Windows.Forms.Label lblUnidades;
        private System.Windows.Forms.Button btnIngresarMedida;
    }
}