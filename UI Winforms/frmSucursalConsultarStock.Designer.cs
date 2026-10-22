namespace UI_Winforms
{
    partial class frmSucursalConsultarStock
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
            this.cmbSucursal = new System.Windows.Forms.ComboBox();
            this.dgvVerde = new System.Windows.Forms.DataGridView();
            this.dgvAmarillo = new System.Windows.Forms.DataGridView();
            this.dgvRojo = new System.Windows.Forms.DataGridView();
            this.rbtnMateriaPrima = new System.Windows.Forms.RadioButton();
            this.rbtnProductoFinal = new System.Windows.Forms.RadioButton();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.gpbEntidad = new System.Windows.Forms.GroupBox();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVerde)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAmarillo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRojo)).BeginInit();
            this.gpbEntidad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(335, 98);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(305, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "¿Cuál sucursal desea consultar su stock?";
            // 
            // cmbSucursal
            // 
            this.cmbSucursal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSucursal.FormattingEnabled = true;
            this.cmbSucursal.Location = new System.Drawing.Point(646, 97);
            this.cmbSucursal.Name = "cmbSucursal";
            this.cmbSucursal.Size = new System.Drawing.Size(121, 21);
            this.cmbSucursal.TabIndex = 1;
            this.cmbSucursal.SelectedIndexChanged += new System.EventHandler(this.cmbSucursal_SelectedIndexChanged);
            // 
            // dgvVerde
            // 
            this.dgvVerde.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(255)))), ((int)(((byte)(221)))));
            this.dgvVerde.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVerde.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.dgvVerde.Location = new System.Drawing.Point(12, 175);
            this.dgvVerde.Name = "dgvVerde";
            this.dgvVerde.Size = new System.Drawing.Size(338, 291);
            this.dgvVerde.TabIndex = 2;
            this.dgvVerde.Visible = false;
            // 
            // dgvAmarillo
            // 
            this.dgvAmarillo.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(209)))));
            this.dgvAmarillo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAmarillo.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.dgvAmarillo.Location = new System.Drawing.Point(404, 175);
            this.dgvAmarillo.Name = "dgvAmarillo";
            this.dgvAmarillo.Size = new System.Drawing.Size(338, 291);
            this.dgvAmarillo.TabIndex = 3;
            this.dgvAmarillo.Visible = false;
            // 
            // dgvRojo
            // 
            this.dgvRojo.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.dgvRojo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRojo.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.dgvRojo.Location = new System.Drawing.Point(801, 175);
            this.dgvRojo.Name = "dgvRojo";
            this.dgvRojo.Size = new System.Drawing.Size(338, 291);
            this.dgvRojo.TabIndex = 4;
            this.dgvRojo.Visible = false;
            // 
            // rbtnMateriaPrima
            // 
            this.rbtnMateriaPrima.AutoSize = true;
            this.rbtnMateriaPrima.Font = new System.Drawing.Font("Century", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnMateriaPrima.Location = new System.Drawing.Point(6, 20);
            this.rbtnMateriaPrima.Name = "rbtnMateriaPrima";
            this.rbtnMateriaPrima.Size = new System.Drawing.Size(134, 24);
            this.rbtnMateriaPrima.TabIndex = 5;
            this.rbtnMateriaPrima.TabStop = true;
            this.rbtnMateriaPrima.Text = "Materia prima";
            this.rbtnMateriaPrima.UseVisualStyleBackColor = true;
            this.rbtnMateriaPrima.CheckedChanged += new System.EventHandler(this.rbtnMateriaPrima_CheckedChanged);
            // 
            // rbtnProductoFinal
            // 
            this.rbtnProductoFinal.AutoSize = true;
            this.rbtnProductoFinal.Font = new System.Drawing.Font("Century", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnProductoFinal.Location = new System.Drawing.Point(6, 61);
            this.rbtnProductoFinal.Name = "rbtnProductoFinal";
            this.rbtnProductoFinal.Size = new System.Drawing.Size(131, 24);
            this.rbtnProductoFinal.TabIndex = 6;
            this.rbtnProductoFinal.TabStop = true;
            this.rbtnProductoFinal.Text = "Producto final";
            this.rbtnProductoFinal.UseVisualStyleBackColor = true;
            this.rbtnProductoFinal.CheckedChanged += new System.EventHandler(this.rbtnProductoFinal_CheckedChanged);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(462, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(231, 31);
            this.lblTitulo.TabIndex = 7;
            this.lblTitulo.Text = "Control de Stock";
            // 
            // gpbEntidad
            // 
            this.gpbEntidad.Controls.Add(this.rbtnProductoFinal);
            this.gpbEntidad.Controls.Add(this.rbtnMateriaPrima);
            this.gpbEntidad.Font = new System.Drawing.Font("Century", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbEntidad.Location = new System.Drawing.Point(790, 60);
            this.gpbEntidad.Name = "gpbEntidad";
            this.gpbEntidad.Size = new System.Drawing.Size(145, 87);
            this.gpbEntidad.TabIndex = 8;
            this.gpbEntidad.TabStop = false;
            this.gpbEntidad.Text = "Seleccione una entidad:";
            // 
            // dgvProductos
            // 
            this.dgvProductos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductos.Location = new System.Drawing.Point(389, 175);
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.Size = new System.Drawing.Size(383, 291);
            this.dgvProductos.TabIndex = 9;
            this.dgvProductos.Visible = false;
            // 
            // frmSucursalConsultarStock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1151, 476);
            this.Controls.Add(this.gpbEntidad);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.dgvRojo);
            this.Controls.Add(this.dgvAmarillo);
            this.Controls.Add(this.dgvVerde);
            this.Controls.Add(this.cmbSucursal);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvProductos);
            this.Name = "frmSucursalConsultarStock";
            this.Text = "Consultar stock";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSucursalConsultarStock_FormClosing);
            this.Load += new System.EventHandler(this.frmSucursalConsultarStock_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVerde)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAmarillo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRojo)).EndInit();
            this.gpbEntidad.ResumeLayout(false);
            this.gpbEntidad.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbSucursal;
        private System.Windows.Forms.DataGridView dgvVerde;
        private System.Windows.Forms.DataGridView dgvAmarillo;
        private System.Windows.Forms.DataGridView dgvRojo;
        private System.Windows.Forms.RadioButton rbtnMateriaPrima;
        private System.Windows.Forms.RadioButton rbtnProductoFinal;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox gpbEntidad;
        private System.Windows.Forms.DataGridView dgvProductos;
    }
}