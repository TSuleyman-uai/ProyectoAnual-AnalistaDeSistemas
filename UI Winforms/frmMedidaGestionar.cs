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
    public partial class frmMedidaGestionar : Form, IFormObserver
    {

        #region FormUnico
        private static frmMedidaGestionar _instance = null;

        public static frmMedidaGestionar Ventana()
        {
            if (_instance == null)
            {
                _instance = new frmMedidaGestionar();
            }

            return _instance;
        }

        // Recordar cambiar el valor de _instance a null cuando el form se cierra (evento FormClosing).
        #endregion

        public frmMedidaGestionar()
        {
            InitializeComponent();
        }

        private void frmMedidaGestionar_Load(object sender, EventArgs e)
        {
            List<Medida> medidaListNula = null;
            IngresarTabla(medidaListNula);
            LimpiarLbls();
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

        private void frmMedidaGestionar_FormClosing(object sender, FormClosingEventArgs e)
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
                frmMedidaIngresar medidaIngresar = frmMedidaIngresar.Ventana();
                frmPrincipal prin = new frmPrincipal();
                medidaIngresar.MdiParent = this.ParentForm;
                this.Hide();
                prin.Width = (int)Math.Round(medidaIngresar.Width * 1.03f);
                prin.Height = (int)Math.Round(medidaIngresar.Height * 1.2f);
                medidaIngresar.Show();
                medidaIngresar.Location = new Point(0, 0);
                prin.frmPrincipal_ResizeEnd(sender, e);

                prin.Attach(medidaIngresar);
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
                if (dgvMedida.SelectedRows.Count == 1)
                {
                    string baja = "Se va a eliminar la siguiente medida:".Traducir();
                    string tipomp = "Tipo:".Traducir();
                    string subtipo = "Subtipo:".Traducir();
                    string descripcion = "Descripcion:".Traducir();
                    string unidad = "Unidad:".Traducir();
                    string numero = "Número:".Traducir();
                    string preguntafinal = "¿Es correcto esto?".Traducir();

                    DialogResult confirmacion = MessageBox.Show($"{baja}\n\n{tipomp} {lblTipoDesc.Text}\n" +
                            $"{subtipo} {lblSubtipoDesc.Text}\n" +
                            $"{descripcion} {lblDescripcionDesc.Text}\n" +
                            $"{unidad} {lblUnidadDesc.Text}\n" +
                            $"{numero} {lblNumeroDesc.Text}\n" +
                            $"{preguntafinal}", "Confirmación".Traducir(), MessageBoxButtons.YesNo);

                    if (confirmacion == DialogResult.Yes)
                    {
                        string idmp = dgvMedida.SelectedRows[0].Cells["IdMedida"].Value.ToString();
                        MedidaService.Current.Disable(Guid.Parse(idmp));
                        IngresarTabla(new List<Medida>());

                        MessageBox.Show("La baja de la medida fue exitosa.".Traducir());
                    }
                }
                else
                {
                    MessageBox.Show("Para eliminar la medida, primero debe seleccionar la fila correspondiente.".Traducir(), "AVISO".Traducir());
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
        /// <remarks>Utilizo el mismo formulario con el cual se ingresa una nueva materia prima, ya que lo puedo adaptar fácilmente y no es necesario gastar recursos en un nuevo formulario.</remarks>
        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMedida.SelectedRows.Count == 1)
                {
                    frmMedidaIngresar medidaIngresar = frmMedidaIngresar.Ventana();
                    frmPrincipal prin = new frmPrincipal();
                    medidaIngresar.MdiParent = this.ParentForm;
                    this.Hide();
                    prin.Width = (int)Math.Round(medidaIngresar.Width * 1.03f);
                    prin.Height = (int)Math.Round(medidaIngresar.Height * 1.2f);
                    medidaIngresar.Show();
                    medidaIngresar.Location = new Point(0, 0);
                    prin.frmPrincipal_ResizeEnd(sender, e);

                    prin.Attach(medidaIngresar);

                    string idmp = dgvMedida.SelectedRows[0].Cells["IdMedida"].Value.ToString();
                    //medidaIngresar.RellenarInfo(Guid.Parse(idmp));
                }
                else
                {
                    MessageBox.Show("Para actualizar la medida, primero debe seleccionar la fila correspondiente.".Traducir(), "AVISO".Traducir());
                }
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
                frmMedidaFiltrar medidaFiltrar = frmMedidaFiltrar.Ventana();
                frmPrincipal prin = new frmPrincipal();
                medidaFiltrar.MdiParent = this.ParentForm;
                this.Hide();
                prin.Width = (int)Math.Round(medidaFiltrar.Width * 1.03f);
                prin.Height = (int)Math.Round(medidaFiltrar.Height * 1.2f);
                medidaFiltrar.Show();
                medidaFiltrar.Location = new Point(0, 0);
                prin.frmPrincipal_ResizeEnd(sender, e);

                prin.Attach(medidaFiltrar);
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
                List<Medida> medidaListNula = null;
                IngresarTabla(medidaListNula);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        internal void IngresarTabla(List<Medida> medidaList)
        {
            try
            {
                if (medidaList == null || medidaList.Count() == 0)
                {
                    CargarTabla(MedidaService.Current.GetAll());
                    btnFiltrarCancelar.Visible = false;
                }
                else if (medidaList != null || medidaList.Count() > 0)
                {
                    CargarTabla(medidaList);
                    btnFiltrarCancelar.Visible = true;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void CargarTabla(List<Medida> medidaList)
        {
            try
            {
                medidaList = medidaList.OrderBy(x => x.Descripcion).ToList();
                BindingList<Medida> bindingmedidaList = new BindingList<Medida>(medidaList);
                BindingSource dgvMedidasource = new BindingSource(bindingmedidaList, null);

                dgvMedida.DataSource = dgvMedidasource;

                dgvMedida.Columns["Descripcion"].Width = 200;
                dgvMedida.Columns["Subtipo"].Width = 150;

                OcultarColumnas();
                OrdenarColumnas();

                //dgvMedida.Refresh();
                //dgvMedida.Update();
                //bindingmedidaList.OrderByDescending(x => x.Descripcion);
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
                dgvMedida.Columns["Tipo"].DisplayIndex = 0;
                dgvMedida.Columns["Subtipo"].DisplayIndex = 1;
                dgvMedida.Columns["Descripcion"].DisplayIndex = 2;
                dgvMedida.Columns["Unidad"].DisplayIndex = 3;
                dgvMedida.Columns["Numero"].DisplayIndex = 4;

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
                dgvMedida.Columns["IdMedida"].Visible = false;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void dgvMedida_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                lblTipoDesc.Text = dgvMedida.Rows[e.RowIndex].Cells["Tipo"].FormattedValue.ToString();
                lblSubtipoDesc.Text = dgvMedida.Rows[e.RowIndex].Cells["Subtipo"].FormattedValue.ToString();
                lblDescripcionDesc.Text = dgvMedida.Rows[e.RowIndex].Cells["Descripcion"].FormattedValue.ToString();
                lblUnidadDesc.Text = dgvMedida.Rows[e.RowIndex].Cells["Unidad"].FormattedValue.ToString();
                lblNumeroDesc.Text = dgvMedida.Rows[e.RowIndex].Cells["Numero"].FormattedValue.ToString();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void dgvMedida_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;
                DataGridViewColumn columna = dgvMedida.Columns[e.ColumnIndex];
                switch (columna.Name)
                {
                    case "Tipo":
                        {
                            MedidaTipo tipo = e.Value as MedidaTipo;
                            if (tipo != null)
                                e.Value = tipo.Descripcion;
                            break;
                        }
                    case "Subtipo":
                        {
                            MedidaSubtipo subtipo = e.Value as MedidaSubtipo;
                            if (subtipo != null)
                                e.Value = subtipo.Descripcion;
                            break;
                        }
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
