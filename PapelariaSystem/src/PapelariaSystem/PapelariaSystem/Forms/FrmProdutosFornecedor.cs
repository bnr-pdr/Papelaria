using System;
using System.Collections.Generic;
using System.Text;
using PapelariaSystem.DAO;
using PapelariaSystem.UI;

namespace PapelariaSystem.Forms
{
    public class FrmProdutosFornecedor : Form
    {
        private readonly int _fornecedorId;
        private readonly ComboBox cmbProdutoForn = Controles.Combo("cmbProdutoForn", 300);
        private readonly TextBox txtSkuForn = Controles.Texto("txtSkuForn", 150);
        private readonly TextBox txtPrecoForn = Controles.Texto("txtPrecoForn", 100);
        private readonly TextBox txtPrazoForn = Controles.Texto("txtPrazoForn", 80);
        private readonly DataGridView gridProdutosForn = Controles.Grade("gridProdutosForn");

        public FrmProdutosFornecedor(int fornecedorId, string razaoSocial)
        {
            _fornecedorId = fornecedorId;
            Text = "Produtos do Fornecedor — " + razaoSocial;
            Size = new Size(760, 540);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
            BackColor = Tema.FundoPrincipal; Font = Tema.FonteNormal;

            cmbProdutoForn.DisplayMember = "nome"; cmbProdutoForn.ValueMember = "id";
            cmbProdutoForn.DataSource = ProdutoDAO.ListarSimples();

            var l1 = Controles.Rotulo("Produto *", true); l1.Location = new Point(20, 14); cmbProdutoForn.Location = new Point(20, 38);
            var l2 = Controles.Rotulo("SKU do Fornecedor", true); l2.Location = new Point(335, 14); txtSkuForn.Location = new Point(335, 38);
            var l3 = Controles.Rotulo("Preço Custo", true); l3.Location = new Point(500, 14); txtPrecoForn.Location = new Point(500, 38);
            var l4 = Controles.Rotulo("Prazo (dias)", true); l4.Location = new Point(615, 14); txtPrazoForn.Location = new Point(615, 38);

            var btnVincularProdutoForn = Controles.Botao("btnVincularProdutoForn", "+ Vincular Produto", EstiloBotao.Primario, 180, 34);
            btnVincularProdutoForn.Location = new Point(20, 80);
            var btnRemoverProdutoForn = Controles.Botao("btnRemoverProdutoForn", "Remover Vínculo", EstiloBotao.Perigo, 160, 34);
            btnRemoverProdutoForn.Location = new Point(210, 80);
            var btnFechar = Controles.Botao("btnFecharProdutosForn", "Fechar", EstiloBotao.Secundario, 110, 34);
            btnFechar.Location = new Point(380, 80); btnFechar.DialogResult = DialogResult.Cancel;

            gridProdutosForn.Dock = DockStyle.None;
            gridProdutosForn.Location = new Point(20, 130); gridProdutosForn.Size = new Size(700, 340);

            Controls.AddRange(new Control[] { l1, cmbProdutoForn, l2, txtSkuForn, l3, txtPrecoForn, l4, txtPrazoForn,
                btnVincularProdutoForn, btnRemoverProdutoForn, btnFechar, gridProdutosForn });
            CancelButton = btnFechar;

            btnVincularProdutoForn.Click += (s, e) => Vincular();
            btnRemoverProdutoForn.Click += (s, e) => Remover();
            Carregar();
        }

        private void Carregar()
        {
            gridProdutosForn.DataSource = FornecedorDAO.ListarProdutos(_fornecedorId);
            if (gridProdutosForn.Columns.Contains("pid")) gridProdutosForn.Columns["pid"].Visible = false;
            if (gridProdutosForn.Columns.Contains("Preço de Custo")) gridProdutosForn.Columns["Preço de Custo"].DefaultCellStyle.Format = "C2";
        }

        private void Vincular()
        {
            if (cmbProdutoForn.SelectedValue is not int pid) return;
            decimal? preco = decimal.TryParse(txtPrecoForn.Text, out var p) ? p : null;
            int? prazo = int.TryParse(txtPrazoForn.Text, out var d) ? d : null;
            FornecedorDAO.VincularProduto(_fornecedorId, pid, txtSkuForn.Text.Trim(), preco, prazo);
            Carregar();
        }

        private void Remover()
        {
            if (gridProdutosForn.CurrentRow == null) return;
            FornecedorDAO.DesvincularProduto(_fornecedorId, Convert.ToInt32(gridProdutosForn.CurrentRow.Cells["pid"].Value));
            Carregar();
        }
    }
}
