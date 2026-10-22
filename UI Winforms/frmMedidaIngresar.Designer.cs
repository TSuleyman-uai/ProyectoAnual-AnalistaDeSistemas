namespace UI_Winforms
{
    partial class frmMedidaIngresar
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
            this.cmbSubtipoMedida = new System.Windows.Forms.ComboBox();
            this.cmbTipoMedida = new System.Windows.Forms.ComboBox();
            this.lblDescripcionMedida = new System.Windows.Forms.Label();
            this.lblSubtipoMedida = new System.Windows.Forms.Label();
            this.lblTipoMedida = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.txtDescripcionMedida = new System.Windows.Forms.TextBox();
            this.txtHombroAMuñeca = new System.Windows.Forms.TextBox();
            this.lblHombroAMuñeca = new System.Windows.Forms.Label();
            this.lblSubTitulo = new System.Windows.Forms.Label();
            this.txtHombroACodo = new System.Windows.Forms.TextBox();
            this.lblHombroACodo = new System.Windows.Forms.Label();
            this.txtCadera = new System.Windows.Forms.TextBox();
            this.lblCadera = new System.Windows.Forms.Label();
            this.txtCintura = new System.Windows.Forms.TextBox();
            this.lblCintura = new System.Windows.Forms.Label();
            this.txtHombros = new System.Windows.Forms.TextBox();
            this.lblHombros = new System.Windows.Forms.Label();
            this.txtHombroARodilla = new System.Windows.Forms.TextBox();
            this.lblHombroARodilla = new System.Windows.Forms.Label();
            this.txtBusto = new System.Windows.Forms.TextBox();
            this.lblBusto = new System.Windows.Forms.Label();
            this.txtHombroACadera = new System.Windows.Forms.TextBox();
            this.lblHombroACadera = new System.Windows.Forms.Label();
            this.txtHombroACintura = new System.Windows.Forms.TextBox();
            this.lblHombroACintura = new System.Windows.Forms.Label();
            this.txtCaderaAMuslo = new System.Windows.Forms.TextBox();
            this.lblCaderaAMuslo = new System.Windows.Forms.Label();
            this.txtCaderaARodilla = new System.Windows.Forms.TextBox();
            this.lblCaderaARodilla = new System.Windows.Forms.Label();
            this.txtCircunferenciaCabeza = new System.Windows.Forms.TextBox();
            this.lblCircunferenciaCabeza = new System.Windows.Forms.Label();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.pbImagen = new System.Windows.Forms.PictureBox();
            this.txtAlturaCabeza = new System.Windows.Forms.TextBox();
            this.lblAlturaCabeza = new System.Windows.Forms.Label();
            this.txtLargoPie = new System.Windows.Forms.TextBox();
            this.lblLargoPie = new System.Windows.Forms.Label();
            this.txtAlturaTalon = new System.Windows.Forms.TextBox();
            this.lblAlturaTalon = new System.Windows.Forms.Label();
            this.txtAnchuraPie = new System.Windows.Forms.TextBox();
            this.lblAnchuraPie = new System.Windows.Forms.Label();
            this.txtNumeroMedida = new System.Windows.Forms.TextBox();
            this.cmbUnidadMedida = new System.Windows.Forms.ComboBox();
            this.lblNumeroMedida = new System.Windows.Forms.Label();
            this.lblUnidadMedida = new System.Windows.Forms.Label();
            this.txtDescripcionProducto = new System.Windows.Forms.TextBox();
            this.cmbSubtipoProducto = new System.Windows.Forms.ComboBox();
            this.cmbTipoProducto = new System.Windows.Forms.ComboBox();
            this.lblDescripcionProducto = new System.Windows.Forms.Label();
            this.lblSubtipoProducto = new System.Windows.Forms.Label();
            this.lblTipoProducto = new System.Windows.Forms.Label();
            this.txtAlturaCabeza2 = new System.Windows.Forms.TextBox();
            this.lblAlturaCabeza2 = new System.Windows.Forms.Label();
            this.txtDedoAPalma = new System.Windows.Forms.TextBox();
            this.lblDedoAPalma = new System.Windows.Forms.Label();
            this.txtCircunferenciaNudillos = new System.Windows.Forms.TextBox();
            this.lblCircunferenciaNudillos = new System.Windows.Forms.Label();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.rbtnProducto = new System.Windows.Forms.RadioButton();
            this.rbtnMedida = new System.Windows.Forms.RadioButton();
            this.gpbOpcion = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbImagen)).BeginInit();
            this.gpbOpcion.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbSubtipoMedida
            // 
            this.cmbSubtipoMedida.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubtipoMedida.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSubtipoMedida.FormattingEnabled = true;
            this.cmbSubtipoMedida.Location = new System.Drawing.Point(263, 273);
            this.cmbSubtipoMedida.Name = "cmbSubtipoMedida";
            this.cmbSubtipoMedida.Size = new System.Drawing.Size(166, 23);
            this.cmbSubtipoMedida.TabIndex = 45;
            this.cmbSubtipoMedida.Visible = false;
            this.cmbSubtipoMedida.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbSubtipoMedidaFormato);
            // 
            // cmbTipoMedida
            // 
            this.cmbTipoMedida.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoMedida.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTipoMedida.FormattingEnabled = true;
            this.cmbTipoMedida.Location = new System.Drawing.Point(263, 203);
            this.cmbTipoMedida.Name = "cmbTipoMedida";
            this.cmbTipoMedida.Size = new System.Drawing.Size(166, 23);
            this.cmbTipoMedida.TabIndex = 44;
            this.cmbTipoMedida.Visible = false;
            this.cmbTipoMedida.SelectionChangeCommitted += new System.EventHandler(this.cmbTipoMedida_SelectionChangeCommitted);
            this.cmbTipoMedida.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbTipoMedidaFormato);
            // 
            // lblDescripcionMedida
            // 
            this.lblDescripcionMedida.AutoSize = true;
            this.lblDescripcionMedida.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcionMedida.Location = new System.Drawing.Point(259, 316);
            this.lblDescripcionMedida.Name = "lblDescripcionMedida";
            this.lblDescripcionMedida.Size = new System.Drawing.Size(151, 20);
            this.lblDescripcionMedida.TabIndex = 32;
            this.lblDescripcionMedida.Text = "Descripción/Nombre:";
            this.lblDescripcionMedida.Visible = false;
            // 
            // lblSubtipoMedida
            // 
            this.lblSubtipoMedida.AutoSize = true;
            this.lblSubtipoMedida.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtipoMedida.Location = new System.Drawing.Point(259, 250);
            this.lblSubtipoMedida.Name = "lblSubtipoMedida";
            this.lblSubtipoMedida.Size = new System.Drawing.Size(140, 20);
            this.lblSubtipoMedida.TabIndex = 30;
            this.lblSubtipoMedida.Text = "Subtipo de medida:";
            this.lblSubtipoMedida.Visible = false;
            // 
            // lblTipoMedida
            // 
            this.lblTipoMedida.AutoSize = true;
            this.lblTipoMedida.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoMedida.Location = new System.Drawing.Point(259, 180);
            this.lblTipoMedida.Name = "lblTipoMedida";
            this.lblTipoMedida.Size = new System.Drawing.Size(118, 20);
            this.lblTipoMedida.TabIndex = 29;
            this.lblTipoMedida.Text = "Tipo de medida:";
            this.lblTipoMedida.Visible = false;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(1076, 48);
            this.lblTitulo.TabIndex = 27;
            this.lblTitulo.Text = "Ingresar nueva medida";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtDescripcionMedida
            // 
            this.txtDescripcionMedida.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescripcionMedida.Location = new System.Drawing.Point(263, 339);
            this.txtDescripcionMedida.Name = "txtDescripcionMedida";
            this.txtDescripcionMedida.Size = new System.Drawing.Size(166, 23);
            this.txtDescripcionMedida.TabIndex = 48;
            this.txtDescripcionMedida.Visible = false;
            // 
            // txtHombroAMuñeca
            // 
            this.txtHombroAMuñeca.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHombroAMuñeca.Location = new System.Drawing.Point(558, 409);
            this.txtHombroAMuñeca.Name = "txtHombroAMuñeca";
            this.txtHombroAMuñeca.Size = new System.Drawing.Size(93, 23);
            this.txtHombroAMuñeca.TabIndex = 116;
            this.txtHombroAMuñeca.Visible = false;
            // 
            // lblHombroAMuñeca
            // 
            this.lblHombroAMuñeca.AutoSize = true;
            this.lblHombroAMuñeca.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHombroAMuñeca.Location = new System.Drawing.Point(478, 386);
            this.lblHombroAMuñeca.Name = "lblHombroAMuñeca";
            this.lblHombroAMuñeca.Size = new System.Drawing.Size(173, 20);
            this.lblHombroAMuñeca.TabIndex = 115;
            this.lblHombroAMuñeca.Text = "Del hombro a la muñeca";
            this.lblHombroAMuñeca.Visible = false;
            // 
            // lblSubTitulo
            // 
            this.lblSubTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubTitulo.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubTitulo.Location = new System.Drawing.Point(0, 48);
            this.lblSubTitulo.Name = "lblSubTitulo";
            this.lblSubTitulo.Size = new System.Drawing.Size(1076, 64);
            this.lblSubTitulo.TabIndex = 117;
            this.lblSubTitulo.Text = "Ingrese las medidas correspondientes en centímetros.";
            this.lblSubTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtHombroACodo
            // 
            this.txtHombroACodo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHombroACodo.Location = new System.Drawing.Point(584, 319);
            this.txtHombroACodo.Name = "txtHombroACodo";
            this.txtHombroACodo.Size = new System.Drawing.Size(93, 23);
            this.txtHombroACodo.TabIndex = 119;
            this.txtHombroACodo.Visible = false;
            // 
            // lblHombroACodo
            // 
            this.lblHombroACodo.AutoSize = true;
            this.lblHombroACodo.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHombroACodo.Location = new System.Drawing.Point(534, 296);
            this.lblHombroACodo.Name = "lblHombroACodo";
            this.lblHombroACodo.Size = new System.Drawing.Size(143, 20);
            this.lblHombroACodo.TabIndex = 118;
            this.lblHombroACodo.Text = "Del hombro al codo";
            this.lblHombroACodo.Visible = false;
            // 
            // txtCadera
            // 
            this.txtCadera.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCadera.Location = new System.Drawing.Point(734, 395);
            this.txtCadera.Name = "txtCadera";
            this.txtCadera.Size = new System.Drawing.Size(93, 23);
            this.txtCadera.TabIndex = 121;
            this.txtCadera.Visible = false;
            // 
            // lblCadera
            // 
            this.lblCadera.AutoSize = true;
            this.lblCadera.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCadera.Location = new System.Drawing.Point(751, 372);
            this.lblCadera.Name = "lblCadera";
            this.lblCadera.Size = new System.Drawing.Size(56, 20);
            this.lblCadera.TabIndex = 120;
            this.lblCadera.Text = "Cadera";
            this.lblCadera.Visible = false;
            // 
            // txtCintura
            // 
            this.txtCintura.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCintura.Location = new System.Drawing.Point(734, 328);
            this.txtCintura.Name = "txtCintura";
            this.txtCintura.Size = new System.Drawing.Size(93, 23);
            this.txtCintura.TabIndex = 123;
            this.txtCintura.Visible = false;
            // 
            // lblCintura
            // 
            this.lblCintura.AutoSize = true;
            this.lblCintura.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCintura.Location = new System.Drawing.Point(751, 305);
            this.lblCintura.Name = "lblCintura";
            this.lblCintura.Size = new System.Drawing.Size(56, 20);
            this.lblCintura.TabIndex = 122;
            this.lblCintura.Text = "Cintura";
            this.lblCintura.Visible = false;
            // 
            // txtHombros
            // 
            this.txtHombros.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHombros.Location = new System.Drawing.Point(587, 230);
            this.txtHombros.Name = "txtHombros";
            this.txtHombros.Size = new System.Drawing.Size(93, 23);
            this.txtHombros.TabIndex = 125;
            this.txtHombros.Visible = false;
            // 
            // lblHombros
            // 
            this.lblHombros.AutoSize = true;
            this.lblHombros.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHombros.Location = new System.Drawing.Point(526, 207);
            this.lblHombros.Name = "lblHombros";
            this.lblHombros.Size = new System.Drawing.Size(154, 20);
            this.lblHombros.TabIndex = 124;
            this.lblHombros.Text = "De hombro a hombro";
            this.lblHombros.Visible = false;
            // 
            // txtHombroARodilla
            // 
            this.txtHombroARodilla.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHombroARodilla.Location = new System.Drawing.Point(844, 533);
            this.txtHombroARodilla.Name = "txtHombroARodilla";
            this.txtHombroARodilla.Size = new System.Drawing.Size(93, 23);
            this.txtHombroARodilla.TabIndex = 127;
            this.txtHombroARodilla.Visible = false;
            // 
            // lblHombroARodilla
            // 
            this.lblHombroARodilla.AutoSize = true;
            this.lblHombroARodilla.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHombroARodilla.Location = new System.Drawing.Point(840, 510);
            this.lblHombroARodilla.Name = "lblHombroARodilla";
            this.lblHombroARodilla.Size = new System.Drawing.Size(164, 20);
            this.lblHombroARodilla.TabIndex = 126;
            this.lblHombroARodilla.Text = "Del hombro a la rodilla";
            this.lblHombroARodilla.Visible = false;
            // 
            // txtBusto
            // 
            this.txtBusto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBusto.Location = new System.Drawing.Point(740, 242);
            this.txtBusto.Name = "txtBusto";
            this.txtBusto.Size = new System.Drawing.Size(83, 23);
            this.txtBusto.TabIndex = 129;
            this.txtBusto.Visible = false;
            // 
            // lblBusto
            // 
            this.lblBusto.AutoSize = true;
            this.lblBusto.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBusto.Location = new System.Drawing.Point(755, 219);
            this.lblBusto.Name = "lblBusto";
            this.lblBusto.Size = new System.Drawing.Size(46, 20);
            this.lblBusto.TabIndex = 128;
            this.lblBusto.Text = "Busto";
            this.lblBusto.Visible = false;
            // 
            // txtHombroACadera
            // 
            this.txtHombroACadera.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHombroACadera.Location = new System.Drawing.Point(879, 405);
            this.txtHombroACadera.Name = "txtHombroACadera";
            this.txtHombroACadera.Size = new System.Drawing.Size(93, 23);
            this.txtHombroACadera.TabIndex = 131;
            this.txtHombroACadera.Visible = false;
            // 
            // lblHombroACadera
            // 
            this.lblHombroACadera.AutoSize = true;
            this.lblHombroACadera.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHombroACadera.Location = new System.Drawing.Point(875, 382);
            this.lblHombroACadera.Name = "lblHombroACadera";
            this.lblHombroACadera.Size = new System.Drawing.Size(166, 20);
            this.lblHombroACadera.TabIndex = 130;
            this.lblHombroACadera.Text = "Del hombro a la cadera";
            this.lblHombroACadera.Visible = false;
            // 
            // txtHombroACintura
            // 
            this.txtHombroACintura.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHombroACintura.Location = new System.Drawing.Point(853, 327);
            this.txtHombroACintura.Name = "txtHombroACintura";
            this.txtHombroACintura.Size = new System.Drawing.Size(93, 23);
            this.txtHombroACintura.TabIndex = 133;
            this.txtHombroACintura.Visible = false;
            // 
            // lblHombroACintura
            // 
            this.lblHombroACintura.AutoSize = true;
            this.lblHombroACintura.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHombroACintura.Location = new System.Drawing.Point(849, 304);
            this.lblHombroACintura.Name = "lblHombroACintura";
            this.lblHombroACintura.Size = new System.Drawing.Size(166, 20);
            this.lblHombroACintura.TabIndex = 132;
            this.lblHombroACintura.Text = "Del hombro a la cintura";
            this.lblHombroACintura.Visible = false;
            // 
            // txtCaderaAMuslo
            // 
            this.txtCaderaAMuslo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCaderaAMuslo.Location = new System.Drawing.Point(861, 484);
            this.txtCaderaAMuslo.Name = "txtCaderaAMuslo";
            this.txtCaderaAMuslo.Size = new System.Drawing.Size(93, 23);
            this.txtCaderaAMuslo.TabIndex = 135;
            this.txtCaderaAMuslo.Visible = false;
            // 
            // lblCaderaAMuslo
            // 
            this.lblCaderaAMuslo.AutoSize = true;
            this.lblCaderaAMuslo.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCaderaAMuslo.Location = new System.Drawing.Point(861, 461);
            this.lblCaderaAMuslo.Name = "lblCaderaAMuslo";
            this.lblCaderaAMuslo.Size = new System.Drawing.Size(153, 20);
            this.lblCaderaAMuslo.TabIndex = 134;
            this.lblCaderaAMuslo.Text = "De la cadera al muslo";
            this.lblCaderaAMuslo.Visible = false;
            // 
            // txtCaderaARodilla
            // 
            this.txtCaderaARodilla.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCaderaARodilla.Location = new System.Drawing.Point(631, 533);
            this.txtCaderaARodilla.Name = "txtCaderaARodilla";
            this.txtCaderaARodilla.Size = new System.Drawing.Size(93, 23);
            this.txtCaderaARodilla.TabIndex = 137;
            this.txtCaderaARodilla.Visible = false;
            // 
            // lblCaderaARodilla
            // 
            this.lblCaderaARodilla.AutoSize = true;
            this.lblCaderaARodilla.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCaderaARodilla.Location = new System.Drawing.Point(554, 510);
            this.lblCaderaARodilla.Name = "lblCaderaARodilla";
            this.lblCaderaARodilla.Size = new System.Drawing.Size(168, 20);
            this.lblCaderaARodilla.TabIndex = 136;
            this.lblCaderaARodilla.Text = "De la cadera a la rodilla";
            this.lblCaderaARodilla.Visible = false;
            // 
            // txtCircunferenciaCabeza
            // 
            this.txtCircunferenciaCabeza.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCircunferenciaCabeza.Location = new System.Drawing.Point(668, 181);
            this.txtCircunferenciaCabeza.Name = "txtCircunferenciaCabeza";
            this.txtCircunferenciaCabeza.Size = new System.Drawing.Size(93, 23);
            this.txtCircunferenciaCabeza.TabIndex = 139;
            this.txtCircunferenciaCabeza.Visible = false;
            // 
            // lblCircunferenciaCabeza
            // 
            this.lblCircunferenciaCabeza.AutoSize = true;
            this.lblCircunferenciaCabeza.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCircunferenciaCabeza.Location = new System.Drawing.Point(605, 158);
            this.lblCircunferenciaCabeza.Name = "lblCircunferenciaCabeza";
            this.lblCircunferenciaCabeza.Size = new System.Drawing.Size(191, 20);
            this.lblCircunferenciaCabeza.TabIndex = 138;
            this.lblCircunferenciaCabeza.Text = "Circunferencia de la cabeza";
            this.lblCircunferenciaCabeza.Visible = false;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.White;
            this.btnLimpiar.BackgroundImage = global::UI_Winforms.Properties.Resources.limpiar_fondo_bordo;
            this.btnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.Location = new System.Drawing.Point(242, 538);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(105, 105);
            this.btnLimpiar.TabIndex = 113;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnIngresar
            // 
            this.btnIngresar.BackColor = System.Drawing.Color.YellowGreen;
            this.btnIngresar.BackgroundImage = global::UI_Winforms.Properties.Resources.tick_fondo_verde;
            this.btnIngresar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnIngresar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIngresar.Location = new System.Drawing.Point(65, 538);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(105, 105);
            this.btnIngresar.TabIndex = 112;
            this.btnIngresar.UseVisualStyleBackColor = false;
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
            // 
            // pbImagen
            // 
            this.pbImagen.BackColor = System.Drawing.Color.Transparent;
            this.pbImagen.Image = global::UI_Winforms.Properties.Resources.mano_referencia;
            this.pbImagen.Location = new System.Drawing.Point(703, 197);
            this.pbImagen.Name = "pbImagen";
            this.pbImagen.Size = new System.Drawing.Size(144, 310);
            this.pbImagen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pbImagen.TabIndex = 114;
            this.pbImagen.TabStop = false;
            this.pbImagen.Visible = false;
            // 
            // txtAlturaCabeza
            // 
            this.txtAlturaCabeza.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAlturaCabeza.Location = new System.Drawing.Point(876, 281);
            this.txtAlturaCabeza.Name = "txtAlturaCabeza";
            this.txtAlturaCabeza.Size = new System.Drawing.Size(93, 23);
            this.txtAlturaCabeza.TabIndex = 141;
            this.txtAlturaCabeza.Visible = false;
            // 
            // lblAlturaCabeza
            // 
            this.lblAlturaCabeza.AutoSize = true;
            this.lblAlturaCabeza.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlturaCabeza.Location = new System.Drawing.Point(872, 254);
            this.lblAlturaCabeza.Name = "lblAlturaCabeza";
            this.lblAlturaCabeza.Size = new System.Drawing.Size(137, 20);
            this.lblAlturaCabeza.TabIndex = 140;
            this.lblAlturaCabeza.Text = "Altura de la cabeza";
            this.lblAlturaCabeza.Visible = false;
            // 
            // txtLargoPie
            // 
            this.txtLargoPie.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLargoPie.Location = new System.Drawing.Point(668, 533);
            this.txtLargoPie.Name = "txtLargoPie";
            this.txtLargoPie.Size = new System.Drawing.Size(93, 23);
            this.txtLargoPie.TabIndex = 143;
            this.txtLargoPie.Visible = false;
            // 
            // lblLargoPie
            // 
            this.lblLargoPie.AutoSize = true;
            this.lblLargoPie.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLargoPie.Location = new System.Drawing.Point(665, 559);
            this.lblLargoPie.Name = "lblLargoPie";
            this.lblLargoPie.Size = new System.Drawing.Size(97, 20);
            this.lblLargoPie.TabIndex = 142;
            this.lblLargoPie.Text = "Largo del pie";
            this.lblLargoPie.Visible = false;
            // 
            // txtAlturaTalon
            // 
            this.txtAlturaTalon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAlturaTalon.Location = new System.Drawing.Point(876, 373);
            this.txtAlturaTalon.Name = "txtAlturaTalon";
            this.txtAlturaTalon.Size = new System.Drawing.Size(93, 23);
            this.txtAlturaTalon.TabIndex = 145;
            this.txtAlturaTalon.Visible = false;
            // 
            // lblAlturaTalon
            // 
            this.lblAlturaTalon.AutoSize = true;
            this.lblAlturaTalon.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlturaTalon.Location = new System.Drawing.Point(873, 350);
            this.lblAlturaTalon.Name = "lblAlturaTalon";
            this.lblAlturaTalon.Size = new System.Drawing.Size(103, 20);
            this.lblAlturaTalon.TabIndex = 144;
            this.lblAlturaTalon.Text = "Altura al talón";
            this.lblAlturaTalon.Visible = false;
            // 
            // txtAnchuraPie
            // 
            this.txtAnchuraPie.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAnchuraPie.Location = new System.Drawing.Point(631, 369);
            this.txtAnchuraPie.Name = "txtAnchuraPie";
            this.txtAnchuraPie.Size = new System.Drawing.Size(93, 23);
            this.txtAnchuraPie.TabIndex = 147;
            this.txtAnchuraPie.Visible = false;
            // 
            // lblAnchuraPie
            // 
            this.lblAnchuraPie.AutoSize = true;
            this.lblAnchuraPie.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnchuraPie.Location = new System.Drawing.Point(622, 346);
            this.lblAnchuraPie.Name = "lblAnchuraPie";
            this.lblAnchuraPie.Size = new System.Drawing.Size(113, 20);
            this.lblAnchuraPie.TabIndex = 148;
            this.lblAnchuraPie.Text = "Anchura del pie";
            this.lblAnchuraPie.Visible = false;
            // 
            // txtNumeroMedida
            // 
            this.txtNumeroMedida.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumeroMedida.Location = new System.Drawing.Point(263, 473);
            this.txtNumeroMedida.Name = "txtNumeroMedida";
            this.txtNumeroMedida.Size = new System.Drawing.Size(166, 23);
            this.txtNumeroMedida.TabIndex = 152;
            this.txtNumeroMedida.Visible = false;
            // 
            // cmbUnidadMedida
            // 
            this.cmbUnidadMedida.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnidadMedida.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbUnidadMedida.FormattingEnabled = true;
            this.cmbUnidadMedida.Location = new System.Drawing.Point(263, 407);
            this.cmbUnidadMedida.Name = "cmbUnidadMedida";
            this.cmbUnidadMedida.Size = new System.Drawing.Size(166, 23);
            this.cmbUnidadMedida.TabIndex = 151;
            this.cmbUnidadMedida.Visible = false;
            // 
            // lblNumeroMedida
            // 
            this.lblNumeroMedida.AutoSize = true;
            this.lblNumeroMedida.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroMedida.Location = new System.Drawing.Point(259, 450);
            this.lblNumeroMedida.Name = "lblNumeroMedida";
            this.lblNumeroMedida.Size = new System.Drawing.Size(66, 20);
            this.lblNumeroMedida.TabIndex = 150;
            this.lblNumeroMedida.Text = "Número:";
            this.lblNumeroMedida.Visible = false;
            // 
            // lblUnidadMedida
            // 
            this.lblUnidadMedida.AutoSize = true;
            this.lblUnidadMedida.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnidadMedida.Location = new System.Drawing.Point(259, 384);
            this.lblUnidadMedida.Name = "lblUnidadMedida";
            this.lblUnidadMedida.Size = new System.Drawing.Size(136, 20);
            this.lblUnidadMedida.TabIndex = 149;
            this.lblUnidadMedida.Text = "Unidad de medida:";
            this.lblUnidadMedida.Visible = false;
            // 
            // txtDescripcionProducto
            // 
            this.txtDescripcionProducto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescripcionProducto.Location = new System.Drawing.Point(26, 339);
            this.txtDescripcionProducto.Name = "txtDescripcionProducto";
            this.txtDescripcionProducto.Size = new System.Drawing.Size(166, 23);
            this.txtDescripcionProducto.TabIndex = 158;
            this.txtDescripcionProducto.Visible = false;
            // 
            // cmbSubtipoProducto
            // 
            this.cmbSubtipoProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubtipoProducto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSubtipoProducto.FormattingEnabled = true;
            this.cmbSubtipoProducto.Location = new System.Drawing.Point(26, 273);
            this.cmbSubtipoProducto.Name = "cmbSubtipoProducto";
            this.cmbSubtipoProducto.Size = new System.Drawing.Size(166, 23);
            this.cmbSubtipoProducto.TabIndex = 157;
            this.cmbSubtipoProducto.Visible = false;
            this.cmbSubtipoProducto.SelectionChangeCommitted += new System.EventHandler(this.cmbSubtipoProducto_SelectionChangeCommitted);
            this.cmbSubtipoProducto.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbSubtipoProductoFormato);
            // 
            // cmbTipoProducto
            // 
            this.cmbTipoProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoProducto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTipoProducto.FormattingEnabled = true;
            this.cmbTipoProducto.Location = new System.Drawing.Point(26, 206);
            this.cmbTipoProducto.Name = "cmbTipoProducto";
            this.cmbTipoProducto.Size = new System.Drawing.Size(166, 23);
            this.cmbTipoProducto.TabIndex = 156;
            this.cmbTipoProducto.Visible = false;
            this.cmbTipoProducto.SelectionChangeCommitted += new System.EventHandler(this.cmbTipoProducto_SelectionChangeCommitted);
            this.cmbTipoProducto.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbTipoProductoFormato);
            // 
            // lblDescripcionProducto
            // 
            this.lblDescripcionProducto.AutoSize = true;
            this.lblDescripcionProducto.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcionProducto.Location = new System.Drawing.Point(22, 316);
            this.lblDescripcionProducto.Name = "lblDescripcionProducto";
            this.lblDescripcionProducto.Size = new System.Drawing.Size(151, 20);
            this.lblDescripcionProducto.TabIndex = 155;
            this.lblDescripcionProducto.Text = "Descripción/Nombre:";
            this.lblDescripcionProducto.Visible = false;
            // 
            // lblSubtipoProducto
            // 
            this.lblSubtipoProducto.AutoSize = true;
            this.lblSubtipoProducto.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtipoProducto.Location = new System.Drawing.Point(22, 250);
            this.lblSubtipoProducto.Name = "lblSubtipoProducto";
            this.lblSubtipoProducto.Size = new System.Drawing.Size(150, 20);
            this.lblSubtipoProducto.TabIndex = 154;
            this.lblSubtipoProducto.Text = "Subtipo de producto:";
            this.lblSubtipoProducto.Visible = false;
            // 
            // lblTipoProducto
            // 
            this.lblTipoProducto.AutoSize = true;
            this.lblTipoProducto.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoProducto.Location = new System.Drawing.Point(22, 183);
            this.lblTipoProducto.Name = "lblTipoProducto";
            this.lblTipoProducto.Size = new System.Drawing.Size(128, 20);
            this.lblTipoProducto.TabIndex = 153;
            this.lblTipoProducto.Text = "Tipo de producto:";
            this.lblTipoProducto.Visible = false;
            // 
            // txtAlturaCabeza2
            // 
            this.txtAlturaCabeza2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAlturaCabeza2.Location = new System.Drawing.Point(844, 152);
            this.txtAlturaCabeza2.Name = "txtAlturaCabeza2";
            this.txtAlturaCabeza2.Size = new System.Drawing.Size(93, 23);
            this.txtAlturaCabeza2.TabIndex = 160;
            this.txtAlturaCabeza2.Visible = false;
            // 
            // lblAlturaCabeza2
            // 
            this.lblAlturaCabeza2.AutoSize = true;
            this.lblAlturaCabeza2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlturaCabeza2.Location = new System.Drawing.Point(835, 129);
            this.lblAlturaCabeza2.Name = "lblAlturaCabeza2";
            this.lblAlturaCabeza2.Size = new System.Drawing.Size(215, 20);
            this.lblAlturaCabeza2.TabIndex = 159;
            this.lblAlturaCabeza2.Text = "Altura a cabeza (para capucha)";
            this.lblAlturaCabeza2.Visible = false;
            // 
            // txtDedoAPalma
            // 
            this.txtDedoAPalma.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDedoAPalma.Location = new System.Drawing.Point(730, 168);
            this.txtDedoAPalma.Name = "txtDedoAPalma";
            this.txtDedoAPalma.Size = new System.Drawing.Size(93, 23);
            this.txtDedoAPalma.TabIndex = 162;
            this.txtDedoAPalma.Visible = false;
            // 
            // lblDedoAPalma
            // 
            this.lblDedoAPalma.AutoSize = true;
            this.lblDedoAPalma.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDedoAPalma.Location = new System.Drawing.Point(699, 145);
            this.lblDedoAPalma.Name = "lblDedoAPalma";
            this.lblDedoAPalma.Size = new System.Drawing.Size(161, 20);
            this.lblDedoAPalma.TabIndex = 161;
            this.lblDedoAPalma.Text = "Dedo corazón a palma";
            this.lblDedoAPalma.Visible = false;
            // 
            // txtCircunferenciaNudillos
            // 
            this.txtCircunferenciaNudillos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCircunferenciaNudillos.Location = new System.Drawing.Point(853, 310);
            this.txtCircunferenciaNudillos.Name = "txtCircunferenciaNudillos";
            this.txtCircunferenciaNudillos.Size = new System.Drawing.Size(93, 23);
            this.txtCircunferenciaNudillos.TabIndex = 164;
            this.txtCircunferenciaNudillos.Visible = false;
            // 
            // lblCircunferenciaNudillos
            // 
            this.lblCircunferenciaNudillos.AutoSize = true;
            this.lblCircunferenciaNudillos.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCircunferenciaNudillos.Location = new System.Drawing.Point(849, 283);
            this.lblCircunferenciaNudillos.Name = "lblCircunferenciaNudillos";
            this.lblCircunferenciaNudillos.Size = new System.Drawing.Size(169, 20);
            this.lblCircunferenciaNudillos.TabIndex = 163;
            this.lblCircunferenciaNudillos.Text = "Circunferencia (nudillos)";
            this.lblCircunferenciaNudillos.Visible = false;
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.YellowGreen;
            this.btnActualizar.BackgroundImage = global::UI_Winforms.Properties.Resources.tick_fondo_verde;
            this.btnActualizar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnActualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.Location = new System.Drawing.Point(65, 538);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(105, 105);
            this.btnActualizar.TabIndex = 165;
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Visible = false;
            // 
            // rbtnProducto
            // 
            this.rbtnProducto.AutoSize = true;
            this.rbtnProducto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnProducto.Location = new System.Drawing.Point(6, 29);
            this.rbtnProducto.Name = "rbtnProducto";
            this.rbtnProducto.Size = new System.Drawing.Size(79, 21);
            this.rbtnProducto.TabIndex = 166;
            this.rbtnProducto.TabStop = true;
            this.rbtnProducto.Text = "Producto";
            this.rbtnProducto.UseVisualStyleBackColor = true;
            this.rbtnProducto.CheckedChanged += new System.EventHandler(this.rbtnProducto_CheckedChanged);
            // 
            // rbtnMedida
            // 
            this.rbtnMedida.AutoSize = true;
            this.rbtnMedida.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnMedida.Location = new System.Drawing.Point(235, 29);
            this.rbtnMedida.Name = "rbtnMedida";
            this.rbtnMedida.Size = new System.Drawing.Size(71, 21);
            this.rbtnMedida.TabIndex = 167;
            this.rbtnMedida.TabStop = true;
            this.rbtnMedida.Text = "Medida";
            this.rbtnMedida.UseVisualStyleBackColor = true;
            this.rbtnMedida.CheckedChanged += new System.EventHandler(this.rbtnMedida_CheckedChanged);
            // 
            // gpbOpcion
            // 
            this.gpbOpcion.Controls.Add(this.rbtnMedida);
            this.gpbOpcion.Controls.Add(this.rbtnProducto);
            this.gpbOpcion.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbOpcion.Location = new System.Drawing.Point(65, 100);
            this.gpbOpcion.Name = "gpbOpcion";
            this.gpbOpcion.Size = new System.Drawing.Size(312, 65);
            this.gpbOpcion.TabIndex = 168;
            this.gpbOpcion.TabStop = false;
            this.gpbOpcion.Text = "Selecciona una opción:";
            // 
            // frmMedidaIngresar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1076, 752);
            this.Controls.Add(this.gpbOpcion);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.txtCircunferenciaNudillos);
            this.Controls.Add(this.lblCircunferenciaNudillos);
            this.Controls.Add(this.txtDedoAPalma);
            this.Controls.Add(this.lblDedoAPalma);
            this.Controls.Add(this.txtAlturaCabeza2);
            this.Controls.Add(this.lblAlturaCabeza2);
            this.Controls.Add(this.txtDescripcionProducto);
            this.Controls.Add(this.cmbSubtipoProducto);
            this.Controls.Add(this.cmbTipoProducto);
            this.Controls.Add(this.lblDescripcionProducto);
            this.Controls.Add(this.lblSubtipoProducto);
            this.Controls.Add(this.lblTipoProducto);
            this.Controls.Add(this.txtNumeroMedida);
            this.Controls.Add(this.cmbUnidadMedida);
            this.Controls.Add(this.lblNumeroMedida);
            this.Controls.Add(this.lblUnidadMedida);
            this.Controls.Add(this.lblAnchuraPie);
            this.Controls.Add(this.txtAnchuraPie);
            this.Controls.Add(this.txtAlturaTalon);
            this.Controls.Add(this.lblAlturaTalon);
            this.Controls.Add(this.txtLargoPie);
            this.Controls.Add(this.lblLargoPie);
            this.Controls.Add(this.txtAlturaCabeza);
            this.Controls.Add(this.lblAlturaCabeza);
            this.Controls.Add(this.txtCircunferenciaCabeza);
            this.Controls.Add(this.lblCircunferenciaCabeza);
            this.Controls.Add(this.txtCaderaARodilla);
            this.Controls.Add(this.lblCaderaARodilla);
            this.Controls.Add(this.txtCaderaAMuslo);
            this.Controls.Add(this.lblCaderaAMuslo);
            this.Controls.Add(this.txtHombroACintura);
            this.Controls.Add(this.lblHombroACintura);
            this.Controls.Add(this.txtHombroACadera);
            this.Controls.Add(this.lblHombroACadera);
            this.Controls.Add(this.txtBusto);
            this.Controls.Add(this.lblBusto);
            this.Controls.Add(this.txtHombroARodilla);
            this.Controls.Add(this.lblHombroARodilla);
            this.Controls.Add(this.txtHombros);
            this.Controls.Add(this.lblHombros);
            this.Controls.Add(this.txtCintura);
            this.Controls.Add(this.lblCintura);
            this.Controls.Add(this.txtCadera);
            this.Controls.Add(this.lblCadera);
            this.Controls.Add(this.txtHombroACodo);
            this.Controls.Add(this.lblHombroACodo);
            this.Controls.Add(this.lblSubTitulo);
            this.Controls.Add(this.txtHombroAMuñeca);
            this.Controls.Add(this.lblHombroAMuñeca);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnIngresar);
            this.Controls.Add(this.txtDescripcionMedida);
            this.Controls.Add(this.cmbSubtipoMedida);
            this.Controls.Add(this.cmbTipoMedida);
            this.Controls.Add(this.lblDescripcionMedida);
            this.Controls.Add(this.lblSubtipoMedida);
            this.Controls.Add(this.lblTipoMedida);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.pbImagen);
            this.Name = "frmMedidaIngresar";
            this.Text = "Ingresar medida";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMedidaIngresar_FormClosing);
            this.Load += new System.EventHandler(this.frmMedidaIngresar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbImagen)).EndInit();
            this.gpbOpcion.ResumeLayout(false);
            this.gpbOpcion.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cmbSubtipoMedida;
        private System.Windows.Forms.ComboBox cmbTipoMedida;
        private System.Windows.Forms.Label lblDescripcionMedida;
        private System.Windows.Forms.Label lblSubtipoMedida;
        private System.Windows.Forms.Label lblTipoMedida;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtDescripcionMedida;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.PictureBox pbImagen;
        private System.Windows.Forms.TextBox txtHombroAMuñeca;
        private System.Windows.Forms.Label lblHombroAMuñeca;
        private System.Windows.Forms.Label lblSubTitulo;
        private System.Windows.Forms.TextBox txtHombroACodo;
        private System.Windows.Forms.Label lblHombroACodo;
        private System.Windows.Forms.TextBox txtCadera;
        private System.Windows.Forms.Label lblCadera;
        private System.Windows.Forms.TextBox txtCintura;
        private System.Windows.Forms.Label lblCintura;
        private System.Windows.Forms.TextBox txtHombros;
        private System.Windows.Forms.Label lblHombros;
        private System.Windows.Forms.TextBox txtHombroARodilla;
        private System.Windows.Forms.Label lblHombroARodilla;
        private System.Windows.Forms.TextBox txtBusto;
        private System.Windows.Forms.Label lblBusto;
        private System.Windows.Forms.TextBox txtHombroACadera;
        private System.Windows.Forms.Label lblHombroACadera;
        private System.Windows.Forms.TextBox txtHombroACintura;
        private System.Windows.Forms.Label lblHombroACintura;
        private System.Windows.Forms.TextBox txtCaderaAMuslo;
        private System.Windows.Forms.Label lblCaderaAMuslo;
        private System.Windows.Forms.TextBox txtCaderaARodilla;
        private System.Windows.Forms.Label lblCaderaARodilla;
        private System.Windows.Forms.TextBox txtCircunferenciaCabeza;
        private System.Windows.Forms.Label lblCircunferenciaCabeza;
        private System.Windows.Forms.TextBox txtAlturaCabeza;
        private System.Windows.Forms.Label lblAlturaCabeza;
        private System.Windows.Forms.TextBox txtLargoPie;
        private System.Windows.Forms.Label lblLargoPie;
        private System.Windows.Forms.TextBox txtAlturaTalon;
        private System.Windows.Forms.Label lblAlturaTalon;
        private System.Windows.Forms.TextBox txtAnchuraPie;
        private System.Windows.Forms.Label lblAnchuraPie;
        private System.Windows.Forms.TextBox txtNumeroMedida;
        private System.Windows.Forms.ComboBox cmbUnidadMedida;
        private System.Windows.Forms.Label lblNumeroMedida;
        private System.Windows.Forms.Label lblUnidadMedida;
        private System.Windows.Forms.TextBox txtDescripcionProducto;
        private System.Windows.Forms.ComboBox cmbSubtipoProducto;
        private System.Windows.Forms.ComboBox cmbTipoProducto;
        private System.Windows.Forms.Label lblDescripcionProducto;
        private System.Windows.Forms.Label lblSubtipoProducto;
        private System.Windows.Forms.Label lblTipoProducto;
        private System.Windows.Forms.TextBox txtAlturaCabeza2;
        private System.Windows.Forms.Label lblAlturaCabeza2;
        private System.Windows.Forms.TextBox txtDedoAPalma;
        private System.Windows.Forms.Label lblDedoAPalma;
        private System.Windows.Forms.TextBox txtCircunferenciaNudillos;
        private System.Windows.Forms.Label lblCircunferenciaNudillos;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.RadioButton rbtnProducto;
        private System.Windows.Forms.RadioButton rbtnMedida;
        private System.Windows.Forms.GroupBox gpbOpcion;
    }
}