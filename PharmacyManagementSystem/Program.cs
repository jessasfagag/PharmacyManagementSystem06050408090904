using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Ipakita muna ang login form
            SIGN_IN loginForm = new SIGN_IN();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                // Kapag successful login, buksan ang MainForm
                Application.Run(new MainForm());
            }
            // Kung hindi OK, mag-eexit lang ang app
        }
    }
}
