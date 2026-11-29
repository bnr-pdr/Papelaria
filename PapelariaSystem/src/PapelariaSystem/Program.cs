using Papelaria.Formularios;
namespace Papelaria;
static class Program {
 [STAThread] static void Main() { ApplicationConfiguration.Initialize(); Application.Run(new FrmLogin()); }
}
