using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using PapelariaSystem.DAO;
using PapelariaSystem.Models;
using PapelariaSystem.UI;
using PapelariaSystem.Util;

namespace PapelariaSystem.Forms
{
    public class FrmProdutos : FormBase
    {
        private int _idSel;
        private bool _somenteBaixo;

        private readonly TextBox txtCodigoBarras = Controles.Texto("txtCodigoBarras", 170);
        private readonly TextBox txtNomeProduto = Controles.Texto("txtNomeProduto", 250);
        private readonly TextBox txtMarca = Controles.Texto("txtMarca", 150);
        private readonly ComboBox cmbCategoria = Controles.Combo("cmbCategoria", 170);
        private readonly TextBox txtPrecoCusto = Controles.Texto("txtPrecoCusto", 100);
        private readonly TextBox txtPrecoVenda = Controles.Texto("txtPrecoVenda", 100);
        private readonly TextBox txtQtdAtual = Controles.Texto("txtQtdAtual", 80);
        private readonly TextBox txtEstoqueMinimo = Controles.Texto("txtEstoqueMinimo", 80);
        private readonly TextBox txtLocalizacao = Controles.Texto("txtLocalizacao", 150);
        private readonly TextBox txtBuscaProduto = Controles.Texto("txtBuscaProduto", 260);
        private readonly ComboBox cmbFiltroCategoria = Controles.Combo("cmbFiltroCategoria", 170);
        private readonly DataGridView gridProdutos = Controles.Grade("gridProdutos");

