using BLL.Services;
using BLL.Services.Enums;
using Domain;
using Domain.Enums;
using Services.Extensions;
using System;
using System.Collections;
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
    public partial class frmMateriaPrimaFiltrar : Form, IFormObserver
    {
        private readonly ToolTip cmbtooltip = new ToolTip();

        private List<MateriaPrima> datasourceMPLIST = new List<MateriaPrima>();

        #region FormUnico
        private static frmMateriaPrimaFiltrar _instance = null;

        public static frmMateriaPrimaFiltrar Ventana()
        {
            if (_instance == null)
            {
                _instance = new frmMateriaPrimaFiltrar();
            }

            return _instance;
        }

        // Recordar cambiar el valor de _instance a null cuando el form se cierra (evento FormClosing).
        #endregion

        public frmMateriaPrimaFiltrar()
        {
            InitializeComponent();
        }

        private void frmMateriaPrimaFiltrar_Load(object sender, EventArgs e)
        {
            CargarComboBox();
            LimpiarTodo();
            Update();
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

        private void CargarComboBox()
        {
            try
            {
                cmbTipo.DisplayMember = "Descripcion";
                cmbTipo.ValueMember = "IdMateriaPrimaTipo";
                cmbTipo.DataSource = MateriaPrimaTipoService.Current.GetAll();
                cmbTipo.SelectedIndex = -1;

                List<MateriaPrima> mpList = MateriaPrimaService.Current.GetAll();

                //List<string> colores = new List<string>();
                //mpList.ForEach(x => x.Color.ForEach(o => colores.Add(o)));


                //cmbColor.DataSource = colores.Distinct().ToList();
                //cmbColor.SelectedIndex = -1;

                datasourceMPLIST = mpList;

                cmbNombre.DisplayMember = "Tipo";
                cmbNombre.DataSource = mpList;
                cmbNombre.SelectedIndex = -1;
                cmbNombre.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cmbNombre.AutoCompleteSource = AutoCompleteSource.ListItems;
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
                CargarComboBox();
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
                frmMateriaPrimaGestionar frmMPGestionar = frmMateriaPrimaGestionar.Ventana();

                if (cmbNombre.SelectedIndex != -1)
                {
                    List<MateriaPrima> mplist = new List<MateriaPrima>();
                    MateriaPrima mp = (MateriaPrima)cmbNombre.SelectedItem;
                    mplist.Add(MateriaPrimaService.Current.GetOne(mp.IdMateriaPrima));
                    frmMPGestionar.IngresarTabla(mplist);
                    Close();
                }
                else if (datasourceMPLIST.Count <= 0)
                {
                    string intro = "Este filtro no trae ninguna materia prima, por lo que no se aplicará ningún filtro.".Traducir();
                    string pregunta = "¿Está seguro/ a que quiere continuar?".Traducir();

                    DialogResult confirmacion = MessageBox.Show($"{intro} {pregunta}", "Confirmación".Traducir(), MessageBoxButtons.YesNo);
                    if (confirmacion == DialogResult.Yes)
                    {
                        frmMPGestionar.IngresarTabla(datasourceMPLIST);
                        Close();
                    }
                }
                else
                {
                    frmMPGestionar.IngresarTabla(datasourceMPLIST);
                    Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void frmMateriaPrimaFiltrar_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                IFormSubject form = new frmPrincipal();
                form.Detach(this);

                _instance = null;

                frmMateriaPrimaGestionar mpgestionar = frmMateriaPrimaGestionar.Ventana();
                mpgestionar.Show();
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

        private void cmbNombreFormato(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string tipo = ((MateriaPrima)e.ListItem).Subtipo.MPTipo.Descripcion;
                string subtipo = ((MateriaPrima)e.ListItem).Subtipo.Descripcion;
                string extra = ((MateriaPrima)e.ListItem).Extra;
                //string calidad = ((MateriaPrima)e.ListItem).Calidad.Descripcion;


                e.Value = tipo + "-" + subtipo + " - " + '"' + extra + '"' + " - " + "Calidad: "; //+ calidad;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbNombre_MouseHover(object sender, EventArgs e)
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
                else if (cmbTipo.SelectedIndex != -1/* && cmbColor.SelectedIndex == -1*/)
                {
                    cmbSubtipo.DisplayMember = "Descripcion";
                    cmbSubtipo.ValueMember = "IdMateriaPrimaSubtipo";
                    cmbSubtipo.DataSource = MateriaPrimaSubtipoService.Current.GetListByIdMateriaPrimaTipo(Guid.Parse(cmbTipo.SelectedValue.ToString()));

                    cmbSubtipo.SelectedIndex = -1;

                    List<MateriaPrima> mpList = MateriaPrimaService.Current.GetListByIdMateriaPrimaTipo(Guid.Parse(cmbTipo.SelectedValue.ToString()));
                    //List<string> colores = new List<string>();
                    //mpList.ForEach(x => x.Color.ForEach(o => colores.Add(o)));

                    //cmbColor.DataSource = colores.Distinct().ToList();
                    //cmbColor.SelectedIndex = -1;

                    datasourceMPLIST = mpList;

                    cmbNombre.DisplayMember = "Tipo";
                    cmbNombre.DataSource = mpList;

                    cmbNombre.SelectedIndex = -1;
                }
                //else if (cmbTipo.SelectedIndex != -1 && cmbColor.SelectedIndex != -1)
                //{
                //    List<MateriaPrima> mpList = MateriaPrimaService.Current.GetListByIdMateriaPrimaTipo(Guid.Parse(cmbTipo.SelectedValue.ToString())).Where(x => x.Color.Any(o => o.Contains(cmbColor.Text))).ToList();
                //    List<MateriaPrimaSubtipo> mpsubtipoList = new List<MateriaPrimaSubtipo>();
                //    mpList.ForEach(x => mpsubtipoList.Add(x.Subtipo));

                //    cmbSubtipo.DisplayMember = "Descripcion";
                //    cmbSubtipo.ValueMember = "IdMateriaPrimaSubtipo";
                //    cmbSubtipo.DataSource = mpsubtipoList.GroupBy(o => o.IdMateriaPrimaSubtipo).Select(g => g.First()).ToList();
                //    cmbSubtipo.SelectedIndex = -1;

                //    datasourceMPLIST = mpList;

                //    cmbNombre.DisplayMember = "Tipo";
                //    cmbNombre.DataSource = mpList;

                //    cmbNombre.SelectedIndex = -1;
                //}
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
                if (cmbSubtipo.SelectedIndex != -1 && cmbColor.SelectedIndex == -1)
                {
                    List<MateriaPrima> mpList = MateriaPrimaService.Current.GetListByIdMateriaPrimaSubtipo(Guid.Parse(cmbSubtipo.SelectedValue.ToString()));
                    //List<string> colores = new List<string>();
                    //mpList.ForEach(x => x.Color.ForEach(o => colores.Add(o)));

                    //cmbColor.DataSource = colores.Distinct().ToList();
                    //cmbColor.SelectedIndex = -1;

                    datasourceMPLIST = mpList;

                    cmbNombre.DisplayMember = "Tipo";
                    cmbNombre.DataSource = mpList;
                    cmbNombre.SelectedIndex = -1;
                }
                else if (cmbSubtipo.SelectedIndex != -1 && cmbColor.SelectedIndex != -1)
                {
                    //List<MateriaPrima> mpList = MateriaPrimaService.Current.GetListByIdMateriaPrimaSubtipo(Guid.Parse(cmbSubtipo.SelectedValue.ToString())).Where(x => x.Color.Any(o => o.Contains(cmbColor.Text))).ToList();

                    datasourceMPLIST = mpList;

                    cmbNombre.DisplayMember = "Tipo";
                    cmbNombre.DataSource = mpList;

                    cmbNombre.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbColor_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (cmbColor.SelectedIndex != -1 && cmbTipo.SelectedIndex == -1)
                {
                    //List<MateriaPrima> mpList = MateriaPrimaService.Current.GetAll().Where(x => x.Color.Any(o => o.Contains(cmbColor.Text))).ToList();
                    List<MateriaPrimaTipo> mptipoList = new List<MateriaPrimaTipo>();
                    mpList.ForEach(x => mptipoList.Add(x.Subtipo.MPTipo));
                    

                    cmbTipo.DisplayMember = "Descripcion";
                    cmbTipo.ValueMember = "IdMateriaPrimaTipo";
                    cmbTipo.DataSource = mptipoList.GroupBy(o => o.IdMateriaPrimaTipo).Select(g => g.First()).ToList();
                    cmbTipo.SelectedIndex = -1;

                    cmbSubtipo.DataSource = null;

                    datasourceMPLIST = mpList;

                    cmbNombre.DisplayMember = "Tipo";
                    cmbNombre.DataSource = mpList;

                    cmbNombre.SelectedIndex = -1;
                }
                if (cmbColor.SelectedIndex != -1 && cmbTipo.SelectedIndex != -1 && cmbSubtipo.SelectedIndex == -1)
                {
                    //List<MateriaPrima> mpList = MateriaPrimaService.Current.GetListByIdMateriaPrimaTipo(Guid.Parse(cmbTipo.SelectedValue.ToString())).Where(x => x.Color.Any(o => o.Contains(cmbColor.Text))).ToList();
                    List<MateriaPrimaSubtipo> mpsubtipoList = new List<MateriaPrimaSubtipo>();
                    mpList.ForEach(x => mpsubtipoList.Add(x.Subtipo));

                    cmbSubtipo.DisplayMember = "Descripcion";
                    cmbSubtipo.ValueMember = "IdMateriaPrimaSubtipo";
                    cmbSubtipo.DataSource = mpsubtipoList.GroupBy(o => o.IdMateriaPrimaSubtipo).Select(g => g.First()).ToList();
                    cmbSubtipo.SelectedIndex = -1;

                    datasourceMPLIST = mpList;

                    cmbNombre.DisplayMember = "Tipo";
                    cmbNombre.DataSource = mpList;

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
