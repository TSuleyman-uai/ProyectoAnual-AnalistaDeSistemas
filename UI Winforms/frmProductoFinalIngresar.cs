using BLL.Services;
using BLL.Services.Enums;
using Domain;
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
using static Domain.ProductoFinal;

namespace UI_Winforms
{
    public partial class frmProductoFinalIngresar : Form, IFormObserver
    {
        private readonly ToolTip cmbtooltip = new ToolTip();

        private ProductoFinal pfSinActualizar = new ProductoFinal();

        #region FormUnico
        private static frmProductoFinalIngresar _instance = null;

        public static frmProductoFinalIngresar Ventana()
        {
            if (_instance == null)
            {
                _instance = new frmProductoFinalIngresar();
            }

            return _instance;
        }

        // Recordar cambiar el valor de _instance a null cuando el form se cierra (evento FormClosing).
        #endregion


        public frmProductoFinalIngresar()
        {
            InitializeComponent();
        }

        private void frmProductoFinalIngresar_Load(object sender, EventArgs e)
        {
            ColorearBotones();
            CargarComboBox();
            LimpiarTodo();
            Update();
        }

        private void ColorearBotones()
        {
            try
            {
                btnIngresarMedida.BackColor = ColorTranslator.FromHtml("#28A734");
                btnColorEliminar.BackColor = ColorTranslator.FromHtml("#842626");
                btnMedidaEliminar.BackColor = ColorTranslator.FromHtml("#842626");
                btnMPEliminar.BackColor = ColorTranslator.FromHtml("#842626");
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void LimpiarTodo()
        {
            try
            {
                foreach (var cmb in this.Controls.OfType<ComboBox>().ToList())
                {
                    cmb.SelectedIndex = -1;
                }
                foreach (var txt in this.Controls.OfType<TextBox>().ToList())
                {
                    txt.Text = "";
                }
                foreach (var list in this.Controls.OfType<ListBox>().ToList())
                {
                    list.Items.Clear();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        private void CargarComboBox()
        {
            try
            {
                cmbTipo.DisplayMember = "Descripcion";
                cmbTipo.ValueMember = "IdProductoFinalTipo";
                cmbTipo.DataSource = ProductoFinalTipoService.Current.GetAll();

                cmbMP.DisplayMember = "Color";
                cmbMP.DataSource = MateriaPrimaService.Current.GetAll();

                cmbMedidas.DisplayMember = "Descripcion";
                cmbMedidas.DataSource = MedidaService.Current.GetAll();

                cmbSucursal.DisplayMember = "Direccion";
                cmbSucursal.DataSource = SucursalService.Current.GetAll();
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
                foreach (var label in this.Controls.OfType<Label>().ToList())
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

        private void frmProductoFinalIngresar_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                IFormSubject form = new frmPrincipal();
                form.Detach(this);

                _instance = null;

                frmProductoFinalGestionar pfgestionar = frmProductoFinalGestionar.Ventana();
                List<ProductoFinal> pfListNula = null;
                pfgestionar.IngresarTabla(pfListNula);
                pfgestionar.Show();
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarTodo();
        }

        private void btnColorEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (listColores.SelectedItems.Count == 1)
                {
                    listColores.Items.RemoveAt(listColores.SelectedIndex);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btnMedidaEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (listMedidas.SelectedItems.Count == 1)
                {
                    listMedidas.Items.RemoveAt(listMedidas.SelectedIndex);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void txtColor_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(txtColor.Text) && !listColores.Items.Contains(txtColor.Text.ToString().FirstLetterToUpperCase()))
                {
                    listColores.Items.Add(txtColor.Text.ToString().FirstLetterToUpperCase());
                    txtColor.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void txtMPCantidad_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                string cantidad = txtMPCantidad.Text;
                string mpseleccionada = cmbMP.Text;

                if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(txtMPCantidad.Text) && cmbMP.SelectedIndex != -1 && listMPUtilizadas.Items.Cast<string>().Any(x => x.Contains(mpseleccionada)))
                {
                    int index = listMPUtilizadas.FindString(mpseleccionada);
                    string[] texto = listMPUtilizadas.Items[index].ToString().Split(new string[] { " -- " }, StringSplitOptions.RemoveEmptyEntries);
                    string[] numerostr = texto[1].Split(new string[] { " gramos" }, StringSplitOptions.RemoveEmptyEntries);
                    int numero = Int32.Parse(numerostr[0].ToString());
                    int numero2 = Int32.Parse(cantidad);
                    string total = (numero + numero2).ToString();

                    listMPUtilizadas.Items.RemoveAt(index);
                    listMPUtilizadas.Items.Insert(index, $"{mpseleccionada} -- {total} gramos");
                    cmbMP.SelectedIndex = -1;
                    txtMPCantidad.Text = "";
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(txtMPCantidad.Text) && cmbMP.SelectedIndex != -1)
                {
                    listMPUtilizadas.Items.Add($"{mpseleccionada} -- {cantidad} gramos");
                    cmbMP.SelectedIndex = -1;
                    txtMPCantidad.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbMedidasFormato(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string subtipodesc = ((Medida)e.ListItem).Subtipo.Descripcion;
                string medidadesc = ((Medida)e.ListItem).Descripcion;
                e.Value = subtipodesc + " - " + medidadesc;
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void cmbTipoProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbTipo.SelectedIndex == -1)
                {
                    cmbSubtipo.DataSource = null;
                }
                else
                {
                    cmbSubtipo.DisplayMember = "Descripcion";
                    cmbSubtipo.DataSource = ProductoFinalSubtipoService.Current.GetListByIdProductoFinalTipo(Guid.Parse(cmbTipo.SelectedValue.ToString()));

                    cmbSubtipo.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbMateriaPrimaFormato(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string tipodesc = ((MateriaPrima)e.ListItem).Subtipo.MPTipo.Descripcion;
                string subtipodesc = ((MateriaPrima)e.ListItem).Subtipo.Descripcion;
                //string colores = ((MateriaPrima)e.ListItem).Color.Aggregate((i, j) => i + ", " + j);
                //e.Value = tipodesc + " " + subtipodesc + " - " + colores;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbMP_MouseHover(object sender, EventArgs e)
        {
            try
            {
                cmbtooltip.ToolTipTitle = "Materia prima:";
                cmbtooltip.UseFading = true;
                cmbtooltip.UseAnimation = true;
                cmbtooltip.IsBalloon = true;
                cmbtooltip.ShowAlways = true;
                cmbtooltip.AutoPopDelay = 5000;
                cmbtooltip.InitialDelay = 1000;
                cmbtooltip.ReshowDelay = 0;

                cmbtooltip.SetToolTip(cmbMP, cmbMP.Text);
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void btnMPEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (listMPUtilizadas.SelectedItems.Count == 1)
                {
                    listMPUtilizadas.Items.RemoveAt(listMPUtilizadas.SelectedIndex);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void listMPUtilizadas_MouseHover(object sender, EventArgs e)
        {
            try
            {
                cmbtooltip.ToolTipTitle = "Materia prima utilizada:";
                cmbtooltip.UseFading = true;
                cmbtooltip.UseAnimation = true;
                cmbtooltip.IsBalloon = true;
                cmbtooltip.ShowAlways = true;
                cmbtooltip.AutoPopDelay = 5000;
                cmbtooltip.InitialDelay = 1000;
                cmbtooltip.ReshowDelay = 0;

                cmbtooltip.SetToolTip(listMPUtilizadas, listMPUtilizadas.Text);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void listMPUtilizadas_SelectedIndexChanged(object sender, EventArgs e)
        {
            listMPUtilizadas_MouseHover(sender, e);
        }

        private void cmbMedidas_MouseHover(object sender, EventArgs e)
        {
            try
            {
                cmbtooltip.ToolTipTitle = "Medida:";
                cmbtooltip.UseFading = true;
                cmbtooltip.UseAnimation = true;
                cmbtooltip.IsBalloon = true;
                cmbtooltip.ShowAlways = true;
                cmbtooltip.AutoPopDelay = 5000;
                cmbtooltip.InitialDelay = 1000;
                cmbtooltip.ReshowDelay = 0;

                cmbtooltip.SetToolTip(cmbMedidas, cmbMedidas.Text);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void listMedidas_MouseHover(object sender, EventArgs e)
        {
            try
            {
                cmbtooltip.ToolTipTitle = "Medida ingresada:";
                cmbtooltip.UseFading = true;
                cmbtooltip.UseAnimation = true;
                cmbtooltip.IsBalloon = true;
                cmbtooltip.ShowAlways = true;
                cmbtooltip.AutoPopDelay = 5000;
                cmbtooltip.InitialDelay = 1000;
                cmbtooltip.ReshowDelay = 0;

                cmbtooltip.SetToolTip(listMedidas, listMedidas.Text);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        internal void RellenarInfo(Guid id)
        {
            try
            {
                ProductoFinal pf = ProductoFinalService.Current.GetOne(id);
                pfSinActualizar = pf;

                btnActualizar.Visible = true;
                btnIngresar.Visible = false;

                this.Text = "Actualización de producto final existente".Traducir();
                lblTitulo.Text = "Actualizar producto final existente".Traducir();

                txtCodigo.Text = pf.Codigo;
                cmbTipo.SelectedIndex = cmbTipo.FindStringExact(pf.Subtipo.PFTipo.Descripcion);
                cmbSubtipo.SelectedIndex = cmbSubtipo.FindStringExact(pf.Subtipo.Descripcion);
                //pf.Color.ForEach(x => listColores.Items.Add(x));
                //pf.MaterialUsado.ForEach(x => listMPUtilizadas.Items.Add($"{x.MateriaPrima.Subtipo.MPTipo.Descripcion} {x.MateriaPrima.Subtipo.Descripcion} - {x.MateriaPrima.Color.Aggregate((i, j) => i + ", " + j)} -- {x.CantidadMP}"));
                txtPrecio.Text = pf.PrecioUnitario.ToString();
                pf.Medidas.ForEach(x => listMedidas.Items.Add($"{x.Subtipo.Descripcion} - {x.Descripcion}"));
                txtExtra.Text = pf.Extra;



                //Completo estos controles debido a que funcione correctamente los métodos CorroborarFormatosTXT() y CorroborarCompletacion()
                //Pero el texto que contienen no van a influir en el Update de la Materia Prima.
                txtCantidadStock.Text = "1";
                cmbSucursal.SelectedIndex = 0;
                //A estos controles los dejo invisibles para que no interfieran durante el Update.
                txtCantidadStock.Visible = false;
                lblCantidadStock.Visible = false;
                lblSucursal.Visible = false;
                cmbSucursal.Visible = false;
                lblUnidades.Visible = false;


            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbMedidas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbSucursal_Format(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string localidad = ((Sucursal)e.ListItem).Localidad.Nombre;
                string direccion = ((Sucursal)e.ListItem).Direccion;
                e.Value = localidad + " - " + direccion;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btnIngresarMedida_Click(object sender, EventArgs e)
        {

        }

        private void cmbTipoFormato(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string tipo = e.ListItem.ToString();
                e.Value = tipo.Traducir();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbSubtipoFormato(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string subtipo = e.ListItem.ToString();
                e.Value = subtipo.Traducir();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
