namespace UI_Winforms
{
    partial class frmMedidaGestionar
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
            this.lblSubtipoDesc = new System.Windows.Forms.Label();
            this.lblTipoDesc = new System.Windows.Forms.Label();
            this.lblUnidadDesc = new System.Windows.Forms.Label();
            this.lblNumeroDesc = new System.Windows.Forms.Label();
            this.lblDescripcionDesc = new System.Windows.Forms.Label();
            this.lblSubtipoHeader = new System.Windows.Forms.Label();
            this.lblTipoHeader = new System.Windows.Forms.Label();
            this.lblNumeroHeader = new System.Windows.Forms.Label();
            this.lblUnidadHeader = new System.Windows.Forms.Label();
            this.lblDescripcionHeader = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvMedida = new System.Windows.Forms.DataGridView();
            this.btnFiltrarCancelar = new System.Windows.Forms.Button();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnBaja = new System.Windows.Forms.Button();
            this.btnAlta = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedida)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSubtipoDesc
            // 
            this.lblSubtipoDesc.AutoSize = true;
            this.lblSubtipoDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtipoDesc.Location = new System.Drawing.Point(915, 197);
            this.lblSubtipoDesc.Name = "lblSubtipoDesc";
            this.lblSubtipoDesc.Size = new System.Drawing.Size(37, 23);
            this.lblSubtipoDesc.TabIndex = 70;
            this.lblSubtipoDesc.Text = "aaa";
            // 
            // lblTipoDesc
            // 
            this.lblTipoDesc.AutoSize = true;
            this.lblTipoDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoDesc.Location = new System.Drawing.Point(915, 147);
            this.lblTipoDesc.Name = "lblTipoDesc";
            this.lblTipoDesc.Size = new System.Drawing.Size(37, 23);
            this.lblTipoDesc.TabIndex = 69;
            this.lblTipoDesc.Text = "aaa";
            // 
            // lblUnidadDesc
            // 
            this.lblUnidadDesc.AutoSize = true;
            this.lblUnidadDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnidadDesc.Location = new System.Drawing.Point(915, 296);
            this.lblUnidadDesc.Name = "lblUnidadDesc";
            this.lblUnidadDesc.Size = new System.Drawing.Size(37, 23);
            this.lblUnidadDesc.TabIndex = 68;
            this.lblUnidadDesc.Text = "aaa";
            // 
            // lblNumeroDesc
            // 
            this.lblNumeroDesc.AutoSize = true;
            this.lblNumeroDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroDesc.Location = new System.Drawing.Point(915, 346);
            this.lblNumeroDesc.Name = "lblNumeroDesc";
            this.lblNumeroDesc.Size = new System.Drawing.Size(37, 23);
            this.lblNumeroDesc.TabIndex = 66;
            this.lblNumeroDesc.Text = "aaa";
            // 
            // lblDescripcionDesc
            // 
            this.lblDescripcionDesc.AutoSize = true;
            this.lblDescripcionDesc.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcionDesc.Location = new System.Drawing.Point(915, 247);
            this.lblDescripcionDesc.Name = "lblDescripcionDesc";
            this.lblDescripcionDesc.Size = new System.Drawing.Size(37, 23);
            this.lblDescripcionDesc.TabIndex = 64;
            this.lblDescripcionDesc.Text = "aaa";
            // 
            // lblSubtipoHeader
            // 
            this.lblSubtipoHeader.AutoSize = true;
            this.lblSubtipoHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtipoHeader.Location = new System.Drawing.Point(789, 197);
            this.lblSubtipoHeader.Name = "lblSubtipoHeader";
            this.lblSubtipoHeader.Size = new System.Drawing.Size(73, 23);
            this.lblSubtipoHeader.TabIndex = 62;
            this.lblSubtipoHeader.Text = "Subtipo:";
            // 
            // lblTipoHeader
            // 
            this.lblTipoHeader.AutoSize = true;
            this.lblTipoHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoHeader.Location = new System.Drawing.Point(789, 147);
            this.lblTipoHeader.Name = "lblTipoHeader";
            this.lblTipoHeader.Size = new System.Drawing.Size(47, 23);
            this.lblTipoHeader.TabIndex = 61;
            this.lblTipoHeader.Text = "Tipo:";
            // 
            // lblNumeroHeader
            // 
            this.lblNumeroHeader.AutoSize = true;
            this.lblNumeroHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroHeader.Location = new System.Drawing.Point(789, 346);
            this.lblNumeroHeader.Name = "lblNumeroHeader";
            this.lblNumeroHeader.Size = new System.Drawing.Size(77, 23);
            this.lblNumeroHeader.TabIndex = 59;
            this.lblNumeroHeader.Text = "Número:";
            // 
            // lblUnidadHeader
            // 
            this.lblUnidadHeader.AutoSize = true;
            this.lblUnidadHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnidadHeader.Location = new System.Drawing.Point(789, 296);
            this.lblUnidadHeader.Name = "lblUnidadHeader";
            this.lblUnidadHeader.Size = new System.Drawing.Size(69, 23);
            this.lblUnidadHeader.TabIndex = 57;
            this.lblUnidadHeader.Text = "Unidad:";
            // 
            // lblDescripcionHeader
            // 
            this.lblDescripcionHeader.AutoSize = true;
            this.lblDescripcionHeader.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcionHeader.Location = new System.Drawing.Point(789, 247);
            this.lblDescripcionHeader.Name = "lblDescripcionHeader";
            this.lblDescripcionHeader.Size = new System.Drawing.Size(102, 23);
            this.lblDescripcionHeader.TabIndex = 56;
            this.lblDescripcionHeader.Text = "Descripción:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(273, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(189, 50);
            this.label1.TabIndex = 55;
            this.label1.Text = "MEDIDAS";
            // 
            // dgvMedida
            // 
            this.dgvMedida.AllowUserToAddRows = false;
            this.dgvMedida.AllowUserToDeleteRows = false;
            this.dgvMedida.AllowUserToResizeColumns = false;
            this.dgvMedida.AllowUserToResizeRows = false;
            this.dgvMedida.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedida.Location = new System.Drawing.Point(12, 60);
            this.dgvMedida.Name = "dgvMedida";
            this.dgvMedida.ShowEditingIcon = false;
            this.dgvMedida.Size = new System.Drawing.Size(762, 448);
            this.dgvMedida.TabIndex = 50;
            this.dgvMedida.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvMedida_CellFormatting);
            this.dgvMedida.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvMedida_RowHeaderMouseClick);
            // 
            // btnFiltrarCancelar
            // 
            this.btnFiltrarCancelar.BackColor = System.Drawing.Color.White;
            this.btnFiltrarCancelar.BackgroundImage = global::UI_Winforms.Properties.Resources.lupacancelar;
            this.btnFiltrarCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFiltrarCancelar.Location = new System.Drawing.Point(744, 24);
            this.btnFiltrarCancelar.Name = "btnFiltrarCancelar";
            this.btnFiltrarCancelar.Size = new System.Drawing.Size(30, 30);
            this.btnFiltrarCancelar.TabIndex = 72;
            this.btnFiltrarCancelar.UseVisualStyleBackColor = false;
            this.btnFiltrarCancelar.Click += new System.EventHandler(this.btnFiltrarCancelar_Click);
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.BackColor = System.Drawing.Color.White;
            this.btnFiltrar.BackgroundImage = global::UI_Winforms.Properties.Resources.lupa2;
            this.btnFiltrar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFiltrar.Location = new System.Drawing.Point(549, 514);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(110, 110);
            this.btnFiltrar.TabIndex = 54;
            this.btnFiltrar.UseVisualStyleBackColor = false;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.BackColor = System.Drawing.Color.White;
            this.btnModificar.BackgroundImage = global::UI_Winforms.Properties.Resources.lapiz_negro1;
            this.btnModificar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnModificar.Location = new System.Drawing.Point(399, 514);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(110, 110);
            this.btnModificar.TabIndex = 53;
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnBaja
            // 
            this.btnBaja.BackColor = System.Drawing.Color.White;
            this.btnBaja.BackgroundImage = global::UI_Winforms.Properties.Resources.tacho_basura_negro1;
            this.btnBaja.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBaja.Location = new System.Drawing.Point(249, 514);
            this.btnBaja.Name = "btnBaja";
            this.btnBaja.Size = new System.Drawing.Size(110, 110);
            this.btnBaja.TabIndex = 52;
            this.btnBaja.UseVisualStyleBackColor = false;
            this.btnBaja.Click += new System.EventHandler(this.btnBaja_Click);
            // 
            // btnAlta
            // 
            this.btnAlta.BackColor = System.Drawing.Color.White;
            this.btnAlta.BackgroundImage = global::UI_Winforms.Properties.Resources.mas_blanco;
            this.btnAlta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAlta.Location = new System.Drawing.Point(99, 514);
            this.btnAlta.Name = "btnAlta";
            this.btnAlta.Size = new System.Drawing.Size(110, 110);
            this.btnAlta.TabIndex = 51;
            this.btnAlta.UseVisualStyleBackColor = false;
            this.btnAlta.Click += new System.EventHandler(this.btnAlta_Click);
            // 
            // frmMedidaGestionar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 639);
            this.Controls.Add(this.btnFiltrarCancelar);
            this.Controls.Add(this.lblSubtipoDesc);
            this.Controls.Add(this.lblTipoDesc);
            this.Controls.Add(this.lblUnidadDesc);
            this.Controls.Add(this.lblNumeroDesc);
            this.Controls.Add(this.lblDescripcionDesc);
            this.Controls.Add(this.lblSubtipoHeader);
            this.Controls.Add(this.lblTipoHeader);
            this.Controls.Add(this.lblNumeroHeader);
            this.Controls.Add(this.lblUnidadHeader);
            this.Controls.Add(this.lblDescripcionHeader);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnFiltrar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnBaja);
            this.Controls.Add(this.btnAlta);
            this.Controls.Add(this.dgvMedida);
            this.Name = "frmMedidaGestionar";
            this.Text = "Gestión de medidas";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMedidaGestionar_FormClosing);
            this.Load += new System.EventHandler(this.frmMedidaGestionar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedida)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnFiltrarCancelar;
        private System.Windows.Forms.Label lblSubtipoDesc;
        private System.Windows.Forms.Label lblTipoDesc;
        private System.Windows.Forms.Label lblUnidadDesc;
        private System.Windows.Forms.Label lblNumeroDesc;
        private System.Windows.Forms.Label lblDescripcionDesc;
        private System.Windows.Forms.Label lblSubtipoHeader;
        private System.Windows.Forms.Label lblTipoHeader;
        private System.Windows.Forms.Label lblNumeroHeader;
        private System.Windows.Forms.Label lblUnidadHeader;
        private System.Windows.Forms.Label lblDescripcionHeader;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnBaja;
        private System.Windows.Forms.Button btnAlta;
        private System.Windows.Forms.DataGridView dgvMedida;
    }
}