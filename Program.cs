using System;
using System.Windows.Forms;
using DataValidationModule.UI;

namespace DataValidationModule
{
    /// <summary>
    /// Punto de entrada de la aplicación.
    /// Para integrar este módulo en un proyecto existente, basta con agregar
    /// los archivos al proyecto y abrir FrmDataValidation desde otro formulario:
    ///
    ///   var frm = new FrmDataValidation();
    ///   frm.ShowDialog();
    /// </summary>
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmDataValidation());
        }
    }
}
