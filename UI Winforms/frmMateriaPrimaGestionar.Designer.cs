namespace UI_Winforms
{
    partial class frmMateriaPrimaGestionar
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
            this.dgvMP = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.lblExtraDesc = new System.Windows.Forms.Label();
            this.lblSubtipoDesc = new System.Windows.Forms.Label();
            this.lblTipoDesc = new System.Windows.Forms.Label();
            this.lblProveedorDesc = new System.Windows.Forms.Label();
            this.lblPrecioHistoricoDesc = new System.Windows.Forms.Label();
            this.lblPrecioActualizadoDesc = new System.Windows.Forms.Label();
            this.lblColoresDesc = new System.Windows.Forms.Label();
            this.lblCalidadDesc = new System.Windows.Forms.Label();
            this.lblExtraHeader = new System.Windows.Forms.Label();
            this.lblSubtipoHeader = new System.Windows.Forms.Label();
            this.lblTipoHeader = new System.Windows.Forms.Label();
            this.lblPrecioHistoricoHeader = new System.Windows.Forms.Label();
            this.lblPrecioActualizadoHeader = new System.Windows.Forms.Label();
            this.lblColoresHeader = new System.Windows.Forms.Label();
            this.lblProveedorHeader = new System.Windows.Forms.Label();
            this.lblCalidadHeader = new System.Windows.Forms.Label();
            this.btnFiltrarCancelar = new System.Windows.Forms.Button();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnBaja = new System.Windows.Forms.Button();
            this.btnAlta = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMP)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMP
            // 
            this.dgvMP.AllowUserToAddRows = false;
            this.dgvMP.AllowUserToDeleteRows = false;
            this.dgvMP.AllowUserToResizeColumns = false;
            this.dgvMP.AllowUserToResizeRows = false;
            this.dgvMP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMP.Location = new System.Drawing.Point(12, 61);
            this.dgvMP.Name = "dgvMP";
            this.dgvMP.ShowEditingIcon = false;
            this.dgvMP.Size = new System.Drawing.Size(1003, 426);
            this.dgvMP.TabIndex = 0;
            this.dgvMP.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvMP_CellFormatting);
            this.dgvMP.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvMP_RowHeaderMouseClick);
            this.dgvMP.Click += new System.EventHandler(this.dgvMP_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(311, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(356, 50);
            this.label1.TabIndex = 5;
            this.label1.Text = "MATERIAS PRIMAS";
            // 
            // lblExtraDesc
            // 
            this.lblExtraDesc.AutoSize = true;
            this.lblExtraDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExtraDesc.Location = new System.Drawing.Point(1183, 503);
            this.lblExtraDesc.Name = "lblExtraDesc";
            this.lblExtraDesc.Size = new System.Drawing.Size(37, 23);
            this.lblExtraDesc.TabIndex = 48;
            this.lblExtraDesc.Text = "aaa";
            // 
            // lblSubtipoDesc
            // 
            this.lblSubtipoDesc.AutoSize = true;
            this.lblSubtipoDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtipoDesc.Location = new System.Drawing.Point(1183, 112);
            this.lblSubtipoDesc.Name = "lblSubtipoDesc";
            this.lblSubtipoDesc.Size = new System.Drawing.Size(37, 23);
            this.lblSubtipoDesc.TabIndex = 46;
            this.lblSubtipoDesc.Text = "aaa";
            // 
            // lblTipoDesc
            // 
            this.lblTipoDesc.AutoSize = true;
            this.lblTipoDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoDesc.Location = new System.Drawing.Point(1183, 62);
            this.lblTipoDesc.Name = "lblTipoDesc";
            this.lblTipoDesc.Size = new System.Drawing.Size(37, 23);
            this.lblTipoDesc.TabIndex = 45;
            this.lblTipoDesc.Text = "aaa";
            // 
            // lblProveedorDesc
            // 
            this.lblProveedorDesc.AutoSize = true;
            this.lblProveedorDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProveedorDesc.Location = new System.Drawing.Point(1183, 318);
            this.lblProveedorDesc.Name = "lblProveedorDesc";
            this.lblProveedorDesc.Size = new System.Drawing.Size(37, 23);
            this.lblProveedorDesc.TabIndex = 44;
            this.lblProveedorDesc.Text = "aaa";
            // 
            // lblPrecioHistoricoDesc
            // 
            this.lblPrecioHistoricoDesc.AutoSize = true;
            this.lblPrecioHistoricoDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioHistoricoDesc.Location = new System.Drawing.Point(1183, 446);
            this.lblPrecioHistoricoDesc.Name = "lblPrecioHistoricoDesc";
            this.lblPrecioHistoricoDesc.Size = new System.Drawing.Size(37, 23);
            this.lblPrecioHistoricoDesc.TabIndex = 43;
            this.lblPrecioHistoricoDesc.Text = "aaa";
            // 
            // lblPrecioActualizadoDesc
            // 
            this.lblPrecioActualizadoDesc.AutoSize = true;
            this.lblPrecioActualizadoDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioActualizadoDesc.Location = new System.Drawing.Point(1183, 381);
            this.lblPrecioActualizadoDesc.Name = "lblPrecioActualizadoDesc";
            this.lblPrecioActualizadoDesc.Size = new System.Drawing.Size(37, 23);
            this.lblPrecioActualizadoDesc.TabIndex = 42;
            this.lblPrecioActualizadoDesc.Text = "aaa";
            // 
            // lblColoresDesc
            // 
            this.lblColoresDesc.AutoSize = true;
            this.lblColoresDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblColoresDesc.Location = new System.Drawing.Point(1183, 168);
            this.lblColoresDesc.Name = "lblColoresDesc";
            this.lblColoresDesc.Size = new System.Drawing.Size(37, 23);
            this.lblColoresDesc.TabIndex = 41;
            this.lblColoresDesc.Text = "aaa";
            // 
            // lblCalidadDesc
            // 
            this.lblCalidadDesc.AutoSize = true;
            this.lblCalidadDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalidadDesc.Location = new System.Drawing.Point(1183, 273);
            this.lblCalidadDesc.Name = "lblCalidadDesc";
            this.lblCalidadDesc.Size = new System.Drawing.Size(37, 23);
            this.lblCalidadDesc.TabIndex = 40;
            this.lblCalidadDesc.Text = "aaa";
            // 
            // lblExtraHeader
            // 
            this.lblExtraHeader.AutoSize = true;
            this.lblExtraHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExtraHeader.Location = new System.Drawing.Point(1057, 503);
            this.lblExtraHeader.Name = "lblExtraHeader";
            this.lblExtraHeader.Size = new System.Drawing.Size(52, 23);
            this.lblExtraHeader.TabIndex = 39;
            this.lblExtraHeader.Text = "Extra:";
            // 
            // lblSubtipoHeader
            // 
            this.lblSubtipoHeader.AutoSize = true;
            this.lblSubtipoHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtipoHeader.Location = new System.Drawing.Point(1057, 112);
            this.lblSubtipoHeader.Name = "lblSubtipoHeader";
            this.lblSubtipoHeader.Size = new System.Drawing.Size(73, 23);
            this.lblSubtipoHeader.TabIndex = 37;
            this.lblSubtipoHeader.Text = "Subtipo:";
            // 
            // lblTipoHeader
            // 
            this.lblTipoHeader.AutoSize = true;
            this.lblTipoHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoHeader.Location = new System.Drawing.Point(1057, 62);
            this.lblTipoHeader.Name = "lblTipoHeader";
            this.lblTipoHeader.Size = new System.Drawing.Size(47, 23);
            this.lblTipoHeader.TabIndex = 36;
            this.lblTipoHeader.Text = "Tipo:";
            // 
            // lblPrecioHistoricoHeader
            // 
            this.lblPrecioHistoricoHeader.AutoSize = true;
            this.lblPrecioHistoricoHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioHistoricoHeader.Location = new System.Drawing.Point(1057, 432);
            this.lblPrecioHistoricoHeader.Name = "lblPrecioHistoricoHeader";
            this.lblPrecioHistoricoHeader.Size = new System.Drawing.Size(79, 46);
            this.lblPrecioHistoricoHeader.TabIndex = 35;
            this.lblPrecioHistoricoHeader.Text = "PrecioUnitario \r\nhistórico:";
            // 
            // lblPrecioActualizadoHeader
            // 
            this.lblPrecioActualizadoHeader.AutoSize = true;
            this.lblPrecioActualizadoHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioActualizadoHeader.Location = new System.Drawing.Point(1057, 367);
            this.lblPrecioActualizadoHeader.Name = "lblPrecioActualizadoHeader";
            this.lblPrecioActualizadoHeader.Size = new System.Drawing.Size(101, 46);
            this.lblPrecioActualizadoHeader.TabIndex = 34;
            this.lblPrecioActualizadoHeader.Text = "PrecioUnitario\r\nactualizado:";
            // 
            // lblColoresHeader
            // 
            this.lblColoresHeader.AutoSize = true;
            this.lblColoresHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblColoresHeader.Location = new System.Drawing.Point(1057, 168);
            this.lblColoresHeader.Name = "lblColoresHeader";
            this.lblColoresHeader.Size = new System.Drawing.Size(71, 23);
            this.lblColoresHeader.TabIndex = 33;
            this.lblColoresHeader.Text = "Colores:";
            // 
            // lblProveedorHeader
            // 
            this.lblProveedorHeader.AutoSize = true;
            this.lblProveedorHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProveedorHeader.Location = new System.Drawing.Point(1057, 318);
            this.lblProveedorHeader.Name = "lblProveedorHeader";
            this.lblProveedorHeader.Size = new System.Drawing.Size(92, 23);
            this.lblProveedorHeader.TabIndex = 32;
            this.lblProveedorHeader.Text = "Proveedor:";
            // 
            // lblCalidadHeader
            // 
            this.lblCalidadHeader.AutoSize = true;
            this.lblCalidadHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalidadHeader.Location = new System.Drawing.Point(1057, 273);
            this.lblCalidadHeader.Name = "lblCalidadHeader";
            this.lblCalidadHeader.Size = new System.Drawing.Size(71, 23);
            this.lblCalidadHeader.TabIndex = 31;
            this.lblCalidadHeader.Text = "Calidad:";
            // 
            // btnFiltrarCancelar
            // 
            this.btnFiltrarCancelar.BackColor = System.Drawing.Color.White;
            this.btnFiltrarCancelar.BackgroundImage = global::UI_Winforms.Properties.Resources.lupacancelar;
            this.btnFiltrarCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFiltrarCancelar.Location = new System.Drawing.Point(985, 27);
            this.btnFiltrarCancelar.Name = "btnFiltrarCancelar";
            this.btnFiltrarCancelar.Size = new System.Drawing.Size(30, 30);
            this.btnFiltrarCancelar.TabIndex = 49;
            this.btnFiltrarCancelar.UseVisualStyleBackColor = false;
            this.btnFiltrarCancelar.Click += new System.EventHandler(this.btnFiltrarCancelar_Click);
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.BackColor = System.Drawing.Color.White;
            this.btnFiltrar.BackgroundImage = global::UI_Winforms.Properties.Resources.lupa2;
            this.btnFiltrar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFiltrar.Location = new System.Drawing.Point(661, 515);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(110, 110);
            this.btnFiltrar.TabIndex = 4;
            this.btnFiltrar.UseVisualStyleBackColor = false;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.BackColor = System.Drawing.Color.White;
            this.btnModificar.BackgroundImage = global::UI_Winforms.Properties.Resources.lapiz_negro1;
            this.btnModificar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnModificar.Location = new System.Drawing.Point(511, 515);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(110, 110);
            this.btnModificar.TabIndex = 3;
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnBaja
            // 
            this.btnBaja.BackColor = System.Drawing.Color.White;
            this.btnBaja.BackgroundImage = global::UI_Winforms.Properties.Resources.tacho_basura_negro1;
            this.btnBaja.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBaja.Location = new System.Drawing.Point(361, 515);
            this.btnBaja.Name = "btnBaja";
            this.btnBaja.Size = new System.Drawing.Size(110, 110);
            this.btnBaja.TabIndex = 2;
            this.btnBaja.UseVisualStyleBackColor = false;
            this.btnBaja.Click += new System.EventHandler(this.btnBaja_Click);
            // 
            // btnAlta
            // 
            this.btnAlta.BackColor = System.Drawing.Color.White;
            this.btnAlta.BackgroundImage = global::UI_Winforms.Properties.Resources.mas_blanco;
            this.btnAlta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAlta.Location = new System.Drawing.Point(211, 515);
            this.btnAlta.Name = "btnAlta";
            this.btnAlta.Size = new System.Drawing.Size(110, 110);
            this.btnAlta.TabIndex = 1;
            this.btnAlta.UseVisualStyleBackColor = false;
            this.btnAlta.Click += new System.EventHandler(this.btnAlta_Click);
            // 
            // frmMateriaPrimaGestionar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1527, 637);
            this.Controls.Add(this.btnFiltrarCancelar);
            this.Controls.Add(this.lblExtraDesc);
            this.Controls.Add(this.lblSubtipoDesc);
            this.Controls.Add(this.lblTipoDesc);
            this.Controls.Add(this.lblProveedorDesc);
            this.Controls.Add(this.lblPrecioHistoricoDesc);
            this.Controls.Add(this.lblPrecioActualizadoDesc);
            this.Controls.Add(this.lblColoresDesc);
            this.Controls.Add(this.lblCalidadDesc);
            this.Controls.Add(this.lblExtraHeader);
            this.Controls.Add(this.lblSubtipoHeader);
            this.Controls.Add(this.lblTipoHeader);
            this.Controls.Add(this.lblPrecioHistoricoHeader);
            this.Controls.Add(this.lblPrecioActualizadoHeader);
            this.Controls.Add(this.lblColoresHeader);
            this.Controls.Add(this.lblProveedorHeader);
            this.Controls.Add(this.lblCalidadHeader);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnFiltrar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnBaja);
            this.Controls.Add(this.btnAlta);
            this.Controls.Add(this.dgvMP);
            this.Name = "frmMateriaPrimaGestionar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de materias primas";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMateriaPrimaGestionar_FormClosing);
            this.Load += new System.EventHandler(this.frmMateriaPrimaGestionar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMP)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMP;
        private System.Windows.Forms.Button btnAlta;
        private System.Windows.Forms.Button btnBaja;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblExtraDesc;
        private System.Windows.Forms.Label lblSubtipoDesc;
        private System.Windows.Forms.Label lblTipoDesc;
        private System.Windows.Forms.Label lblProveedorDesc;
        private System.Windows.Forms.Label lblPrecioHistoricoDesc;
        private System.Windows.Forms.Label lblPrecioActualizadoDesc;
        private System.Windows.Forms.Label lblColoresDesc;
        private System.Windows.Forms.Label lblCalidadDesc;
        private System.Windows.Forms.Label lblExtraHeader;
        private System.Windows.Forms.Label lblSubtipoHeader;
        private System.Windows.Forms.Label lblTipoHeader;
        private System.Windows.Forms.Label lblPrecioHistoricoHeader;
        private System.Windows.Forms.Label lblPrecioActualizadoHeader;
        private System.Windows.Forms.Label lblColoresHeader;
        private System.Windows.Forms.Label lblProveedorHeader;
        private System.Windows.Forms.Label lblCalidadHeader;
        private System.Windows.Forms.Button btnFiltrarCancelar;
    }
}