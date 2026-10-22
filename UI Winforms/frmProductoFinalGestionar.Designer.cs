namespace UI_Winforms
{
    partial class frmProductoFinalGestionar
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
            this.label1 = new System.Windows.Forms.Label();
            this.dgvPF = new System.Windows.Forms.DataGridView();
            this.lblCodigoHeader = new System.Windows.Forms.Label();
            this.lblColoresHeader = new System.Windows.Forms.Label();
            this.lblNombreHeader = new System.Windows.Forms.Label();
            this.lblMedidasHeader = new System.Windows.Forms.Label();
            this.lblPrecioHeader = new System.Windows.Forms.Label();
            this.lblExtraHeader = new System.Windows.Forms.Label();
            this.lblMaterialHeader = new System.Windows.Forms.Label();
            this.lblSubtipoHeader = new System.Windows.Forms.Label();
            this.lblTipoHeader = new System.Windows.Forms.Label();
            this.lblExtraDesc = new System.Windows.Forms.Label();
            this.lblMaterialDesc = new System.Windows.Forms.Label();
            this.lblSubtipoDesc = new System.Windows.Forms.Label();
            this.lblTipoDesc = new System.Windows.Forms.Label();
            this.lblNombreDesc = new System.Windows.Forms.Label();
            this.lblMedidasDesc = new System.Windows.Forms.Label();
            this.lblPrecioDesc = new System.Windows.Forms.Label();
            this.lblColoresDesc = new System.Windows.Forms.Label();
            this.lblCodigoDesc = new System.Windows.Forms.Label();
            this.btnFiltrarCancelar = new System.Windows.Forms.Button();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnBaja = new System.Windows.Forms.Button();
            this.btnAlta = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPF)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(295, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(400, 50);
            this.label1.TabIndex = 11;
            this.label1.Text = "PRODUCTOS FINALES";
            // 
            // dgvPF
            // 
            this.dgvPF.AllowUserToAddRows = false;
            this.dgvPF.AllowUserToDeleteRows = false;
            this.dgvPF.AllowUserToResizeColumns = false;
            this.dgvPF.AllowUserToResizeRows = false;
            this.dgvPF.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPF.Location = new System.Drawing.Point(12, 59);
            this.dgvPF.Name = "dgvPF";
            this.dgvPF.ShowEditingIcon = false;
            this.dgvPF.Size = new System.Drawing.Size(1003, 426);
            this.dgvPF.TabIndex = 6;
            this.dgvPF.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvPF_CellFormatting);
            this.dgvPF.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvPF_RowHeaderMouseClick);
            this.dgvPF.Click += new System.EventHandler(this.dgvPF_Click);
            // 
            // lblCodigoHeader
            // 
            this.lblCodigoHeader.AutoSize = true;
            this.lblCodigoHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodigoHeader.Location = new System.Drawing.Point(1080, 59);
            this.lblCodigoHeader.Name = "lblCodigoHeader";
            this.lblCodigoHeader.Size = new System.Drawing.Size(69, 23);
            this.lblCodigoHeader.TabIndex = 12;
            this.lblCodigoHeader.Text = "Código:";
            // 
            // lblColoresHeader
            // 
            this.lblColoresHeader.AutoSize = true;
            this.lblColoresHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblColoresHeader.Location = new System.Drawing.Point(1080, 267);
            this.lblColoresHeader.Name = "lblColoresHeader";
            this.lblColoresHeader.Size = new System.Drawing.Size(71, 23);
            this.lblColoresHeader.TabIndex = 15;
            this.lblColoresHeader.Text = "Colores:";
            // 
            // lblNombreHeader
            // 
            this.lblNombreHeader.AutoSize = true;
            this.lblNombreHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreHeader.Location = new System.Drawing.Point(1080, 210);
            this.lblNombreHeader.Name = "lblNombreHeader";
            this.lblNombreHeader.Size = new System.Drawing.Size(77, 23);
            this.lblNombreHeader.TabIndex = 14;
            this.lblNombreHeader.Text = "Nombre:";
            // 
            // lblMedidasHeader
            // 
            this.lblMedidasHeader.AutoSize = true;
            this.lblMedidasHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedidasHeader.Location = new System.Drawing.Point(1080, 406);
            this.lblMedidasHeader.Name = "lblMedidasHeader";
            this.lblMedidasHeader.Size = new System.Drawing.Size(78, 23);
            this.lblMedidasHeader.TabIndex = 17;
            this.lblMedidasHeader.Text = "Medidas:";
            // 
            // lblPrecioHeader
            // 
            this.lblPrecioHeader.AutoSize = true;
            this.lblPrecioHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioHeader.Location = new System.Drawing.Point(1080, 351);
            this.lblPrecioHeader.Name = "lblPrecioHeader";
            this.lblPrecioHeader.Size = new System.Drawing.Size(61, 23);
            this.lblPrecioHeader.TabIndex = 16;
            this.lblPrecioHeader.Text = "PrecioUnitario:";
            // 
            // lblExtraHeader
            // 
            this.lblExtraHeader.AutoSize = true;
            this.lblExtraHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExtraHeader.Location = new System.Drawing.Point(1080, 578);
            this.lblExtraHeader.Name = "lblExtraHeader";
            this.lblExtraHeader.Size = new System.Drawing.Size(52, 23);
            this.lblExtraHeader.TabIndex = 21;
            this.lblExtraHeader.Text = "Extra:";
            // 
            // lblMaterialHeader
            // 
            this.lblMaterialHeader.AutoSize = true;
            this.lblMaterialHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaterialHeader.Location = new System.Drawing.Point(1080, 492);
            this.lblMaterialHeader.Name = "lblMaterialHeader";
            this.lblMaterialHeader.Size = new System.Drawing.Size(79, 46);
            this.lblMaterialHeader.TabIndex = 20;
            this.lblMaterialHeader.Text = "Material \r\nutilizado:";
            // 
            // lblSubtipoHeader
            // 
            this.lblSubtipoHeader.AutoSize = true;
            this.lblSubtipoHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtipoHeader.Location = new System.Drawing.Point(1080, 154);
            this.lblSubtipoHeader.Name = "lblSubtipoHeader";
            this.lblSubtipoHeader.Size = new System.Drawing.Size(73, 23);
            this.lblSubtipoHeader.TabIndex = 19;
            this.lblSubtipoHeader.Text = "Subtipo:";
            // 
            // lblTipoHeader
            // 
            this.lblTipoHeader.AutoSize = true;
            this.lblTipoHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoHeader.Location = new System.Drawing.Point(1080, 104);
            this.lblTipoHeader.Name = "lblTipoHeader";
            this.lblTipoHeader.Size = new System.Drawing.Size(47, 23);
            this.lblTipoHeader.TabIndex = 18;
            this.lblTipoHeader.Text = "Tipo:";
            // 
            // lblExtraDesc
            // 
            this.lblExtraDesc.AutoSize = true;
            this.lblExtraDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExtraDesc.Location = new System.Drawing.Point(1189, 578);
            this.lblExtraDesc.Name = "lblExtraDesc";
            this.lblExtraDesc.Size = new System.Drawing.Size(37, 23);
            this.lblExtraDesc.TabIndex = 30;
            this.lblExtraDesc.Text = "aaa";
            // 
            // lblMaterialDesc
            // 
            this.lblMaterialDesc.AutoSize = true;
            this.lblMaterialDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaterialDesc.Location = new System.Drawing.Point(1189, 492);
            this.lblMaterialDesc.Name = "lblMaterialDesc";
            this.lblMaterialDesc.Size = new System.Drawing.Size(37, 23);
            this.lblMaterialDesc.TabIndex = 29;
            this.lblMaterialDesc.Text = "aaa";
            // 
            // lblSubtipoDesc
            // 
            this.lblSubtipoDesc.AutoSize = true;
            this.lblSubtipoDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtipoDesc.Location = new System.Drawing.Point(1189, 154);
            this.lblSubtipoDesc.Name = "lblSubtipoDesc";
            this.lblSubtipoDesc.Size = new System.Drawing.Size(37, 23);
            this.lblSubtipoDesc.TabIndex = 28;
            this.lblSubtipoDesc.Text = "aaa";
            // 
            // lblTipoDesc
            // 
            this.lblTipoDesc.AutoSize = true;
            this.lblTipoDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoDesc.Location = new System.Drawing.Point(1189, 104);
            this.lblTipoDesc.Name = "lblTipoDesc";
            this.lblTipoDesc.Size = new System.Drawing.Size(37, 23);
            this.lblTipoDesc.TabIndex = 27;
            this.lblTipoDesc.Text = "aaa";
            // 
            // lblNombreDesc
            // 
            this.lblNombreDesc.AutoSize = true;
            this.lblNombreDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreDesc.Location = new System.Drawing.Point(1189, 210);
            this.lblNombreDesc.Name = "lblNombreDesc";
            this.lblNombreDesc.Size = new System.Drawing.Size(37, 23);
            this.lblNombreDesc.TabIndex = 26;
            this.lblNombreDesc.Text = "aaa";
            // 
            // lblMedidasDesc
            // 
            this.lblMedidasDesc.AutoSize = true;
            this.lblMedidasDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedidasDesc.Location = new System.Drawing.Point(1189, 406);
            this.lblMedidasDesc.Name = "lblMedidasDesc";
            this.lblMedidasDesc.Size = new System.Drawing.Size(37, 23);
            this.lblMedidasDesc.TabIndex = 25;
            this.lblMedidasDesc.Text = "aaa";
            // 
            // lblPrecioDesc
            // 
            this.lblPrecioDesc.AutoSize = true;
            this.lblPrecioDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioDesc.Location = new System.Drawing.Point(1189, 351);
            this.lblPrecioDesc.Name = "lblPrecioDesc";
            this.lblPrecioDesc.Size = new System.Drawing.Size(37, 23);
            this.lblPrecioDesc.TabIndex = 24;
            this.lblPrecioDesc.Text = "aaa";
            // 
            // lblColoresDesc
            // 
            this.lblColoresDesc.AutoSize = true;
            this.lblColoresDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblColoresDesc.Location = new System.Drawing.Point(1189, 267);
            this.lblColoresDesc.Name = "lblColoresDesc";
            this.lblColoresDesc.Size = new System.Drawing.Size(37, 23);
            this.lblColoresDesc.TabIndex = 23;
            this.lblColoresDesc.Text = "aaa";
            // 
            // lblCodigoDesc
            // 
            this.lblCodigoDesc.AutoSize = true;
            this.lblCodigoDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodigoDesc.Location = new System.Drawing.Point(1189, 59);
            this.lblCodigoDesc.Name = "lblCodigoDesc";
            this.lblCodigoDesc.Size = new System.Drawing.Size(37, 23);
            this.lblCodigoDesc.TabIndex = 22;
            this.lblCodigoDesc.Text = "aaa";
            // 
            // btnFiltrarCancelar
            // 
            this.btnFiltrarCancelar.BackColor = System.Drawing.Color.White;
            this.btnFiltrarCancelar.BackgroundImage = global::UI_Winforms.Properties.Resources.lupacancelar;
            this.btnFiltrarCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFiltrarCancelar.Location = new System.Drawing.Point(985, 23);
            this.btnFiltrarCancelar.Name = "btnFiltrarCancelar";
            this.btnFiltrarCancelar.Size = new System.Drawing.Size(30, 30);
            this.btnFiltrarCancelar.TabIndex = 31;
            this.btnFiltrarCancelar.UseVisualStyleBackColor = false;
            this.btnFiltrarCancelar.Click += new System.EventHandler(this.btnFiltrarCancelar_Click);
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.BackColor = System.Drawing.Color.White;
            this.btnFiltrar.BackgroundImage = global::UI_Winforms.Properties.Resources.lupa2;
            this.btnFiltrar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFiltrar.Location = new System.Drawing.Point(667, 513);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(110, 110);
            this.btnFiltrar.TabIndex = 10;
            this.btnFiltrar.UseVisualStyleBackColor = false;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.BackColor = System.Drawing.Color.White;
            this.btnModificar.BackgroundImage = global::UI_Winforms.Properties.Resources.lapiz_negro1;
            this.btnModificar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnModificar.Location = new System.Drawing.Point(517, 513);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(110, 110);
            this.btnModificar.TabIndex = 9;
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnBaja
            // 
            this.btnBaja.BackColor = System.Drawing.Color.White;
            this.btnBaja.BackgroundImage = global::UI_Winforms.Properties.Resources.tacho_basura_negro1;
            this.btnBaja.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBaja.Location = new System.Drawing.Point(367, 513);
            this.btnBaja.Name = "btnBaja";
            this.btnBaja.Size = new System.Drawing.Size(110, 110);
            this.btnBaja.TabIndex = 8;
            this.btnBaja.UseVisualStyleBackColor = false;
            this.btnBaja.Click += new System.EventHandler(this.btnBaja_Click);
            // 
            // btnAlta
            // 
            this.btnAlta.BackColor = System.Drawing.Color.White;
            this.btnAlta.BackgroundImage = global::UI_Winforms.Properties.Resources.mas_blanco;
            this.btnAlta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAlta.Location = new System.Drawing.Point(217, 513);
            this.btnAlta.Name = "btnAlta";
            this.btnAlta.Size = new System.Drawing.Size(110, 110);
            this.btnAlta.TabIndex = 7;
            this.btnAlta.UseVisualStyleBackColor = false;
            this.btnAlta.Click += new System.EventHandler(this.btnAlta_Click);
            // 
            // frmProductoFinalGestionar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1460, 651);
            this.Controls.Add(this.btnFiltrarCancelar);
            this.Controls.Add(this.lblExtraDesc);
            this.Controls.Add(this.lblMaterialDesc);
            this.Controls.Add(this.lblSubtipoDesc);
            this.Controls.Add(this.lblTipoDesc);
            this.Controls.Add(this.lblNombreDesc);
            this.Controls.Add(this.lblMedidasDesc);
            this.Controls.Add(this.lblPrecioDesc);
            this.Controls.Add(this.lblColoresDesc);
            this.Controls.Add(this.lblCodigoDesc);
            this.Controls.Add(this.lblExtraHeader);
            this.Controls.Add(this.lblMaterialHeader);
            this.Controls.Add(this.lblSubtipoHeader);
            this.Controls.Add(this.lblTipoHeader);
            this.Controls.Add(this.lblMedidasHeader);
            this.Controls.Add(this.lblPrecioHeader);
            this.Controls.Add(this.lblColoresHeader);
            this.Controls.Add(this.lblNombreHeader);
            this.Controls.Add(this.lblCodigoHeader);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnFiltrar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnBaja);
            this.Controls.Add(this.btnAlta);
            this.Controls.Add(this.dgvPF);
            this.Name = "frmProductoFinalGestionar";
            this.Text = "Gestión de productos finales";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmProductoFinalGestionar_FormClosing);
            this.Load += new System.EventHandler(this.frmProductoFinalGestionar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPF)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnBaja;
        private System.Windows.Forms.Button btnAlta;
        private System.Windows.Forms.DataGridView dgvPF;
        private System.Windows.Forms.Label lblCodigoHeader;
        private System.Windows.Forms.Label lblColoresHeader;
        private System.Windows.Forms.Label lblNombreHeader;
        private System.Windows.Forms.Label lblMedidasHeader;
        private System.Windows.Forms.Label lblPrecioHeader;
        private System.Windows.Forms.Label lblExtraHeader;
        private System.Windows.Forms.Label lblMaterialHeader;
        private System.Windows.Forms.Label lblSubtipoHeader;
        private System.Windows.Forms.Label lblTipoHeader;
        private System.Windows.Forms.Label lblExtraDesc;
        private System.Windows.Forms.Label lblMaterialDesc;
        private System.Windows.Forms.Label lblSubtipoDesc;
        private System.Windows.Forms.Label lblTipoDesc;
        private System.Windows.Forms.Label lblNombreDesc;
        private System.Windows.Forms.Label lblMedidasDesc;
        private System.Windows.Forms.Label lblPrecioDesc;
        private System.Windows.Forms.Label lblColoresDesc;
        private System.Windows.Forms.Label lblCodigoDesc;
        private System.Windows.Forms.Button btnFiltrarCancelar;
    }
}