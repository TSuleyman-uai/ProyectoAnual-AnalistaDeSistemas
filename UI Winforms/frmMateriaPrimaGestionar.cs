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
using static Domain.MateriaPrima;

namespace UI_Winforms
{
    public partial class frmMateriaPrimaGestionar : Form, IFormObserver
    {

        #region FormUnico
        private static frmMateriaPrimaGestionar _instance = null;

        public static frmMateriaPrimaGestionar Ventana()
        {
            if (_instance == null)
            {
                _instance = new frmMateriaPrimaGestionar();
            }

            return _instance;
        }

        #endregion

        /// <value>La propiedad <c>mps</c> representa una copia de la fuente de datos que alimenta al DataGridView. Fue creado para cargar los colores del ComboBox ubicado en "dgvColumnaColores".</value>
        private BindingList<MateriaPrima> mps = new BindingList<MateriaPrima>();


        public frmMateriaPrimaGestionar()
        {
            InitializeComponent();
        }

        private void frmMateriaPrimaGestionar_Load(object sender, EventArgs e)
        {
            List<MateriaPrima> mpListNula = null;
            IngresarTabla(mpListNula);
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
            }
            catch (Exception ex)
            {

                throw;
            }

        }



        private void frmMateriaPrimaGestionar_FormClosing(object sender, FormClosingEventArgs e)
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
                frmMateriaPrimaIngresar materiaPrimaIngresar = frmMateriaPrimaIngresar.Ventana();
                frmPrincipal prin = new frmPrincipal();
                materiaPrimaIngresar.MdiParent = this.ParentForm;
                this.Hide();
                prin.Width = (int)Math.Round(materiaPrimaIngresar.Width * 1.03f);
                prin.Height = (int)Math.Round(materiaPrimaIngresar.Height * 1.2f);
                materiaPrimaIngresar.Show();
                prin.frmPrincipal_ResizeEnd(sender, e);
                materiaPrimaIngresar.Location = new Point(0, 0);

