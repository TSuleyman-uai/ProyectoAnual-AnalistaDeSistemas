using BLL.Services;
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
    public partial class frmSucursalIngresar : Form, IFormObserver
    {
        #region FormUnico
        private static frmSucursalIngresar _instance = null;

        public static frmSucursalIngresar Ventana()
        {
            if (_instance == null)
            {
                _instance = new frmSucursalIngresar();
            }

            return _instance;
        }

        // Recordar cambiar el valor de _instance a null cuando el form se cierra (evento FormClosing).
        #endregion


        public frmSucursalIngresar()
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

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDireccion.Text != "" && cmbLocalidad.SelectedIndex != -1 )
                {
                    DialogResult confirmacion = MessageBox.Show($"Se va a dar de alta la siguiente sucursal:\n \nDirección: {txtDireccion.Text}\nLocalidad: {cmbLocalidad.SelectedValue}\n \n ¿Es correcto esto?", "Confirmación", MessageBoxButtons.YesNo);
                    if (confirmacion == DialogResult.Yes)
                    {
                        Sucursal suc = new Sucursal();
                        suc.IdSucursal = Guid.NewGuid();
                        suc.Direccion = txtDireccion.Text;
                        suc.Localidad = (Localidad)cmbLocalidad.SelectedValue;

                        SucursalService.Current.Add(suc);
                        // Excepción de si el proveedor ya existe
                        MessageBox.Show("El alta de la sucursal fue exitosa.");
                        LimpiarTodo();
                    }

                }
                else
                {
                    MessageBox.Show("Por favor, revisa haber ingresado al menos un dato en todas las características de la sucursal.");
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

        private void frmSucursalIngresar_FormClosing(object sender, FormClosingEventArgs e)
        {
            IFormSubject form = new frmPrincipal();
            form.Detach(this);

            _instance = null;
        }

        private void frmSucursalIngresar_Load(object sender, EventArgs e)
        {
            CargarComboBox();
            LimpiarTodo();
            Update();
        }

        private void CargarComboBox()
        {
            cmbLocalidad.DataSource = LocalidadService.Current.GetAll();
            cmbLocalidad.DisplayMember = "Nombre";
            cmbLocalidad.ValueMember = "IdLocalidad";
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

    }
}
