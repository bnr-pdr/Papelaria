using System;
using System.Collections.Generic;
using System.Text;
using PapelariaSystem.UI;

namespace PapelariaSystem.Forms
{
    public class FrmMovimentacao : Form
    {
        private readonly ComboBox cmbTipo = Controles.Combo("cmbTipoMovimento", 200);
        private readonly TextBox txtQuantidade = Controles.Texto("txtQuantidadeMov", 200);
        private readonly TextBox txtMotivo = Controles.Texto("txtMotivoMov", 340);

        public string Tipo => cmbTipo.Text;
        public int Quantidade => int.TryParse(txtQuantidade.Text, out var q) ? q : 0;
        public string Motivo => txtMotivo.Text.Trim();

        public FrmMovimentacao()
        {
            Text = "Movimentar Estoque";
            Size = new Size(400, 330);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
            BackColor = Tema.FundoPrincipal; Font = Tema.FonteNormal;

            cmbTipo.Items.AddRange(new object[] { "ENTRADA", "SAIDA", "AJUSTE" }); cmbTipo.SelectedIndex = 0;

            var l1 = Controles.Rotulo("Tipo *", true); l1.Location = new Point(20, 15); cmbTipo.Location = new Point(20, 40);
            var l2 = Controles.Rotulo("Quantidade *", true); l2.Location = new Point(20, 80); txtQuantidade.Location = new Point(20, 105);
            var l3 = Controles.Rotulo("Motivo * (obrigatório)", true); l3.Location = new Point(20, 145); txtMotivo.Location = new Point(20, 170);

            var ok = Controles.Botao("btnConfirmarMovimento", "Confirmar", EstiloBotao.Primario, 120, 36);
            ok.Location = new Point(20, 225);
            ok.Click += (s, e) =>
            {
                if (Quantidade <= 0 || Motivo == "")
                { MessageBox.Show("Informe quantidade válida e o motivo.", "Atenção"); return; }
                DialogResult = DialogResult.OK;
            };
            var cancelar = Controles.Botao("btnCancelarMovimento", "Cancelar", EstiloBotao.Secundario, 120, 36);
            cancelar.Location = new Point(150, 225); cancelar.DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[] { l1, cmbTipo, l2, txtQuantidade, l3, txtMotivo, ok, cancelar });
            CancelButton = cancelar;
        }
    }
}