                prin.Attach(materiaPrimaIngresar);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        internal void IngresarTabla(List<MateriaPrima> mpList)
        {
            try
            {
                if (mpList == null || mpList.Count() == 0)
                {
                    CargarTabla(MateriaPrimaService.Current.GetAll());
                    btnFiltrarCancelar.Visible = false;
                }
                else if (mpList != null || mpList.Count() > 0)
                {
                    CargarTabla(mpList);
                    btnFiltrarCancelar.Visible = true;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void CargarTabla(List<MateriaPrima> mpList)
        {
            try
            {
                for (int t = 0; t < mpList.Count; t++)
                {
                    if (mpList[t].Extra == null || String.IsNullOrWhiteSpace(mpList[t].Extra.ToString()) || mpList[t].Extra == "Null")
                    {
                        mpList[t].Extra = "Sin descripción.";
                    }
                }

                BindingList<MateriaPrima> bindingpfList = new BindingList<MateriaPrima>(mpList);
                BindingSource dgvMPsource = new BindingSource(bindingpfList, null);

                // A la variable global "mps" le asigno la lista a la cual esta bindeada el dgv.
                mps = bindingpfList;

                if (!dgvMP.Columns.Contains("dgvColumnaColores"))
                {
                    DataGridViewComboBoxColumn colores = new DataGridViewComboBoxColumn();
                    colores.Name = "dgvColumnaColores";
                    colores.HeaderText = "Colores";
                    colores.DataPropertyName = "dgvColumnaColores";
                    colores.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
                    colores.Width = 100;

                    dgvMP.Columns.Add(colores);
                }

                dgvMP.DataSource = dgvMPsource;

                dgvMP.Columns["Extra"].Width = 200;
                dgvMP.Columns["ProveedorComprado"].Width = 200;

                #region No sé por qué no me deja cargar la columna Colores en este método...
                //for (int i = 0; i < dgvPF.Rows.Count; i++)
                //{
                //    var coloresCell = (DataGridViewComboBoxCell)dgvPF.Rows[i].Cells["dgvColumnaColores"];

                //    //coloresCell.DataSource = bindingpfList[i].Color;
                //    //coloresCell.Value = "n";
                //    //coloresCell.Items.Add(bindingpfList[i].Color);
                //    //colores.DataSource = bindingpfList[i].Color;
                //    //coloresCell.DataSource = bindingpfList[i].Color;
                //    mps[i].Color.ForEach(x => coloresCell.Items.Add(x));
                #endregion

                OcultarColumnas();
                OrdenarColumnas();

                //dgvMP.Refresh();
                //dgvMP.Update();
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
                dgvMP.Columns["Tipo"].DisplayIndex = 0;
                dgvMP.Columns["Subtipo"].DisplayIndex = 1;
                dgvMP.Columns["dgvColumnaColores"].DisplayIndex = 2;
                dgvMP.Columns["Calidad"].DisplayIndex = 3;
                dgvMP.Columns["ProveedorComprado"].DisplayIndex = 4;
                dgvMP.Columns["PrecioActual"].DisplayIndex = 5;
                dgvMP.Columns["PrecioHistorico"].DisplayIndex = 6;
                dgvMP.Columns["Extra"].DisplayIndex = 7;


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
                dgvMP.Columns["IdMateriaPrima"].Visible = false;
                dgvMP.Columns["UnidadMedida"].Visible = false;
                dgvMP.Columns["StockRecomendado"].Visible = false;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void dgvMP_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;
                DataGridViewColumn columna = dgvMP.Columns[e.ColumnIndex];
                switch (columna.Name)
                {
                    case "Tipo":
                        {
                            MateriaPrimaTipo tipo = e.Value as MateriaPrimaTipo;
                            if (tipo != null)
                                e.Value = tipo.Descripcion;
                            break;
                        }
                    case "Subtipo":
                        {
                            MateriaPrimaSubtipo subtipo = e.Value as MateriaPrimaSubtipo;
                            if (subtipo != null)
                                e.Value = subtipo.Descripcion;
                            break;
                        }
                    case "ProveedorComprado":
                        {
                            Proveedor prov = e.Value as Proveedor;
                            if (prov != null)
                            {
                                if (prov.RazonSocial == null || prov.RazonSocial == "")
                                {
                                    e.Value = prov.Nombre + " " + prov.Apellido;
                                }
                                else
                                {
                                    e.Value = prov.RazonSocial + " - " + prov.Nombre + " " + prov.Apellido;
                                }
                            }
                            break;
                        }
                    case "Calidad":
                        {
                            MateriaPrimaCalidad calidad = e.Value as MateriaPrimaCalidad;
                            if (calidad != null)
                                e.Value = calidad.Descripcion;
                            break;
                        }
                    default:
                        break;
                }

                if (!columna.Name.Equals("dgvColumnaColores"))
                {
                    columna.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void dgvMP_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dgvMP.Rows.Count; i++)
                {

                    var coloresCell = (DataGridViewComboBoxCell)dgvMP.Rows[i].Cells["dgvColumnaColores"];
                    if (coloresCell.Items.Count <= 0)
                    {
                        //mps[i].Color.ForEach(x => coloresCell.Items.Add(x));
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void dgvMP_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                var coloresCell = (DataGridViewComboBoxCell)dgvMP.Rows[e.RowIndex].Cells["dgvColumnaColores"];
                object[] arrayColores = new object[coloresCell.Items.Count];
                coloresCell.Items.CopyTo(arrayColores, 0);

                lblTipoDesc.Text = dgvMP.Rows[e.RowIndex].Cells["Tipo"].FormattedValue.ToString();
                lblSubtipoDesc.Text = dgvMP.Rows[e.RowIndex].Cells["Subtipo"].FormattedValue.ToString();
                lblColoresDesc.Text = string.Join(Environment.NewLine, arrayColores);
                lblCalidadDesc.Text = dgvMP.Rows[e.RowIndex].Cells["Calidad"].FormattedValue.ToString();
                lblProveedorDesc.Text = dgvMP.Rows[e.RowIndex].Cells["ProveedorComprado"].FormattedValue.ToString();
                lblPrecioActualizadoDesc.Text = "$" + dgvMP.Rows[e.RowIndex].Cells["PrecioActual"].FormattedValue.ToString();
                lblPrecioHistoricoDesc.Text = "$" + dgvMP.Rows[e.RowIndex].Cells["PrecioHistorico"].FormattedValue.ToString();
                lblExtraDesc.Text = dgvMP.Rows[e.RowIndex].Cells["Extra"].FormattedValue.ToString();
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
                List<MateriaPrima> mfListNula = null;
                IngresarTabla(mfListNula);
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
                frmMateriaPrimaFiltrar materiaprimaFiltrar = frmMateriaPrimaFiltrar.Ventana();
                frmPrincipal prin = new frmPrincipal();
                materiaprimaFiltrar.MdiParent = this.ParentForm;
                this.Hide();
                prin.Width = (int)Math.Round(materiaprimaFiltrar.Width * 1.03f);
                prin.Height = (int)Math.Round(materiaprimaFiltrar.Height * 1.2f);
                materiaprimaFiltrar.Show();
                materiaprimaFiltrar.Location = new Point(0, 0);
                prin.frmPrincipal_ResizeEnd(sender, e);

                prin.Attach(materiaprimaFiltrar);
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
                if(dgvMP.SelectedRows.Count == 1)
                {
                    string baja = "Se va a eliminar la siguiente materia prima:".Traducir();
                    string tipomp = "Tipo:".Traducir();
                    string subtipo = "Subtipo:".Traducir();
                    string color = "Color/es:".Traducir();
                    string calidad = "Calidad:".Traducir();
                    string proveedor = "Proveedor al que le compramos:".Traducir();
                    string precioactual = "PrecioUnitario actual:".Traducir();
                    string preciohistorico = "PrecioUnitario histórico:".Traducir();
                    string stockrecomendado = "Stock recomendado:".Traducir();
                    string extra = "Info extra:".Traducir();
                    string preguntafinal = "¿Es correcto esto?".Traducir();

                    DialogResult confirmacion = MessageBox.Show($"{baja}\n\n{tipomp} {lblTipoDesc.Text}\n" +
                            $"{subtipo} {lblSubtipoDesc.Text}\n" +
                            $"{color} {lblColoresDesc.Text}\n" +
                            $"{calidad} {lblCalidadDesc.Text}\n" +
                            $"{proveedor} {lblProveedorDesc.Text}\n" +
                            $"{precioactual} {lblPrecioActualizadoDesc.Text}\n" +
                            $"{preciohistorico} {lblPrecioHistoricoDesc.Text}\n" +
                            $"{extra} {lblExtraDesc.Text}\n \n" +
                            $"{preguntafinal}", "Confirmación".Traducir(), MessageBoxButtons.YesNo);

                    if (confirmacion == DialogResult.Yes)
                    {
                        string idmp = dgvMP.SelectedRows[0].Cells["IdMateriaPrima"].Value.ToString();
                        MateriaPrimaService.Current.Disable(Guid.Parse(idmp));
                        IngresarTabla(new List<MateriaPrima>());

                        MessageBox.Show("La baja de materia prima fue exitosa.".Traducir());
                    }


                    
                }
                else
                {
                    MessageBox.Show("Para eliminar la materia prima, primero debe seleccionar la fila correspondiente.".Traducir(),"AVISO".Traducir());
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <remarks>Utilizo el mismo formulario con el cual se ingresa una nueva materia prima, ya que lo puedo adaptar fácilmente y no es necesario gastar recursos en un nuevo formulario.</remarks>
        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMP.SelectedRows.Count == 1)
                {
                    frmMateriaPrimaIngresar materiaPrimaIngresar = frmMateriaPrimaIngresar.Ventana();
                    frmPrincipal prin = new frmPrincipal();
                    materiaPrimaIngresar.MdiParent = this.ParentForm;
                    this.Hide();
                    prin.Width = (int)Math.Round(materiaPrimaIngresar.Width * 1.03f);
                    prin.Height = (int)Math.Round(materiaPrimaIngresar.Height * 1.2f);
                    materiaPrimaIngresar.Show();
                    prin.frmPrincipal_ResizeEnd(sender, e);
                    materiaPrimaIngresar.Location = new Point(0, 0);

                    prin.Attach(materiaPrimaIngresar);

                    string idmp = dgvMP.SelectedRows[0].Cells["IdMateriaPrima"].Value.ToString();
                    materiaPrimaIngresar.RellenarInfo(Guid.Parse(idmp));
                }
                else
                {
                    MessageBox.Show("Para actualizar la materia prima, primero debe seleccionar la fila correspondiente.".Traducir(), "AVISO".Traducir());
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
