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
    public partial class frmMedidaFiltrar : Form, IFormObserver
    {

        #region FormUnico
        private static frmMedidaFiltrar _instance = null;

        public static frmMedidaFiltrar Ventana()
        {
            if (_instance == null)
            {
                _instance = new frmMedidaFiltrar();
            }

            return _instance;
        }

        // Recordar cambiar el valor de _instance a null cuando el form se cierra (evento FormClosing).
        #endregion

        public frmMedidaFiltrar()
        {
            InitializeComponent();
        }

        private void frmMedidaFiltrar_Load(object sender, EventArgs e)
        {
            Update();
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

        private void frmMedidaFiltrar_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                IFormSubject form = new frmPrincipal();
                form.Detach(this);

                _instance = null;

                frmMedidaGestionar medidagestionar = frmMedidaGestionar.Ventana();
                List<Medida> mpListNula = null;
                medidagestionar.IngresarTabla(mpListNula);
                medidagestionar.Show();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
