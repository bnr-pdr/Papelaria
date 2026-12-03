using System;
using System.Collections.Generic;
using System.Text;
using PapelariaSystem.DAO;
using PapelariaSystem.Models;
using PapelariaSystem.UI;

namespace PapelariaSystem.Forms
{
    public class FrmPromocoes : FormBase
    {
        private int _idSel;
        private bool _carregando;
        private decimal _precoNormal;

        private readonly TextBox txtNomePromocao = Controles.Texto("txtNomePromocao", 210);
        private readonly DateTimePicker dtpDataInicio = Controles.Data("dtpDataInicio", 120);
        private readonly DateTimePicker dtpDataFim = Controles.Data("dtpDataFim", 120);
        private readonly CheckBox chkAtiva = new()
        {
            Name = "chkAtiva",
            Text = "Ativa",
            Checked = true,
            AutoSize = true,
            ForeColor = Tema.AzulProfundo,
            Font = Tema.FonteNormal,
            Margin = new Padding(0, 6, 0, 0)
        };
        private readonly TextBox txtDescricaoPromocao = Controles.Texto("txtDescricaoPromocao", 390);
        private readonly DataGridView gridPromocoes = Controles.Grade("gridPromocoes");

        private readonly ComboBox cmbProdutoPromo = Controles.Combo("cmbProdutoPromo", 210);
        private readonly TextBox txtDescontoPercentual = Controles.Texto("txtDescontoPercentual", 75);
        private readonly Label lblPrecoCalculado = new()
        {
            Text = "R$ 0,00",
            AutoSize = true,
            UseMnemonic = false,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            ForeColor = Tema.TextoLavanda,
            Margin = new Padding(0, 4, 0, 0)
        };
        private readonly DataGridView gridProdutosPromo = Controles.Grade("gridProdutosPromo");

        public FrmPromocoes() : base("Gestão de Promoções (FrmPromocoes)", "promocoes")
        {
            if (!GarantirPerfil("ADMIN")) return;

            // ================= COLUNA DIREITA: produtos da promoção (lavanda) =================
            var direita = new Panel { Dock = DockStyle.Right, Width = 475, BackColor = Tema.Lavanda, Padding = new Padding(14) };

            var tituloDir = new Label
            {
                Text = "2. Produtos Incluídos na Promoção",
                Dock = DockStyle.Top,
                Height = 30,
                UseMnemonic = false,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Tema.TextoLavanda
            };

            var selecao = Controles.Linha(); selecao.Dock = DockStyle.Top;
            selecao.Controls.Add(Controles.Campo("Produto", cmbProdutoPromo));
            selecao.Controls.Add(Controles.Campo("Desconto (%)", txtDescontoPercentual));
            selecao.Controls.Add(Controles.Campo("Preço Final Calculado", lblPrecoCalculado));

            var btnVincularProdutoPromo = Controles.Botao("btnVincularProdutoPromo", "+ Vincular Produto", EstiloBotao.Primario, 180);
            var btnRemoverProdutoPromo = Controles.Botao("btnRemoverProdutoPromo", "Remover Item", EstiloBotao.Perigo, 140);
            var botoesDir = Controles.Linha(); botoesDir.Dock = DockStyle.Top; botoesDir.Padding = new Padding(0, 0, 0, 6);
            botoesDir.Controls.AddRange(new Control[] { btnVincularProdutoPromo, btnRemoverProdutoPromo });

            direita.Controls.Add(gridProdutosPromo);  // Fill
            direita.Controls.Add(botoesDir);
            direita.Controls.Add(selecao);
            direita.Controls.Add(tituloDir);

            // ================= COLUNA ESQUERDA: campanha =================
            var form = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            var tit = Controles.Titulo("1. Dados da Campanha Promocional"); tit.ForeColor = Tema.TextoLavanda;
            form.Controls.Add(tit);

            var l1 = Controles.Linha();
            l1.Controls.Add(Controles.Campo("Nome da Promoção *", txtNomePromocao));
            l1.Controls.Add(Controles.Campo("Data Início *", dtpDataInicio));
            l1.Controls.Add(Controles.Campo("Data Fim *", dtpDataFim));
            l1.Controls.Add(Controles.Campo("Status", chkAtiva));
            var l2 = Controles.Linha();
            l2.Controls.Add(Controles.Campo("Descrição / Regras", txtDescricaoPromocao));
            form.Controls.Add(l1); form.Controls.Add(l2);

            var btnNovaPromocao = Controles.Botao("btnNovaPromocao", "+ Nova Promoção", EstiloBotao.Primario, 160);
            var btnSalvarPromocao = Controles.Botao("btnSalvarPromocao", "Salvar Promoção", EstiloBotao.Primario, 160);
            var btnEncerrarPromocao = Controles.Botao("btnEncerrarPromocao", "Encerrar / Desativar", EstiloBotao.Promo, 180);
            var btnExcluirPromocao = Controles.Botao("btnExcluirPromocao", "Excluir Promoção", EstiloBotao.Perigo, 160);
            var acoes = Controles.Linha();
            acoes.Controls.AddRange(new Control[] { btnNovaPromocao, btnSalvarPromocao, btnEncerrarPromocao, btnExcluirPromocao });
            form.Controls.Add(acoes);

            var cartao = Controles.Cartao(); cartao.Dock = DockStyle.Top; Controles.PreencherCartao(cartao, form);

            var esquerda = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 14, 0) };
            esquerda.Controls.Add(gridPromocoes);   // Fill
            esquerda.Controls.Add(cartao);

