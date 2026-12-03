using System;
using System.Collections.Generic;
using System.Text;
namespace PapelariaSystem.UI
{
    public static class Dialogo
    {
        public static string? Pedir(string titulo, string rotulo, string valor = "")
        {
            using var f = new Form
            {
                Text = titulo,
                Size = new Size(390, 180),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Tema.FundoPrincipal,
                Font = Tema.FonteNormal
            };
            var lbl = Controles.Rotulo(rotulo, true); lbl.Location = new Point(16, 14);
            var txt = Controles.Texto("txtDialogo", 340); txt.Text = valor; txt.Location = new Point(16, 42);
            var ok = Controles.Botao("btnDialogoOk", "OK", EstiloBotao.Primario, 100, 34);
            ok.Location = new Point(16, 86); ok.DialogResult = DialogResult.OK;
            var cancel = Controles.Botao("btnDialogoCancelar", "Cancelar", EstiloBotao.Secundario, 100, 34);
            cancel.Location = new Point(126, 86); cancel.DialogResult = DialogResult.Cancel;
            f.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
            f.AcceptButton = ok; f.CancelButton = cancel;
            return f.ShowDialog() == DialogResult.OK ? txt.Text : null;
        }
    }
}