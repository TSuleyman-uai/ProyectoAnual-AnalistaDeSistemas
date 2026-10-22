using BLL.Services;
using BLL.Services.Enums;
using Domain;
using Domain.Enums;
using Services.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UI_Winforms.Domain.Interfaces;
using static Domain.Proveedor;

namespace UI_Winforms
{
    public partial class frmProveedorIngresar : Form, IFormObserver
    {

        #region FormUnico
        private static frmProveedorIngresar _instance = null;

        public static frmProveedorIngresar Ventana()
        {
            if (_instance == null)
            {
                _instance = new frmProveedorIngresar();
            }

            return _instance;
        }
        #endregion

        public frmProveedorIngresar()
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

        private void frmProveedorIngresar_Load(object sender, EventArgs e)
        {
            CargarComboBox();
            LimpiarTodo();
            Update();
        }

        private void frmProveedorIngresar_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void frmProveedorIngresar_FormClosing(object sender, FormClosingEventArgs e)
        {
            IFormSubject form = new frmPrincipal();
            form.Detach(this);

            _instance = null;
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNombre.Text != "" && txtApellido.Text != "" && txtCUIL.Text != "" && cmbTipoProveedor.SelectedIndex != -1 && txtDomicilio.Text != "" && cmbLocalidad.SelectedIndex != -1 && txtEmail.Text != "" && txtTelefono.Text != "")
                {
                    DialogResult confirmacion = MessageBox.Show($"Se va a dar de alta el siguiente proveedor:\n \nNombre: {txtNombre.Text}\nApellido: {txtApellido.Text}\nCUIL: {txtCUIL.Text}\nTipo de proveedor: {cmbTipoProveedor.SelectedValue}\nDomicilio: {txtDomicilio.Text}\nLocalidad: {cmbLocalidad.SelectedValue}\nEmail: {txtEmail.Text}\nTelefono: {txtTelefono.Text}\n \n ¿Es correcto esto?", "Confirmación", MessageBoxButtons.YesNo);
                    if(confirmacion == DialogResult.Yes)
                    {
                        Proveedor prov = new Proveedor();
                        prov.IdPersona = Guid.NewGuid();
                        prov.IdProveedor = Guid.NewGuid();
                        prov.Nombre = txtNombre.Text;
                        prov.Apellido = txtApellido.Text;
                        prov.CUIL = Int64.Parse(txtCUIL.Text);
                        prov.Domicilio = txtDomicilio.Text;
                        prov.Localidad = (Localidad)cmbLocalidad.SelectedItem;
                        prov.Email = txtEmail.Text;
                        prov.Telefono = Int32.Parse(txtTelefono.Text);
                        prov.CondicionFiscal = (CondicionFiscal)cmbTipoProveedor.SelectedItem;
                        if (txtRazonSocial.Text != "")
                        {
                            prov.RazonSocial = txtRazonSocial.Text;
                        }

                        ProveedorService.Current.Add(prov);
                        // Excepción de si el proveedor ya existe
                        MessageBox.Show("El alta de proveedor fue exitosa.");
                        LimpiarTodo();
                    }

                }
                else
                {
                    MessageBox.Show("Por favor, revisa haber ingresado al menos un dato en todas las características del proveedor.");
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void CargarComboBox()
        {

            List<CondicionFiscal> listpersonastipo = (List<CondicionFiscal>)CondicionFiscalService.Current.GetAll();
            listpersonastipo.RemoveAll(x => x.Descripcion.Contains("Consumidor final"));

            var proveedorsource = new BindingSource(listpersonastipo, null);
            cmbTipoProveedor.DataSource = proveedorsource;
            cmbLocalidad.DisplayMember = "Descripcion";

            List<Localidad> listlocalidad = LocalidadService.Current.GetAll();
            var localidadsource = new BindingSource(listlocalidad, null);
            cmbLocalidad.DataSource = localidadsource;
            cmbLocalidad.DisplayMember = "Nombre";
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

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarTodo();
        }
    }
}