            pnlConteudo.Controls.Add(esquerda);     // Fill
            pnlConteudo.Controls.Add(direita);      // Right

            // ================= Eventos =================
            btnNovaPromocao.Click += (s, e) => Limpar();
            btnSalvarPromocao.Click += (s, e) => Salvar();
            btnEncerrarPromocao.Click += (s, e) => Encerrar();
            btnExcluirPromocao.Click += (s, e) => Excluir();
            btnVincularProdutoPromo.Click += (s, e) => Vincular();
            btnRemoverProdutoPromo.Click += (s, e) => RemoverProduto();
            gridPromocoes.CellClick += (s, e) => { if (e.RowIndex >= 0) PreencherDaGrade(); };
            gridPromocoes.SelectionChanged += (s, e) => { if (gridPromocoes.Focused) PreencherDaGrade(); };
            gridPromocoes.DataBindingComplete += (s, e) => PintarStatus();
            cmbProdutoPromo.SelectedIndexChanged += (s, e) => AtualizarPrecoNormal();
            txtDescontoPercentual.TextChanged += (s, e) => AtualizarPreco();

            Load += (s, e) =>
            {
                cmbProdutoPromo.DisplayMember = "nome"; cmbProdutoPromo.ValueMember = "id";
                cmbProdutoPromo.DataSource = ProdutoDAO.ListarSimples();
                Carregar();
                Limpar();
            };
        }

        private void Carregar()
        {
            _carregando = true;
            gridPromocoes.DataSource = PromocaoDAO.Listar();
            gridPromocoes.ClearSelection();
            _carregando = false;
        }

        private void PintarStatus()
        {
            foreach (DataGridViewRow row in gridPromocoes.Rows)
            {
                var c = row.Cells["Status"]; bool ativa = c.Value?.ToString() == "Ativa";
                c.Style.BackColor = ativa ? Tema.Lavanda : Tema.CoralPastel;
                c.Style.ForeColor = ativa ? Tema.TextoLavanda : Tema.TextoCoral;
            }
        }

        private void SelecionarNaGrade(int id)
        {
            _carregando = true;
            foreach (DataGridViewRow r in gridPromocoes.Rows)
            {
                if (Convert.ToInt32(r.Cells["ID"].Value) == id)
                {
                    gridPromocoes.CurrentCell = r.Cells[1];
                    r.Selected = true;
                    break;
                }
            }
            _carregando = false;
            PreencherDaGrade();
        }

        private void PreencherDaGrade()
        {
            if (_carregando || gridPromocoes.CurrentRow == null || gridPromocoes.SelectedRows.Count == 0) return;
            var p = PromocaoDAO.ObterPorId(Convert.ToInt32(gridPromocoes.CurrentRow.Cells["ID"].Value));
            if (p == null) return;
            _idSel = p.Id;
            txtNomePromocao.Text = p.Nome; txtDescricaoPromocao.Text = p.Descricao;
            dtpDataInicio.Value = p.DataInicio; dtpDataFim.Value = p.DataFim; chkAtiva.Checked = p.Ativa;
            CarregarProdutos();
        }

        private void CarregarProdutos()
        {
            gridProdutosPromo.DataSource = PromocaoDAO.ListarProdutos(_idSel);
            if (gridProdutosPromo.Columns.Contains("pid")) gridProdutosPromo.Columns["pid"].Visible = false;
        }

        private void Limpar()
        {
            _carregando = true;
            _idSel = 0;
            txtNomePromocao.Clear(); txtDescricaoPromocao.Clear(); txtDescontoPercentual.Clear();
            dtpDataInicio.Value = DateTime.Today; dtpDataFim.Value = DateTime.Today.AddDays(7); chkAtiva.Checked = true;
            gridPromocoes.CurrentCell = null;
            gridPromocoes.ClearSelection();
            _carregando = false;
            CarregarProdutos();
            txtNomePromocao.Focus();
        }

        private void Salvar()
        {
            try
            {
                if (txtNomePromocao.Text.Trim() == "")
                { MessageBox.Show("Informe o nome da promoção.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (dtpDataFim.Value.Date < dtpDataInicio.Value.Date)
                { MessageBox.Show("A data final deve ser maior ou igual à data inicial.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                int id = PromocaoDAO.Salvar(new Promocao
                {
                    Id = _idSel,
                    Nome = txtNomePromocao.Text.Trim(),
                    Descricao = txtDescricaoPromocao.Text.Trim(),
                    DataInicio = dtpDataInicio.Value,
                    DataFim = dtpDataFim.Value,
                    Ativa = chkAtiva.Checked
                });
                Carregar(); SelecionarNaGrade(id);
                MessageBox.Show("Promoção salva. Agora vincule os produtos no painel à direita.", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Erro ao salvar promoção: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Encerrar()
        {
            if (_idSel == 0) { MessageBox.Show("Selecione uma promoção."); return; }
            PromocaoDAO.Encerrar(_idSel);
            int id = _idSel; Carregar(); SelecionarNaGrade(id);
        }

        private void Excluir()
        {
            if (_idSel == 0) { MessageBox.Show("Selecione uma promoção."); return; }
            if (MessageBox.Show("Excluir a campanha e todos os produtos vinculados?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            PromocaoDAO.Excluir(_idSel);
            Carregar();
            Limpar();
        }

        // ---- Produtos da promoção ----
        private void AtualizarPrecoNormal()
        {
            _precoNormal = 0;
            if (cmbProdutoPromo.SelectedValue is int pid)
                _precoNormal = ProdutoDAO.ObterPorId(pid)?.PrecoVenda ?? 0;
            AtualizarPreco();
        }

        private void AtualizarPreco()
        {
            if (decimal.TryParse(txtDescontoPercentual.Text, out var pct) && pct >= 0 && pct <= 100)
                lblPrecoCalculado.Text = Math.Round(_precoNormal * (1 - pct / 100m), 2).ToString("C2");
            else
                lblPrecoCalculado.Text = _precoNormal.ToString("C2");
        }

        private void Vincular()
        {
            try
            {
                if (_idSel == 0) { MessageBox.Show("Salve a promoção antes de vincular produtos."); return; }
                if (cmbProdutoPromo.SelectedValue is not int pid) { MessageBox.Show("Selecione um produto."); return; }
                if (!decimal.TryParse(txtDescontoPercentual.Text, out var pct) || pct <= 0 || pct > 100)
                { MessageBox.Show("Informe um desconto entre 0,01 e 100.", "Atenção"); return; }

                var prod = ProdutoDAO.ObterPorId(pid)!;
                decimal precoPromo = Math.Round(prod.PrecoVenda * (1 - pct / 100m), 2);   // preço × (1 − %/100)
                PromocaoDAO.Vincular(_idSel, pid, pct, precoPromo);
                CarregarProdutos();
            }
            catch (Exception ex) { MessageBox.Show("Erro ao vincular produto: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void RemoverProduto()
        {
            if (_idSel == 0 || gridProdutosPromo.CurrentRow == null) { MessageBox.Show("Selecione um item na grade da direita."); return; }
            PromocaoDAO.RemoverProduto(_idSel, Convert.ToInt32(gridProdutosPromo.CurrentRow.Cells["pid"].Value));
            CarregarProdutos();
        }
    }
}
