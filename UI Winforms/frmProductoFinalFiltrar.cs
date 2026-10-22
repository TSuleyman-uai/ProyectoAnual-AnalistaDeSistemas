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

namespace UI_Winforms
{
    public partial class frmProductoFinalFiltrar : Form, IFormObserver
    {
        private readonly ToolTip cmbtooltip = new ToolTip();

        private List<ProductoFinal> datasourcePFLIST = new List<ProductoFinal>();

        #region FormUnico
        private static frmProductoFinalFiltrar _instance = null;

        public static frmProductoFinalFiltrar Ventana()
        {
            if (_instance == null)
            {
                _instance = new frmProductoFinalFiltrar();
            }

            return _instance;
        }

        // Recordar cambiar el valor de _instance a null cuando el form se cierra (evento FormClosing).
        #endregion

        public frmProductoFinalFiltrar()
        {
            InitializeComponent();
        }

        private void frmProductoFinalFiltrar_Load(object sender, EventArgs e)
        {
            CargarComboBox();
            LimpiarTodo();
            Update();
        }

        private void CargarComboBox()
        {
            try
            {
                cmbTipo.DisplayMember = "Descripcion";
                cmbTipo.ValueMember = "IdProductoFinalTipo";
                cmbTipo.DataSource = ProductoFinalTipoService.Current.GetAll();

                List<ProductoFinal> pflist = ProductoFinalService.Current.GetAll();

                datasourcePFLIST = pflist;

                cmbNombre.DisplayMember = "Nombre";
                //cmbTipo.ValueMember = "IdProductoFinalTipo";
                cmbNombre.DataSource = pflist;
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

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                frmProductoFinalGestionar frmPFGestionar = frmProductoFinalGestionar.Ventana();

                if (cmbNombre.SelectedIndex != -1)
                {
                    List<ProductoFinal> pflist = new List<ProductoFinal>();

                    //ProductoFinal pf = (ProductoFinal)cmbNombre.SelectedItem;
                    //string nombreycolor = pf.Nombre + " - " + pf.Color.Aggregate((i, j) => i + "º" + j);
                    //pflist = ProductoFinalService.Current.GetListBySelectByNombreYColor(nombreycolor);
                    //frmPFGestionar.IngresarTabla(pflist);
                    Close();
                }
                else if (datasourcePFLIST.Count <= 0)
                {
                    string intro = "Este filtro no trae ningun producto final, por lo que no se aplicará ningún filtro.".Traducir();
                    string pregunta = "¿Está seguro/ a que quiere continuar?".Traducir();

                    DialogResult confirmacion = MessageBox.Show($"{intro} {pregunta}", "Confirmación".Traducir(), MessageBoxButtons.YesNo);
                    if (confirmacion == DialogResult.Yes)
                    {
                        frmPFGestionar.IngresarTabla(datasourcePFLIST);
                        Close();
                    }
                }
                else
                {
                    frmPFGestionar.IngresarTabla(datasourcePFLIST);
                    Close();
                }

                
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void frmProductoFinalFiltrar_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                IFormSubject form = new frmPrincipal();
                form.Detach(this);

                _instance = null;

                frmProductoFinalGestionar pfgestionar = frmProductoFinalGestionar.Ventana();
                pfgestionar.Show();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbNombreFormato(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string nombre = ((ProductoFinal)e.ListItem).Nombre;
                //string colores = ((ProductoFinal)e.ListItem).Color.Aggregate((i, j) => i + ", " + j);
                //e.Value = nombre + " - " + colores;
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

        private void cmbNombre_MouseHover(object sender, EventArgs e)
        {
            try
            {
                cmbtooltip.ToolTipTitle = "Producto final:";
                cmbtooltip.UseFading = true;
                cmbtooltip.UseAnimation = true;
                cmbtooltip.IsBalloon = true;
                cmbtooltip.ShowAlways = true;
                cmbtooltip.AutoPopDelay = 5000;
                cmbtooltip.InitialDelay = 1000;
                cmbtooltip.ReshowDelay = 0;

                cmbtooltip.SetToolTip(cmbNombre, cmbNombre.Text);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbTipo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (cmbTipo.SelectedIndex == -1)
                {
                    cmbSubtipo.DataSource = null;
                }
                else if (cmbTipo.SelectedIndex != -1)
                {
                    cmbSubtipo.DisplayMember = "Descripcion";
                    cmbSubtipo.ValueMember = "IdProductoFinalSubtipo";
                    cmbSubtipo.DataSource = ProductoFinalSubtipoService.Current.GetListByIdProductoFinalTipo(Guid.Parse(cmbTipo.SelectedValue.ToString()));

                    cmbSubtipo.SelectedIndex = -1;

                    List<ProductoFinal> pflist = ProductoFinalService.Current.GetListByIdProductoFinalTipo(Guid.Parse(cmbTipo.SelectedValue.ToString()));


                    datasourcePFLIST = pflist;

                    cmbNombre.DisplayMember = "Nombre";
                    //cmbNombre.ValueMember = "IdProductoFinal";
                    cmbNombre.DataSource = pflist;
                    cmbNombre.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbSubtipo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (cmbSubtipo.SelectedIndex != -1)
                {
                    List<ProductoFinal> pflist = ProductoFinalService.Current.GetListByIdProductoFinalSubtipo(Guid.Parse(cmbSubtipo.SelectedValue.ToString()));

                    datasourcePFLIST = pflist;

                    cmbNombre.DisplayMember = "Nombre";
                    cmbNombre.DataSource = pflist;

                    cmbNombre.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
