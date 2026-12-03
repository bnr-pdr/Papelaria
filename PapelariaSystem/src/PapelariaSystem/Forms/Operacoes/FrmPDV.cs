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
    public class FrmPDV : FormBase
    {
        private int? _clienteId;
        private int? _categoriaFiltro;
        private string _formaPagamento = "PIX";
        private readonly BindingList<ItemVenda> _carrinho = new();
        private readonly List<Button> _botoesPagamento = new();

        private readonly TextBox txtBuscaProdutoPdv = Controles.Texto("txtBuscaProdutoPdv", 300);
        private readonly Label lblCliente = new() { Text = "Venda avulsa (sem cliente)", AutoSize = true, Margin = new Padding(8, 10, 8, 0) };
        private readonly FlowLayoutPanel pnlCards = new() { Dock = DockStyle.Fill, AutoScroll = true };
        private readonly DataGridView gridCarrinho = Controles.Grade("gridCarrinho");
        private readonly Label lblBruto = new() { AutoSize = true, ForeColor = Tema.TextoComum };
        private readonly Label lblDesconto = new() { AutoSize = true, ForeColor = Tema.TextoComum };
        private readonly Label lblTotal = new() { AutoSize = true, Font = Tema.FonteKpi, ForeColor = Tema.AzulProfundo };

        public FrmPDV() : base("Frente de Caixa / PDV (FrmPDV)", "pdv")
        {
            if (!GarantirPerfil("ADMIN", "VENDEDOR")) return;

            // ---------- Coluna direita (carrinho) ----------
            var direita = new Panel { Dock = DockStyle.Right, Width = 430, BackColor = Tema.Cartao, Padding = new Padding(14) };

            var rodape = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 250, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            rodape.Controls.AddRange(new Control[] { lblBruto, lblDesconto, lblTotal });

            var pag = Controles.Linha();
            foreach (var (txt, val) in new[] { ("PIX", "PIX"), ("Dinheiro", "DINHEIRO"), ("Débito", "CARTAO_DEBITO"), ("Crédito", "CARTAO_CREDITO") })
            {
                var b = Controles.Botao("btnSelecionarPagamento" + val, txt, EstiloBotao.Secundario, 92, 32);
                b.Tag = val;
                b.Click += (s, e) => { _formaPagamento = (string)((Button)s!).Tag!; PintarPagamento(); };
                _botoesPagamento.Add(b); pag.Controls.Add(b);
            }
            rodape.Controls.Add(pag);

            var btnRemoverItemCarrinho = Controles.Botao("btnRemoverItemCarrinho", "X Remover", EstiloBotao.Perigo, 120, 32);
            var btnLimparCarrinho = Controles.Botao("btnLimparCarrinho", "Limpar Carrinho", EstiloBotao.Secundario, 140, 32);
            var btnCancelarVendaPdv = Controles.Botao("btnCancelarVendaPdv", "Cancelar Venda", EstiloBotao.Perigo, 140, 32);
            var acoes = Controles.Linha();
            acoes.Controls.AddRange(new Control[] { btnRemoverItemCarrinho, btnLimparCarrinho, btnCancelarVendaPdv });
            rodape.Controls.Add(acoes);

            var btnFinalizarVenda = Controles.Botao("btnFinalizarVenda", "Finalizar Venda e Baixar Estoque", EstiloBotao.Sucesso, 390, 44);
            rodape.Controls.Add(btnFinalizarVenda);

            var tituloCarrinho = Controles.Rotulo("Carrinho de Compras", true); tituloCarrinho.Dock = DockStyle.Top;

            gridCarrinho.AutoGenerateColumns = false;
            gridCarrinho.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Produto", HeaderText = "Produto", FillWeight = 150 });
            gridCarrinho.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantidade", HeaderText = "Qtd", FillWeight = 35 });
            gridCarrinho.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Subtotal",
                HeaderText = "Subtotal",
                FillWeight = 65,
                DefaultCellStyle = { Format = "C2" }
            });
            gridCarrinho.DataSource = _carrinho;

            direita.Controls.Add(gridCarrinho);   // Fill
            direita.Controls.Add(rodape);
            direita.Controls.Add(tituloCarrinho);

            // ---------- Coluna esquerda (seleção) ----------
            var topo = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            topo.Controls.Add(Controles.Titulo("Frente de Caixa"));

            var linhaCliente = Controles.Linha();
            var btnBuscarClientePdv = Controles.Botao("btnBuscarClientePdv", "Buscar Cliente", EstiloBotao.Secundario, 140, 30);
            linhaCliente.Controls.Add(Controles.Rotulo("Cliente (Opcional):", true));
            linhaCliente.Controls.Add(lblCliente);
            linhaCliente.Controls.Add(btnBuscarClientePdv);
            topo.Controls.Add(linhaCliente);

            var btnBuscarProdutoPdv = Controles.Botao("btnBuscarProdutoPdv", "Buscar", EstiloBotao.Primario, 90, 28);
            var linhaBusca = Controles.Linha();
            linhaBusca.Controls.Add(txtBuscaProdutoPdv); linhaBusca.Controls.Add(btnBuscarProdutoPdv);
            topo.Controls.Add(linhaBusca);

            var pilulas = Controles.Linha();
            var btnTodos = Controles.Botao("btnFiltrarCategoriaTodos", "Todos", EstiloBotao.Primario, 80, 28);
            btnTodos.Click += (s, e) => { _categoriaFiltro = null; CarregarProdutos(); };
            pilulas.Controls.Add(btnTodos);
            foreach (System.Data.DataRow r in CategoriaDAO.Listar().Rows)
            {
                int id = Convert.ToInt32(r["id"]);
                var b = Controles.Botao("btnFiltrarCategoria" + id, r["nome"].ToString()!, EstiloBotao.Secundario, 110, 28);
                b.Click += (s, e) => { _categoriaFiltro = id; CarregarProdutos(); };
                pilulas.Controls.Add(b);
            }
            topo.Controls.Add(pilulas);

            var esquerda = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 14, 0) };
            esquerda.Controls.Add(pnlCards);    // Fill
            esquerda.Controls.Add(topo);

            pnlConteudo.Controls.Add(esquerda);  // Fill
            pnlConteudo.Controls.Add(direita);   // Right

            // ---------- Eventos ----------
            btnBuscarClientePdv.Click += (s, e) => BuscarCliente();
            btnBuscarProdutoPdv.Click += (s, e) => CarregarProdutos();
            txtBuscaProdutoPdv.KeyDown += (s, e) =>
            { if (e.KeyCode == Keys.Enter) { CarregarProdutos(); e.SuppressKeyPress = true; } };
            btnRemoverItemCarrinho.Click += (s, e) =>
            { if (gridCarrinho.CurrentRow?.DataBoundItem is ItemVenda it) { _carrinho.Remove(it); Recalcular(); } };
            btnLimparCarrinho.Click += (s, e) => { _carrinho.Clear(); Recalcular(); };
            btnCancelarVendaPdv.Click += (s, e) => ReiniciarCaixa();
            btnFinalizarVenda.Click += (s, e) => FinalizarVenda();

            Load += (s, e) => { PintarPagamento(); Recalcular(); CarregarProdutos(); txtBuscaProdutoPdv.Focus(); };
        }

        private void PintarPagamento()
        {
            foreach (var b in _botoesPagamento)
            {
                bool sel = (string)b.Tag! == _formaPagamento;
                b.BackColor = sel ? Tema.AzulPrimario : Tema.MenuLateral;
                b.ForeColor = sel ? Color.White : Tema.AzulProfundo;
            }
        }

        private void CarregarProdutos()
        {
            pnlCards.SuspendLayout();
            pnlCards.Controls.Clear();
            foreach (System.Data.DataRow r in ProdutoDAO.ListarParaPdv(txtBuscaProdutoPdv.Text.Trim(), _categoriaFiltro).Rows)
                pnlCards.Controls.Add(CriarCard(r));
            pnlCards.ResumeLayout();
        }

        private Panel CriarCard(System.Data.DataRow r)
        {
            int id = Convert.ToInt32(r["id"]);
            string nome = r["nome"].ToString()!;
            decimal preco = Convert.ToDecimal(r["preco_venda"]);
            decimal? promo = r["preco_promo"] == DBNull.Value ? null : Convert.ToDecimal(r["preco_promo"]);
            int saldo = Convert.ToInt32(r["quantidade_atual"]);
            bool baixo = saldo <= Convert.ToInt32(r["estoque_minimo"]);

            var card = new Panel { Size = new Size(200, 160), BackColor = Tema.Cartao, Margin = new Padding(0, 0, 10, 10) };
            card.Controls.Add(new Label
            {
                Text = nome,
                Location = new Point(10, 8),
                Size = new Size(180, 40),
                Font = Tema.FonteNegrito,
                ForeColor = Tema.AzulProfundo
            });
            card.Controls.Add(new Label
            {
                Text = (promo ?? preco).ToString("C2"),
                Location = new Point(10, 52),
                AutoSize = true,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Tema.AzulPrimario
            });
            if (promo.HasValue)
                card.Controls.Add(new Label
                {
                    Text = " PROMO ",
                    Location = new Point(120, 56),
                    AutoSize = true,
                    BackColor = Tema.Lavanda,
                    ForeColor = Tema.TextoLavanda,
                    Font = Tema.FonteNegrito
                });
            card.Controls.Add(new Label
            {
                Text = baixo ? $" ESTOQUE BAIXO ({saldo}) " : $" Estoque: {saldo} ",
                Location = new Point(10, 84),
                AutoSize = true,
                BackColor = baixo ? Tema.CoralPastel : Tema.VerdeMenta,
                ForeColor = baixo ? Tema.TextoCoral : Tema.TextoVerde
            });

            var btnAdicionarItem = Controles.Botao("btnAdicionarItem" + id, "+ Add", EstiloBotao.Primario, 180, 30);
            btnAdicionarItem.Location = new Point(10, 118);
            btnAdicionarItem.Click += (s, e) => AdicionarItem(id, nome, preco, promo, saldo);
            card.Controls.Add(btnAdicionarItem);
            return card;
        }

        private void AdicionarItem(int id, string nome, decimal preco, decimal? promo, int saldo)
        {
            var existente = _carrinho.FirstOrDefault(i => i.ProdutoId == id);
            int novaQtd = (existente?.Quantidade ?? 0) + 1;
            if (novaQtd > saldo)
            { MessageBox.Show("Estoque insuficiente.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (existente != null) { existente.Quantidade = novaQtd; _carrinho.ResetBindings(); }
            else _carrinho.Add(new ItemVenda
            {
                ProdutoId = id,
                Produto = nome,
                Quantidade = 1,
                PrecoUnitario = preco,
                DescontoUnitario = promo.HasValue ? preco - promo.Value : 0
            });
            Recalcular();
        }

        private void Recalcular()
        {
            decimal bruto = _carrinho.Sum(i => i.Quantidade * i.PrecoUnitario);
            decimal desc = _carrinho.Sum(i => i.DescontoItem);
            lblBruto.Text = "Valor Bruto: " + bruto.ToString("C2");
            lblDesconto.Text = "Descontos: " + desc.ToString("C2");
            lblTotal.Text = "TOTAL A PAGAR: " + (bruto - desc).ToString("C2");
        }

        private void BuscarCliente()
        {
            var termo = Dialogo.Pedir("Buscar Cliente", "Nome ou CPF/CNPJ (vazio = venda avulsa):");
            if (termo == null) return;
            if (termo.Trim() == "") { _clienteId = null; lblCliente.Text = "Venda avulsa (sem cliente)"; return; }
            var c = ClienteDAO.BuscarUm(termo.Trim());
            if (c == null) { MessageBox.Show("Cliente não encontrado."); return; }
            _clienteId = c.Id; lblCliente.Text = c.Nome;
        }

        private void FinalizarVenda()
        {
            if (_carrinho.Count == 0) { MessageBox.Show("O carrinho está vazio."); return; }
            var venda = new Venda
            {
                ClienteId = _clienteId,
                UsuarioId = Sessao.Id,
                FormaPagamento = _formaPagamento,
                Itens = _carrinho.ToList()
            };
            try
            {
                int id = VendaDAO.Finalizar(venda);
                MessageBox.Show($"Venda #{id} concluída com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReiniciarCaixa();
            }
            catch (Exception ex) { MessageBox.Show("Erro ao finalizar: " + ex.Message, "Erro"); }
        }

        private void ReiniciarCaixa()
        {
            _carrinho.Clear(); _clienteId = null; _formaPagamento = "PIX";
            lblCliente.Text = "Venda avulsa (sem cliente)";
            PintarPagamento(); Recalcular(); CarregarProdutos();
        }
    }
}