using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTallerBahena.App
{
    public class AppActions
    {
        public static void CerrarApp()
        {
            Application.Current.Quit();
        }

        public static void ReiniciarApp()
        {
            var window = Application.Current.Windows.FirstOrDefault();

            if (window?.Page != null)
            {
                // Recargar la página principal
                window.Page = new MainPage();
            }
        }

    }
}
