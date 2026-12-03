using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using PapelariaSystem.DAO;
using PapelariaSystem.Models;
using PapelariaSystem.UI;
using PapelariaSystem.Util;

namespace PapelariaSystem.Forms
{
    public class FrmNovoPedidoCompra : Form
    {
        private readonly BindingList<ItemPedidoCompra> _itens = new();
        private readonly ComboBox cmbFornecedorPedido = Controles.Combo("cmbFornecedorPedido", 330);
        private readonly DateTimePicker dtpPrevisaoEntrega = Controles.Data("dtpPrevisaoEntrega", 140);
        private readonly ComboBox cmbProdutoPedido = Controles.Combo("cmbProdutoPedido", 330);
        private readonly TextBox txtQtdPedido = Controles.Texto("txtQtdPedido", 80);
        private readonly TextBox txtPrecoPedido = Controles.Texto("txtPrecoPedido", 110);
        private readonly DataGridView gridItensPedido = Controles.Grade("gridItensPedido");
        private readonly Label lblTotalPedido = new()
        {
            Text = "TOTAL: R$ 0,00",
            AutoSize = true,
            UseMnemonic = false,
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Tema.AzulProfundo
        };

        public PedidoCompra? Resultado { get; private set; }

        public FrmNovoPedidoCompra(int? produtoInicial = null)
        {
            Text = "Novo Pedido de Compra";
            Size = new Size(680, 640);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
            BackColor = Tema.FundoPrincipal; Font = Tema.FonteNormal;

            cmbFornecedorPedido.DisplayMember = "razao_social"; cmbFornecedorPedido.ValueMember = "id";
            cmbFornecedorPedido.DataSource = FornecedorDAO.ListarSimples();
            cmbProdutoPedido.DisplayMember = "nome"; cmbProdutoPedido.ValueMember = "id";
            cmbProdutoPedido.DataSource = ProdutoDAO.ListarSimples();
            dtpPrevisaoEntrega.Value = DateTime.Today.AddDays(7);
            if (produtoInicial.HasValue && produtoInicial.Value > 0) cmbProdutoPedido.SelectedValue = produtoInicial.Value;
            PreencherPreco();

            // ---- Cabeçalho ----
            var l1 = Controles.Rotulo("Fornecedor *", true); l1.Location = new Point(20, 14);
            cmbFornecedorPedido.Location = new Point(20, 38);
            var l2 = Controles.Rotulo("Previsão de Entrega", true); l2.Location = new Point(370, 14);
            dtpPrevisaoEntrega.Location = new Point(370, 38);

            // ---- Item ----
            var l3 = Controles.Rotulo("Produto *", true); l3.Location = new Point(20, 84);
            cmbProdutoPedido.Location = new Point(20, 108);
            var l4 = Controles.Rotulo("Qtd. *", true); l4.Location = new Point(370, 84);
            txtQtdPedido.Location = new Point(370, 108); txtQtdPedido.Text = "1";
            var l5 = Controles.Rotulo("Preço Unit. *", true); l5.Location = new Point(465, 84);
            txtPrecoPedido.Location = new Point(465, 108);

            var btnAdicionarItemPedido = Controles.Botao("btnAdicionarItemPedido", "+ Adicionar Item", EstiloBotao.Primario, 170, 34);
            btnAdicionarItemPedido.Location = new Point(20, 150);
            var btnRemoverItemPedido = Controles.Botao("btnRemoverItemPedido", "X Remover Item", EstiloBotao.Perigo, 150, 34);
            btnRemoverItemPedido.Location = new Point(200, 150);

            // ---- Grade ----
            gridItensPedido.Dock = DockStyle.None;
            gridItensPedido.Location = new Point(20, 198); gridItensPedido.Size = new Size(625, 250);
            gridItensPedido.AutoGenerateColumns = false;
            gridItensPedido.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Produto", HeaderText = "Produto", FillWeight = 150 });
            gridItensPedido.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantidade", HeaderText = "Qtd.", FillWeight = 40 });
            gridItensPedido.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PrecoUnitario", HeaderText = "Preço Unit.", FillWeight = 60, DefaultCellStyle = { Format = "C2" } });
            gridItensPedido.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Subtotal", HeaderText = "Subtotal", FillWeight = 60, DefaultCellStyle = { Format = "C2" } });
            gridItensPedido.DataSource = _itens;

            lblTotalPedido.Location = new Point(20, 462);

            var ok = Controles.Botao("btnConfirmarPedido", "Confirmar Pedido", EstiloBotao.Sucesso, 190, 40);
            ok.Location = new Point(20, 505);
            var cancelar = Controles.Botao("btnCancelarPedido", "Cancelar", EstiloBotao.Secundario, 130, 40);
            cancelar.Location = new Point(220, 505); cancelar.DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[] { l1, cmbFornecedorPedido, l2, dtpPrevisaoEntrega, l3, cmbProdutoPedido,
                l4, txtQtdPedido, l5, txtPrecoPedido, btnAdicionarItemPedido, btnRemoverItemPedido,
                gridItensPedido, lblTotalPedido, ok, cancelar });
            CancelButton = cancelar;

            cmbProdutoPedido.SelectedIndexChanged += (s, e) => PreencherPreco();
            btnAdicionarItemPedido.Click += (s, e) => AdicionarItem();
            btnRemoverItemPedido.Click += (s, e) =>
            { if (gridItensPedido.CurrentRow?.DataBoundItem is ItemPedidoCompra it) { _itens.Remove(it); Atualizar(); } };
            ok.Click += (s, e) => Confirmar();
        }

        private void PreencherPreco()
        {
            if (cmbProdutoPedido.SelectedValue is int pid)
                txtPrecoPedido.Text = (ProdutoDAO.ObterPorId(pid)?.PrecoCusto ?? 0).ToString("0.00");
        }

        private void AdicionarItem()
        {
            if (cmbProdutoPedido.SelectedValue is not int pid) return;
            if (!int.TryParse(txtQtdPedido.Text, out var q) || q <= 0 ||
                !decimal.TryParse(txtPrecoPedido.Text, out var preco) || preco < 0)
            { MessageBox.Show("Informe quantidade e preço válidos.", "Atenção"); return; }

            var existente = _itens.FirstOrDefault(i => i.ProdutoId == pid);
            if (existente != null) { existente.Quantidade += q; existente.PrecoUnitario = preco; _itens.ResetBindings(); }
            else _itens.Add(new ItemPedidoCompra
            { ProdutoId = pid, Produto = cmbProdutoPedido.Text, Quantidade = q, PrecoUnitario = preco });
            Atualizar();
        }

        private void Atualizar() => lblTotalPedido.Text = "TOTAL: " + _itens.Sum(i => i.Subtotal).ToString("C2");

        private void Confirmar()
        {
            if (cmbFornecedorPedido.SelectedValue is not int fid) { MessageBox.Show("Cadastre/selecione um fornecedor."); return; }
            if (_itens.Count == 0) { MessageBox.Show("Adicione ao menos um item."); return; }
            Resultado = new PedidoCompra
            {
                FornecedorId = fid,
                UsuarioId = Sessao.Id,
                DataPedido = DateTime.Today,
                PrevisaoEntrega = dtpPrevisaoEntrega.Value,
                Itens = _itens.ToList()
            };
            DialogResult = DialogResult.OK;
        }
    }
}