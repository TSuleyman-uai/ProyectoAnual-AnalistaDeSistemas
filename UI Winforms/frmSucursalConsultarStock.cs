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
    public partial class frmSucursalConsultarStock : Form, IFormObserver
    {

        #region FormUnico
        private static frmSucursalConsultarStock _instance = null;

        public static frmSucursalConsultarStock Ventana()
        {
            if (_instance == null)
            {
                _instance = new frmSucursalConsultarStock();
            }

            return _instance;
        }
        #endregion
            
        public frmSucursalConsultarStock()
        {
            InitializeComponent();
        }

        public void Update(Form form)
        {
            try
            {
                foreach (var label in this.Controls.OfType<Label>().ToList())
                {
                    label.Text = label.Text.Traducir();
                }
                foreach (var rbtn in this.Controls.OfType<RadioButton>().ToList())
                {
                    rbtn.Text = rbtn.Text.Traducir();
                }

                gpbEntidad.Text = gpbEntidad.Text.Traducir();
                this.Text = this.Text.Traducir();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void frmSucursalConsultarStock_Load(object sender, EventArgs e)
        {
            CargarCMB();
            Update(this);
        }

        private void rbtnMateriaPrima_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                dgvAmarillo.Visible = true;
                dgvVerde.Visible = true;
                dgvRojo.Visible = true;
                dgvProductos.Visible = false;
                CargarTablas();
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }

        private void rbtnProductoFinal_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                dgvAmarillo.Visible = false;
                dgvVerde.Visible = false;
                dgvRojo.Visible = false;
                dgvProductos.Visible = true;
                CargarTablas();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbSucursal_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarTablas();
        }

        private void CargarCMB()
        {
            try
            {
                
                this.cmbSucursal.DataSource = BLL.Services.SucursalService.Current.GetAll();
                this.cmbSucursal.DisplayMember = "Direccion";
                this.cmbSucursal.ValueMember = "IdSucursal";

                this.cmbSucursal.SelectedIndex = -1;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void CargarTablas()
        {
            try
            {
                if(cmbSucursal.SelectedIndex >= 0 && rbtnMateriaPrima.Checked)
                {
                    List<StockMP> mpVerde = new List<StockMP>();
                    List<StockMP> mpAmarillo = new List<StockMP>();
                    List<StockMP> mpRojo = new List<StockMP>();

                    List<StockMP> mpList = BLL.Services.StockMPService.Current.GetListByIdSucursal(Guid.Parse(cmbSucursal.SelectedValue.ToString()));
                    foreach(var stockmp in mpList)
                    {
                        MateriaPrima mp = BLL.Services.MateriaPrimaService.Current.GetOne(stockmp.MateriaPrima.IdMateriaPrima);
                        if (stockmp.Cantidad > mp.StockRecomendado * 0.60m)
                        {
                            mpVerde.Add(stockmp);
                        }
                        else if (stockmp.Cantidad < mp.StockRecomendado * 0.60m && stockmp.Cantidad > mp.StockRecomendado * 0.30m)
                        {
                            mpAmarillo.Add(stockmp);
                        }
                        else
                        {
                            mpRojo.Add(stockmp);
                        }
                    }

                    var bindingmpVerdeList = new BindingList<StockMP>(mpVerde);
                    var dgvVerdesource = new BindingSource(bindingmpVerdeList, null);

                    var bindingmpAmarilloList = new BindingList<StockMP>(mpAmarillo);
                    var dgvAmarillosource = new BindingSource(bindingmpAmarilloList, null);

                    var bindingmpRojoList = new BindingList<StockMP>(mpRojo);
                    var dgvRojosource = new BindingSource(bindingmpRojoList, null);

                    dgvVerde.DataSource = dgvVerdesource;
                    dgvAmarillo.DataSource = dgvAmarillosource;
                    dgvRojo.DataSource = dgvRojosource;
                }
                else if (cmbSucursal.SelectedIndex >= 0 && rbtnProductoFinal.Checked)
                {
                    List<StockPF> pfList = BLL.Services.StockPFService.Current.GetListByIdSucursal(Guid.Parse(cmbSucursal.SelectedValue.ToString()));

                    var bindingpfList = new BindingList<StockPF>(pfList);
                    var dgvPFsource = new BindingSource(bindingpfList, null);

                    dgvProductos.DataSource = dgvPFsource;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void frmSucursalConsultarStock_FormClosing(object sender, FormClosingEventArgs e)
        {
            IFormSubject form = new frmPrincipal();
            form.Detach(this);

            _instance = null;
        }
    }
}
