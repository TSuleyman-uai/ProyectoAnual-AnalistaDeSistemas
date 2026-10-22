using BLL.Services;
using Domain;
using Domain.Enums;
using Services.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UI_Winforms.Domain.Interfaces;

namespace UI_Winforms
{
    public partial class frmProductoFinalGestionar : Form, IFormObserver
    {
        #region FormUnico
        private static frmProductoFinalGestionar _instance = null;

        public static frmProductoFinalGestionar Ventana()
        {
            if (_instance == null)
            {
                _instance = new frmProductoFinalGestionar();
            }

            return _instance;
        }

        // Recordar cambiar el valor de _instance a null cuando el form se cierra (evento FormClosing).
        #endregion

        private BindingList<ProductoFinal> pfs = new BindingList<ProductoFinal>();

        public frmProductoFinalGestionar()
        {
            InitializeComponent();
        }

        private void frmProductoFinalGestionar_Load(object sender, EventArgs e)
        {
            List<ProductoFinal> pfListNula = null;
            IngresarTabla(pfListNula);
            LimpiarLbls();
            Update();
        }

        private void LimpiarLbls()
        {
            try
            {
                foreach (var lbl in this.Controls.OfType<Label>().ToList().Where(x => x.Text == "aaa"))
                {
                    lbl.Text = "";
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public void Update(Form form)
        {
            try
            {
                foreach (var label in this.Controls.OfType<Label>().ToList().Where(x => x.Name.Contains("Desc") == false))
                {
                    label.Text = label.Text.Traducir();
                }
                foreach (var btn in this.Controls.OfType<Button>().ToList())
                {
                    btn.Text = btn.Text.Traducir();
                }
                this.Text = this.Text.Traducir();

                //CargarTabla(); --> Esto lo voy a utilizar con los INSERT,DELETE y UPDATE. Al accionar cualquiera de estas tres funciones, llamarán al Update para que actualicen la tabla con las nuevas modificaciones.
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void frmProductoFinalGestionar_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                IFormSubject form = new frmPrincipal();
                form.Detach(this);

                _instance = null;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {
            try
            {
                frmProductoFinalIngresar productoFinalIngresar = frmProductoFinalIngresar.Ventana();
                frmPrincipal prin = new frmPrincipal();
                productoFinalIngresar.MdiParent = this.ParentForm;
                this.Hide();
                prin.Width = (int)Math.Round(productoFinalIngresar.Width * 1.03f);
                prin.Height = (int)Math.Round(productoFinalIngresar.Height * 1.2f);
                productoFinalIngresar.Show();
                productoFinalIngresar.Location = new Point(0, 0);
                prin.frmPrincipal_ResizeEnd(sender, e);

                prin.Attach(productoFinalIngresar);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        internal void IngresarTabla(List<ProductoFinal> pfList)
        {
            try
            {
                if (pfList == null || pfList.Count() == 0)
                {
                    CargarTabla(ProductoFinalService.Current.GetAll());
                    btnFiltrarCancelar.Visible = false;
                }
                else if (pfList != null || pfList.Count() > 0)
                {
                    CargarTabla(pfList);
                    btnFiltrarCancelar.Visible = true;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void CargarTabla(List<ProductoFinal> pfList)
        {
            try
            {
                //List<ProductoFinal> pfList = ProductoFinalService.Current.GetAll();
                for (int t = 0; t < pfList.Count; t++)
                {
                    if (pfList[t].Extra == null || String.IsNullOrWhiteSpace(pfList[t].Extra.ToString()) || pfList[t].Extra == "Null")
                    {
                        pfList[t].Extra = "Sin descripción.";
                    }
                }

                BindingList<ProductoFinal> bindingpfList = new BindingList<ProductoFinal>(pfList);
                BindingSource dgvPFsource = new BindingSource(bindingpfList, null);

                // A la variable global "pfs" le asigno la lista a la cual esta bindeada el dgv.
                pfs = bindingpfList;

                if (!dgvPF.Columns.Contains("dgvColumnaColores"))
                {
                    DataGridViewComboBoxColumn colores = new DataGridViewComboBoxColumn();
                    colores.Name = "dgvColumnaColores";
                    colores.HeaderText = "Colores";
                    colores.DataPropertyName = "dgvColumnaColores";
                    colores.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
                    colores.Width = 100;

                    dgvPF.Columns.Add(colores);
                }
                if (!dgvPF.Columns.Contains("dgvColumnaMaterialUsado"))
                {
                    DataGridViewComboBoxColumn materialusado = new DataGridViewComboBoxColumn();
                    materialusado.Name = "dgvColumnaMaterialUsado";
                    materialusado.HeaderText = "Material utilizado";
                    materialusado.DataPropertyName = "dgvColumnaMaterialUsado";
                    materialusado.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
                    materialusado.Width = 250;

                    dgvPF.Columns.Add(materialusado);
                }
                if (!dgvPF.Columns.Contains("dgvColumnaMedidas"))
                {
                    DataGridViewComboBoxColumn medidas = new DataGridViewComboBoxColumn();
                    medidas.Name = "dgvColumnaMedidas";
                    medidas.HeaderText = "Medidas";
                    medidas.DataPropertyName = "dgvColumnaMedidas";
                    medidas.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
                    medidas.Width = 250;

                    dgvPF.Columns.Add(medidas);
                }

                dgvPF.DataSource = dgvPFsource;

                dgvPF.Columns["Extra"].Width = 200;
                dgvPF.Columns["Nombre"].Width = 130;

                #region No sé por qué no me deja cargar las columnas Colores, Material usado y Medidas en este método...
                //for (int i = 0; i < dgvPF.Rows.Count; i++)
                //{
                //    var coloresCell = (DataGridViewComboBoxCell)dgvPF.Rows[i].Cells["dgvColumnaColores"];

                //    //coloresCell.DataSource = bindingpfList[i].Color;
                //    //coloresCell.Value = "n";
                //    //coloresCell.Items.Add(bindingpfList[i].Color);
                //    //colores.DataSource = bindingpfList[i].Color;
                //    //coloresCell.DataSource = bindingpfList[i].Color;
                //    pfs[i].Color.ForEach(x => coloresCell.Items.Add(x));

                //    var materialesCell = (DataGridViewComboBoxCell)dgvPF.Rows[i].Cells["dgvColumnaMaterialUsado"];

                //    //materialesCell.DataSource = bindingpfList[i].MaterialUsado;
                //    //materialesCell.Value = "n";
                //    materialesCell.DisplayMember = "CantidadMP";
                //    //materialesCell.Items.Add(bindingpfList[i].MaterialUsado);
                //    //materialusado.DataSource = bindingpfList[i].MaterialUsado;
                //    //materialesCell.DataSource = bindingpfList[i].MaterialUsado;
                //    pfs[i].MaterialUsado.ForEach(x => materialesCell.Items.Add(x));


                //    DataGridViewComboBoxCell medidasCell = (DataGridViewComboBoxCell)dgvPF.Rows[i].Cells["dgvColumnaMedidas"];

                //    //medidasCell.DataSource = bindingpfList[i].Medidas;
                //    medidasCell.DisplayMember = "Descripcion";
                //    //medidasCell.Items.Add(bindingpfList[i].Medidas);
                //    //medidas.DataSource = bindingpfList[i].Medidas;
                //    //medidasCell.DataSource = bindingpfList[i].Medidas;
                //    //medidasCell.Value = "n";
                //    pfs[i].Medidas.ForEach(x => medidasCell.Items.Add(x));
                //}
                #endregion

                OcultarColumnas();
                OrdenarColumnas();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void OrdenarColumnas()
        {
            try
            {
                dgvPF.Columns["Codigo"].DisplayIndex = 0;
                dgvPF.Columns["Tipo"].DisplayIndex = 1;
                dgvPF.Columns["Subtipo"].DisplayIndex = 2;
                dgvPF.Columns["Nombre"].DisplayIndex = 3;
                dgvPF.Columns["dgvColumnaColores"].DisplayIndex = 4;
                dgvPF.Columns["PrecioUnitario"].DisplayIndex = 5;
                dgvPF.Columns["dgvColumnaMedidas"].DisplayIndex = 6;
                dgvPF.Columns["dgvColumnaMaterialUsado"].DisplayIndex = 7;
                dgvPF.Columns["Extra"].DisplayIndex = 8;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void OcultarColumnas()
        {
            try
            {
                dgvPF.Columns["IdProductoFinal"].Visible = false;
                dgvPF.Columns["Costo"].Visible = false;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void dgvPF_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;
                DataGridViewColumn columna = dgvPF.Columns[e.ColumnIndex];

                if (columna.Name.Equals("Tipo") == true)
                {
                    ProductoFinalTipo tipo = e.Value as ProductoFinalTipo;
                    if (tipo != null)
                        e.Value = tipo.Descripcion;
                }
                else if (columna.Name.Equals("Subtipo") == true)
                {
                    ProductoFinalSubtipo subtipo = e.Value as ProductoFinalSubtipo;
                    if (subtipo != null)
                        e.Value = subtipo.Descripcion;
                }

                if (!columna.Name.Equals("dgvColumnaMaterialUsado") && !columna.Name.Equals("dgvColumnaColores") && !columna.Name.Equals("dgvColumnaMedidas"))
                {
                    columna.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void dgvPF_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dgvPF.Rows.Count; i++)
                {

                    var coloresCell = (DataGridViewComboBoxCell)dgvPF.Rows[i].Cells["dgvColumnaColores"];
                    if (coloresCell.Items.Count <= 0)
                    {
                        //pfs[i].Color.ForEach(x => coloresCell.Items.Add(x));
                    }

                    var materialesCell = (DataGridViewComboBoxCell)dgvPF.Rows[i].Cells["dgvColumnaMaterialUsado"];
                    if (materialesCell.Items.Count <= 0)
                    {
                        //pfs[i].MaterialUsado.ForEach(x => materialesCell.Items.Add(x.MateriaPrima.Subtipo.MPTipo.Descripcion + " " + x.MateriaPrima.Subtipo.Descripcion + " - " + x.MateriaPrima.Color.Aggregate((k, j) => k + ", " + j) + " - " + x.CantidadMP.ToString() + " " + x.MateriaPrima.UnidadMedida.ToString()));
                    }

                    var medidasCell = (DataGridViewComboBoxCell)dgvPF.Rows[i].Cells["dgvColumnaMedidas"];
                    if (medidasCell.Items.Count <= 0)
                    {
                        pfs[i].Medidas.ForEach(x => medidasCell.Items.Add(x.Subtipo.MedidaTipo.Descripcion + "-" + x.Subtipo.Descripcion + " -- " + '"' + x.Descripcion + '"' + " " + x.Numero.ToString() + " " + x.Unidad));
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        private void dgvPF_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                var coloresCell = (DataGridViewComboBoxCell)dgvPF.Rows[e.RowIndex].Cells["dgvColumnaColores"];
                object[] arrayColores = new object[coloresCell.Items.Count];
                coloresCell.Items.CopyTo(arrayColores, 0);

                var materialesCell = (DataGridViewComboBoxCell)dgvPF.Rows[e.RowIndex].Cells["dgvColumnaMaterialUsado"];
                object[] arrayMateriales = new object[materialesCell.Items.Count];
                materialesCell.Items.CopyTo(arrayMateriales, 0);

                var medidasCell = (DataGridViewComboBoxCell)dgvPF.Rows[e.RowIndex].Cells["dgvColumnaMedidas"];
                object[] arrayMedidas = new object[medidasCell.Items.Count];
                medidasCell.Items.CopyTo(arrayMedidas, 0);

                lblCodigoDesc.Text = dgvPF.Rows[e.RowIndex].Cells["Codigo"].FormattedValue.ToString();
                lblTipoDesc.Text = dgvPF.Rows[e.RowIndex].Cells["Tipo"].FormattedValue.ToString();
                lblSubtipoDesc.Text = dgvPF.Rows[e.RowIndex].Cells["Subtipo"].FormattedValue.ToString();
                lblNombreDesc.Text = dgvPF.Rows[e.RowIndex].Cells["Nombre"].FormattedValue.ToString();
                lblColoresDesc.Text = string.Join(Environment.NewLine, arrayColores);
                lblPrecioDesc.Text = "$" + dgvPF.Rows[e.RowIndex].Cells["PrecioUnitario"].FormattedValue.ToString();
                lblMedidasDesc.Text = string.Join(Environment.NewLine, arrayMedidas);
                lblMaterialDesc.Text = string.Join(Environment.NewLine, arrayMateriales);
                lblExtraDesc.Text = dgvPF.Rows[e.RowIndex].Cells["Extra"].FormattedValue.ToString();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                frmProductoFinalFiltrar productoFinalFiltrar = frmProductoFinalFiltrar.Ventana();
                frmPrincipal prin = new frmPrincipal();
                productoFinalFiltrar.MdiParent = this.ParentForm;
                this.Hide();
                prin.Width = (int)Math.Round(productoFinalFiltrar.Width * 1.03f);
                prin.Height = (int)Math.Round(productoFinalFiltrar.Height * 1.2f);
                productoFinalFiltrar.Show();
                productoFinalFiltrar.Location = new Point(0, 0);
                prin.frmPrincipal_ResizeEnd(sender, e);

                prin.Attach(productoFinalFiltrar);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btnFiltrarCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                List<ProductoFinal> pfListNula = null;
                IngresarTabla(pfListNula);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvPF.SelectedRows.Count == 1)
                {
                    string baja = "Se va a eliminar el siguiente producto final:".Traducir();
                    string codigo = "Código:".Traducir();
                    string tipomp = "Tipo:".Traducir();
                    string subtipo = "Subtipo:".Traducir();
                    string nombre = "Nombre:".Traducir();
                    string color = "Color/es:".Traducir();
                    string mpsutilizadas = "Materias primas utilizadas:".Traducir();
                    string precio = "PrecioUnitario:".Traducir();
                    string medidas = "Medidas utilizadas:".Traducir();
                    string extra = "Info extra:".Traducir();
                    string preguntafinal = "¿Es correcto esto?".Traducir();

                    DialogResult confirmacion = MessageBox.Show($"{baja}\n\n" +
                            $"{codigo} {lblCodigoDesc.Text}\n" +
                            $"{tipomp} {lblTipoDesc.Text}\n" +
                            $"{subtipo} {lblSubtipoDesc.Text}\n" +
                            $"{color} {lblColoresDesc.Text}\n" +
                            $"{mpsutilizadas} {lblMaterialDesc.Text}\n" +
                            $"{precio} {lblPrecioDesc.Text}\n" +
                            $"{medidas} {lblMedidasDesc.Text}\n" +
                            $"{extra} {lblExtraDesc.Text}\n \n" +
                            $"{preguntafinal}", "Confirmación".Traducir(), MessageBoxButtons.YesNo);

                    if (confirmacion == DialogResult.Yes)
                    {
                        string idpf = dgvPF.SelectedRows[0].Cells["IdProductoFinal"].Value.ToString();
                        ProductoFinalService.Current.Disable(Guid.Parse(idpf));
                        //Excepcion NoSeEncuentraProductoFinalException (igual, no sé cómo puede pasar eso en este caso)
                        IngresarTabla(new List<ProductoFinal>());

                        
                        MessageBox.Show("La baja del producto final fue exitosa.".Traducir());
                    }



                }
                else
                {
                    MessageBox.Show("Para eliminar el producto final, primero debe seleccionar la fila correspondiente.".Traducir(), "AVISO".Traducir());
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvPF.SelectedRows.Count == 1)
                {
                    frmProductoFinalIngresar productoFinalIngresar = frmProductoFinalIngresar.Ventana();
                    frmPrincipal prin = new frmPrincipal();
                    productoFinalIngresar.MdiParent = this.ParentForm;
                    this.Hide();
                    prin.Width = (int)Math.Round(productoFinalIngresar.Width * 1.03f);
                    prin.Height = (int)Math.Round(productoFinalIngresar.Height * 1.2f);
                    productoFinalIngresar.Show();
                    prin.frmPrincipal_ResizeEnd(sender, e);
                    productoFinalIngresar.Location = new Point(0, 0);

                    prin.Attach(productoFinalIngresar);

                    string idpf = dgvPF.SelectedRows[0].Cells["IdProductoFinal"].Value.ToString();
                    productoFinalIngresar.RellenarInfo(Guid.Parse(idpf));
                }
                else
                {
                    MessageBox.Show("Para actualizar el producto final, primero debe seleccionar la fila correspondiente.".Traducir(), "AVISO".Traducir());
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
