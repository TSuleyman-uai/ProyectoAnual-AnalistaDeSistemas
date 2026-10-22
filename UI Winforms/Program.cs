using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI_Winforms
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            frmIniciarSesion loginForm = new frmIniciarSesion();
            Application.Run(loginForm);

            if (loginForm.InicioAutenticado)
            {
                // MainForm is defined elsewhere
                Application.Run(new frmPrincipal());
            }
            //else if (loginForm.InicioAutenticado == false)
            //{
            //    Application.Run(new frmIniciarSesion());
            //}
        }

        internal static void CambiaForm(bool login)
        {
            frmIniciarSesion loginForm = new frmIniciarSesion();
            if (login == true)
            {
                // MainForm is defined elsewhere
                Application.Exit();
                Application.Run(new frmPrincipal());
            }
            else
            {
                Application.Exit();
                Application.Run(loginForm);
            }
        }
    }
}