        public FrmProdutos() : base("Produtos, Categorias & Controle de Estoque", "produtos")
        {
            bool somenteConsulta = Sessao.Perfil == "VENDEDOR";
            txtQtdAtual.ReadOnly = true;   // saldo só muda via "Movimentar Estoque" (rastreável)

            // ---- Cartão do formulário ----
            var form = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            form.Controls.Add(Controles.Titulo("Cadastro / Edição de Produto e Parâmetros de Estoque"));

            var l1 = Controles.Linha();
            l1.Controls.Add(Controles.Campo("Código de Barras *", txtCodigoBarras));
            l1.Controls.Add(Controles.Campo("Nome do Produto *", txtNomeProduto));
            l1.Controls.Add(Controles.Campo("Marca", txtMarca));
            l1.Controls.Add(Controles.Campo("Categoria *", cmbCategoria));
            var l2 = Controles.Linha();
            l2.Controls.Add(Controles.Campo("Preço Custo *", txtPrecoCusto));
            l2.Controls.Add(Controles.Campo("Preço Venda *", txtPrecoVenda));
            l2.Controls.Add(Controles.Campo("Qtd. Atual", txtQtdAtual));
            l2.Controls.Add(Controles.Campo("Estoque Mínimo *", txtEstoqueMinimo));
            l2.Controls.Add(Controles.Campo("Localização Física", txtLocalizacao));
            form.Controls.Add(l1); form.Controls.Add(l2);

            var btnNovoProduto = Controles.Botao("btnNovoProduto", "+ Novo Produto", EstiloBotao.Primario, 140);
            var btnSalvarProduto = Controles.Botao("btnSalvarProduto", "Salvar Produto", EstiloBotao.Primario, 140);
            var btnExcluirProduto = Controles.Botao("btnExcluirProduto", "Excluir Produto", EstiloBotao.Perigo, 140);
            var btnLimparProduto = Controles.Botao("btnLimparProduto", "Limpar Campos", EstiloBotao.Secundario, 140);
            var btnMovimentarEstoque = Controles.Botao("btnMovimentarEstoque", "+/- Movimentar Estoque", EstiloBotao.Secundario, 190);
            var btnGerenciarCategorias = Controles.Botao("btnGerenciarCategorias", "Gerenciar Categorias", EstiloBotao.Secundario, 175);

            var acoes = Controles.Linha();
            if (!somenteConsulta)   // Vendedor só consulta
                acoes.Controls.AddRange(new Control[] { btnNovoProduto, btnSalvarProduto, btnExcluirProduto,
                    btnLimparProduto, btnMovimentarEstoque, btnGerenciarCategorias });
            form.Controls.Add(acoes);

            var cartao = Controles.Cartao(); cartao.Dock = DockStyle.Top; Controles.PreencherCartao(cartao, form);

            // ---- Linha de pesquisa ----
            var btnPesquisarProduto = Controles.Botao("btnPesquisarProduto", "Pesquisar", EstiloBotao.Primario, 110, 28);
            var btnFiltrarEstoqueBaixo = Controles.Botao("btnFiltrarEstoqueBaixo", "! Filtrar Estoque Baixo", EstiloBotao.Perigo, 200, 28);
            var pesquisa = Controles.Linha(); pesquisa.Dock = DockStyle.Top; pesquisa.Padding = new Padding(0, 4, 0, 8);
            pesquisa.Controls.AddRange(new Control[] { txtBuscaProduto, btnPesquisarProduto, cmbFiltroCategoria, btnFiltrarEstoqueBaixo });

            // Ordem de adição: Fill primeiro, depois os Top (o último adicionado fica mais acima)
            pnlConteudo.Controls.Add(gridProdutos);
            pnlConteudo.Controls.Add(pesquisa);
            pnlConteudo.Controls.Add(cartao);

            // ---- Eventos ----
            btnNovoProduto.Click += (s, e) => LimparCampos();
            btnLimparProduto.Click += (s, e) => LimparCampos();
            btnSalvarProduto.Click += (s, e) => Salvar();
            btnExcluirProduto.Click += (s, e) => Excluir();
            btnPesquisarProduto.Click += (s, e) => Carregar();
            btnFiltrarEstoqueBaixo.Click += (s, e) => { _somenteBaixo = !_somenteBaixo; Carregar(); };
            btnMovimentarEstoque.Click += (s, e) => Movimentar();
            btnGerenciarCategorias.Click += (s, e) => GerenciarCategorias();
            gridProdutos.CellClick += (s, e) => { if (e.RowIndex >= 0) PreencherDaGrade(); };
            gridProdutos.SelectionChanged += (s, e) => { if (gridProdutos.Focused) PreencherDaGrade(); };
            gridProdutos.DataBindingComplete += (s, e) => PintarSituacao();

            Load += (s, e) => { CarregarCategorias(); Carregar(); LimparCampos(); };
        }

        private void CarregarCategorias()
        {
            var dt = CategoriaDAO.Listar();

            cmbCategoria.DisplayMember = "nome"; cmbCategoria.ValueMember = "id";
            cmbCategoria.DataSource = dt.Copy();

            var todas = dt.Copy();
            var linha = todas.NewRow(); linha["id"] = 0; linha["nome"] = "Todas as categorias";
            todas.Rows.InsertAt(linha, 0);
            cmbFiltroCategoria.DisplayMember = "nome"; cmbFiltroCategoria.ValueMember = "id";
            cmbFiltroCategoria.DataSource = todas;
        }

        private void Carregar()
        {
            int cat = cmbFiltroCategoria.SelectedValue is int i ? i : 0;
            gridProdutos.DataSource = ProdutoDAO.Listar(txtBuscaProduto.Text.Trim(), cat, _somenteBaixo);
            if (gridProdutos.Columns.Contains("id")) gridProdutos.Columns["id"].Visible = false;
        }

        private void PintarSituacao()
        {
            if (!gridProdutos.Columns.Contains("Situação")) return;
            foreach (DataGridViewRow row in gridProdutos.Rows)
            {
                var cel = row.Cells["Situação"];
                bool baixo = cel.Value?.ToString() == "Estoque Baixo";
                cel.Style.BackColor = baixo ? Tema.CoralPastel : Tema.VerdeMenta;
                cel.Style.ForeColor = baixo ? Tema.TextoCoral : Tema.TextoVerde;
            }
        }

