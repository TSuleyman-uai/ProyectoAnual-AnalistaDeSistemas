using Services.BaseService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using UI_Winforms.Domain.Interfaces;

namespace UI_Winforms
{
    public partial class frmPrincipal : Form, IFormSubject
    {
        private static List<IFormObserver> formularios = new List<IFormObserver>();

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            GetIdiomas();
        }

        private void GetIdiomas()
        {
            try
            {
                foreach (var item in LanguageService.GetInstance().GetIdiomasDisponibles())
                {
                    cmbIdioma.Items.Add(item);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        public void Attach(IFormObserver form)
        {
            try
            {
                formularios.Add(form);
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }

        public void Detach(IFormObserver form)
        {
            try
            {
                formularios.Remove(form); 
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }

        public void Notify()
        {
            try
            {
                foreach (IFormObserver formulario in formularios)
                {
                    formulario.Update(this);
                }
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void cmbIdioma_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                CultureInfo culture = (CultureInfo)cmbIdioma.SelectedItem;
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(culture.Name);
                Notify();
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }

        internal void frmPrincipal_ResizeEnd(object sender, EventArgs e)
        {
            try
            {
                Screen myScreen = Screen.FromControl(this);
                Rectangle area = myScreen.WorkingArea;

                this.Top = (area.Height - this.Height) / 2;
                this.Left = (area.Width - this.Width) / 2;
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Application.Restart();
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }

        private void tsMedidaIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                frmMedidaIngresar medidaIngresar = frmMedidaIngresar.Ventana();
                medidaIngresar.MdiParent = this;
                this.Width = (int)Math.Round(medidaIngresar.Width * 1.05f);
                this.Height = (int)Math.Round(medidaIngresar.Height * 1.2f);
                medidaIngresar.Show();
                medidaIngresar.Location = new Point(0, 0);
                frmPrincipal_ResizeEnd(sender, e);

                medidaIngresar.Activate();
                medidaIngresar.Focus();

                Attach(medidaIngresar);
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void tsProveedoresIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                frmProveedorIngresar proveedorIngresar = frmProveedorIngresar.Ventana();
                proveedorIngresar.MdiParent = this;
                this.Width = (int)Math.Round(proveedorIngresar.Width * 1.03f);
                this.Height = (int)Math.Round(proveedorIngresar.Height * 1.2f);
                proveedorIngresar.Show();
                proveedorIngresar.Location = new Point(0, 0);
                frmPrincipal_ResizeEnd(sender, e);

                proveedorIngresar.Activate();
                proveedorIngresar.Focus();

                Attach(proveedorIngresar);
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }

        private void tsMateriaPrimaIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                frmMateriaPrimaIngresar materiaPrimaIngresar = frmMateriaPrimaIngresar.Ventana();
                materiaPrimaIngresar.MdiParent = this;
                this.Width = (int)Math.Round(materiaPrimaIngresar.Width * 1.03f);
                this.Height = (int)Math.Round(materiaPrimaIngresar.Height * 1.2f);
                materiaPrimaIngresar.Show();
                materiaPrimaIngresar.Location = new Point(0, 0);
                frmPrincipal_ResizeEnd(sender, e);

                materiaPrimaIngresar.Activate();
                materiaPrimaIngresar.Focus();

                Attach(materiaPrimaIngresar);
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void tsSucursalesConsultarStock_Click(object sender, EventArgs e)
        {
            try
            {
                frmSucursalConsultarStock sucursalConsultarStock = frmSucursalConsultarStock.Ventana();
                sucursalConsultarStock.MdiParent = this;
                this.Width = (int)Math.Round(sucursalConsultarStock.Width * 1.02f);
                this.Height = (int)Math.Round(sucursalConsultarStock.Height * 1.2f);
                sucursalConsultarStock.Show();
                sucursalConsultarStock.Location = new Point(0, 0);
                //this.StartPosition = FormStartPosition.CenterScreen;
                frmPrincipal_ResizeEnd(sender, e);

                sucursalConsultarStock.Activate();
                sucursalConsultarStock.Focus();

                Attach(sucursalConsultarStock);
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void tsMateriaPrimaGestionar_Click(object sender, EventArgs e)
        {
            try
            {
                frmMateriaPrimaGestionar materiaPrimaGestionar = frmMateriaPrimaGestionar.Ventana();
                materiaPrimaGestionar.MdiParent = this;
                this.Width = (int)Math.Round(materiaPrimaGestionar.Width * 1.02f);
                this.Height = (int)Math.Round(materiaPrimaGestionar.Height * 1.2f);
                materiaPrimaGestionar.Show();
                materiaPrimaGestionar.Location = new Point(0, 0);
                //this.StartPosition = FormStartPosition.CenterScreen;
                frmPrincipal_ResizeEnd(sender, e);

                materiaPrimaGestionar.Activate();
                materiaPrimaGestionar.Focus();

                Attach(materiaPrimaGestionar);
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void frmPrincipal_MdiChildActivate(object sender, EventArgs e)
        {
            try
            {
                if (this.ActiveMdiChild != null && this.WindowState != FormWindowState.Maximized)
                {
                    this.ActiveMdiChild.Location = new Point(0, 0);
                    this.Width = (int)Math.Round(this.ActiveMdiChild.Width * 1.11f);
                    this.Height = (int)Math.Round(this.ActiveMdiChild.Height * 1.2f);
                }
            }
            catch (Exception ex)
            {

                throw;
            }


        }

        private void frmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                for (int i = MdiChildren.Count() - 1; i >= 0; i--)
                {
                    MdiChildren[i].Close();
                }

                DialogResult confirmacion = MessageBox.Show($"¿Está seguro que quiere cerrar?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                e.Cancel = (confirmacion == DialogResult.No);
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void randomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmTest test = frmTest.Ventana();
                test.MdiParent = this;
                this.Width = (int)Math.Round(test.Width * 1.02f);
                this.Height = (int)Math.Round(test.Height * 1.2f);
                test.Show();
                test.Location = new Point(0, 0);
                //this.StartPosition = FormStartPosition.CenterScreen;
                frmPrincipal_ResizeEnd(sender, e);

                test.Activate();
                test.Focus();

                Attach(test);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void tsFacturaGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                frmMateriaPrimaGestionar materiaPrimaGestionar = frmMateriaPrimaGestionar.Ventana();
                materiaPrimaGestionar.MdiParent = this;
                this.Width = (int)Math.Round(materiaPrimaGestionar.Width * 1.02f);
                this.Height = (int)Math.Round(materiaPrimaGestionar.Height * 1.2f);
                materiaPrimaGestionar.Show();
                materiaPrimaGestionar.Location = new Point(0, 0);
                //this.StartPosition = FormStartPosition.CenterScreen;
                frmPrincipal_ResizeEnd(sender, e);

                materiaPrimaGestionar.Activate();
                materiaPrimaGestionar.Focus();

                Attach(materiaPrimaGestionar);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void tsProductoIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                frmProductoFinalIngresar productoIngresar = frmProductoFinalIngresar.Ventana();
                productoIngresar.MdiParent = this;
                this.Width = (int)Math.Round(productoIngresar.Width * 1.02f);
                this.Height = (int)Math.Round(productoIngresar.Height * 1.2f);
                productoIngresar.Show();
                productoIngresar.Location = new Point(0, 0);
                //this.StartPosition = FormStartPosition.CenterScreen;
                frmPrincipal_ResizeEnd(sender, e);

                productoIngresar.Activate();
                productoIngresar.Focus();

                Attach(productoIngresar);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void productoFinalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmProductoFinalGestionar productoGestionar = frmProductoFinalGestionar.Ventana();
                productoGestionar.MdiParent = this;
                this.Width = (int)Math.Round(productoGestionar.Width * 1.02f);
                this.Height = (int)Math.Round(productoGestionar.Height * 1.2f);
                productoGestionar.Show();
                productoGestionar.Location = new Point(0, 0);
                //this.StartPosition = FormStartPosition.CenterScreen;
                frmPrincipal_ResizeEnd(sender, e);

                productoGestionar.Activate();
                productoGestionar.Focus();

                Attach(productoGestionar);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void medidasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmMedidaGestionar medidaGestionar = frmMedidaGestionar.Ventana();
                medidaGestionar.MdiParent = this;
                this.Width = (int)Math.Round(medidaGestionar.Width * 1.02f);
                this.Height = (int)Math.Round(medidaGestionar.Height * 1.2f);
                medidaGestionar.Show();
                medidaGestionar.Location = new Point(0, 0);
                //this.StartPosition = FormStartPosition.CenterScreen;
                frmPrincipal_ResizeEnd(sender, e);

                medidaGestionar.Activate();
                medidaGestionar.Focus();

                Attach(medidaGestionar);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
