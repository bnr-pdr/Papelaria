using System;
using System.Collections.Generic;
using System.Text;
namespace PapelariaSystem.UI
{
    public class Navegador : ApplicationContext
    {
        private static Navegador? _atual;

        public Navegador(Form inicial)
        {
            _atual = this;
            MainForm = inicial;
        }

        // Abre a nova tela e fecha a anterior
        public static void Ir(Form novo)
        {
            var ctx = _atual!;
            var antigo = ctx.MainForm;
            ctx.MainForm = novo;
            novo.Show();
            antigo?.Close();
        }
    }
}