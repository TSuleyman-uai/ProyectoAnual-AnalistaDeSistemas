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
    public partial class frmTest : Form, IFormObserver
    {

        #region FormUnico
        private static frmTest _instance = null;

        public static frmTest Ventana()
        {
            if (_instance == null)
            {
                _instance = new frmTest();
            }

            return _instance;
        }

        // Recordar cambiar el valor de _instance a null cuando el form se cierra (evento FormClosing).
        #endregion

        public frmTest()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult confirmacion = MessageBox.Show($"¿Está seguro que quiere cerrar?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult confirmacion = MessageBox.Show($"¿Está seguro que quiere cerrar?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult confirmacion = MessageBox.Show($"¿Está seguro que quiere cerrar?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
        }

        private void frmTest_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult confirmacion = MessageBox.Show($"¿Está seguro que quiere cerrar?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        }

        private void frmTest_FormClosing(object sender, FormClosingEventArgs e)
        {
            IFormSubject form = new frmPrincipal();
            form.Detach(this);

            _instance = null;
        }

        public void Update(Form form)
        {
            throw new NotImplementedException();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult confirmacion = MessageBox.Show($"¿Está seguro que quiere cerrar?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            DialogResult confirmacion = MessageBox.Show($"¿Está seguro que quiere cerrar?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            DialogResult confirmacion = MessageBox.Show($"¿Está seguro que quiere cerrar?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Hand);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            DialogResult confirmacion = MessageBox.Show($"¿Está seguro que quiere cerrar?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            DialogResult confirmacion = MessageBox.Show($"¿Está seguro que quiere cerrar?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.None);
        }
    }
}
