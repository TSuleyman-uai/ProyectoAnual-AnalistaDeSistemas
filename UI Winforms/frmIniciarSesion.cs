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

namespace UI_Winforms
{
    public partial class frmIniciarSesion : Form
    {
        public bool InicioAutenticado { get; set; }

        public frmIniciarSesion()
        {
            InitializeComponent();
        }

        private void frmIniciarSesion_Load(object sender, EventArgs e)
        {
            try
            {
                btnIniciarSesion.BackColor = ColorTranslator.FromHtml("#762637");
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-AR");
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            //if (AuthenticateUser(/* ... */))
            //{
                InicioAutenticado = true;
                Close();
            //}


        }
    }
}
