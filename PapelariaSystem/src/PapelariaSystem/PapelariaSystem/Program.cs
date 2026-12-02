using PapelariaSystem.Forms;
using PapelariaSystem.UI;

namespace PapelariaSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Navegador(new FrmLogin()));
        }
    }
}