        private void PreencherDaGrade()
        {
            if (gridProdutos.CurrentRow == null || !gridProdutos.Columns.Contains("id")) return;
            var p = ProdutoDAO.ObterPorId(Convert.ToInt32(gridProdutos.CurrentRow.Cells["id"].Value));
            if (p == null) return;
            _idSel = p.Id;
            txtCodigoBarras.Text = p.CodigoBarras; txtNomeProduto.Text = p.Nome; txtMarca.Text = p.Marca;
            cmbCategoria.SelectedValue = p.CategoriaId;
            txtPrecoCusto.Text = p.PrecoCusto.ToString("0.00"); txtPrecoVenda.Text = p.PrecoVenda.ToString("0.00");
            txtQtdAtual.Text = p.QuantidadeAtual.ToString(); txtEstoqueMinimo.Text = p.EstoqueMinimo.ToString();
            txtLocalizacao.Text = p.Localizacao;
        }

        private void LimparCampos()
        {
            _idSel = 0;
            foreach (var t in new[] { txtCodigoBarras, txtNomeProduto, txtMarca, txtPrecoCusto, txtPrecoVenda,
                                      txtQtdAtual, txtEstoqueMinimo, txtLocalizacao }) t.Clear();
            txtQtdAtual.Text = "0";
            if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;
            gridProdutos.CurrentCell = null;
            gridProdutos.ClearSelection();
            txtCodigoBarras.Focus();
        }

        private void Salvar()
        {
            if (string.IsNullOrWhiteSpace(txtCodigoBarras.Text) || string.IsNullOrWhiteSpace(txtNomeProduto.Text) ||
                !decimal.TryParse(txtPrecoCusto.Text, out var custo) || !decimal.TryParse(txtPrecoVenda.Text, out var venda) ||
                !int.TryParse(txtEstoqueMinimo.Text, out var minimo) || cmbCategoria.SelectedValue == null)
            {
                MessageBox.Show("Preencha os campos obrigatórios (*) com valores válidos.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var p = new Produto
            {
                Id = _idSel,
                CodigoBarras = txtCodigoBarras.Text.Trim(),
                Nome = txtNomeProduto.Text.Trim(),
                Marca = txtMarca.Text.Trim(),
                CategoriaId = Convert.ToInt32(cmbCategoria.SelectedValue),
                PrecoCusto = custo,
                PrecoVenda = venda,
                EstoqueMinimo = minimo,
                Localizacao = txtLocalizacao.Text.Trim(),
                QuantidadeAtual = int.TryParse(txtQtdAtual.Text, out var q) ? q : 0
            };
            try
            {
                ProdutoDAO.Salvar(p);
                MessageBox.Show("Produto salvo com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Carregar();
            }
            catch (Exception ex) { MessageBox.Show("Erro ao salvar (código de barras duplicado?): " + ex.Message); }
        }

        private void Excluir()
        {
            if (_idSel == 0) { MessageBox.Show("Selecione um produto na grade."); return; }
            if (MessageBox.Show("Deseja excluir este produto?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                string msg = ProdutoDAO.Excluir(_idSel);
                MessageBox.Show(msg, "Exclusão de Produto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                Carregar();
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show(
                    "Não é possível excluir este produto porque ele já possui vendas ou registros vinculados.",
                    "Exclusão Bloqueada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao excluir produto: " + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Movimentar()
        {
            if (_idSel == 0) { MessageBox.Show("Selecione um produto na grade."); return; }
            using var f = new FrmMovimentacao();
            if (f.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                EstoqueDAO.Movimentar(_idSel, Sessao.Id, f.Tipo, f.Quantidade, f.Motivo);
                Carregar();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void GerenciarCategorias()
        {
            using var f = new FrmCategorias();
            f.ShowDialog(this);
            CarregarCategorias();
        }
    }
}