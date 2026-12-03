using System;
using System.Collections.Generic;
using System.Text;
using PapelariaSystem.DAO;
using PapelariaSystem.Models;
using PapelariaSystem.UI;
using PapelariaSystem.Util;

namespace PapelariaSystem.Forms
{
    public class FrmFornecedoresCompras : FormBase
    {
        private int _idSel;
        private readonly int? _produtoSugerido;

        private readonly TextBox txtRazaoSocial = Controles.Texto("txtRazaoSocial", 300);
        private readonly TextBox txtNomeFantasia = Controles.Texto("txtNomeFantasia", 220);
        private readonly TextBox txtCnpj = Controles.Texto("txtCnpj", 160);
        private readonly TextBox txtTelefoneForn = Controles.Texto("txtTelefoneForn", 140);
        private readonly TextBox txtEmailForn = Controles.Texto("txtEmailForn", 240);
        private readonly TextBox txtContato = Controles.Texto("txtContato", 200);
        private readonly DataGridView gridFornecedores = Controles.Grade("gridFornecedores");
        private readonly DataGridView gridPedidos = Controles.Grade("gridPedidos");

        private readonly Panel pnlAbaFornecedores = new() { Dock = DockStyle.Fill };
        private readonly Panel pnlAbaPedidos = new() { Dock = DockStyle.Fill, Visible = false };
        private readonly Button btnAbaFornecedores, btnAbaPedidos;

        // produtoSugerido: usado pelo botão "+ Pedir" do Dashboard
        public FrmFornecedoresCompras(int? produtoSugerido = null)
            : base("Fornecedores & Pedidos de Compra", "fornecedores")
        {
            if (!GarantirPerfil("ADMIN", "ESTOQUISTA")) return;
            _produtoSugerido = produtoSugerido;

            // ================= Abas =================
            btnAbaFornecedores = Controles.Botao("btnAbaFornecedores", "1. Fornecedores", EstiloBotao.Primario, 190, 36);
            btnAbaPedidos = Controles.Botao("btnAbaPedidos", "2. Pedidos de Compra", EstiloBotao.Secundario, 220, 36);
            var abas = Controles.Linha(); abas.Dock = DockStyle.Top; abas.Padding = new Padding(0, 0, 0, 8);
            abas.Controls.Add(btnAbaFornecedores); abas.Controls.Add(btnAbaPedidos);

            // ================= Aba 1: Fornecedores =================
            var form = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            form.Controls.Add(Controles.Titulo("1. Cadastro e Manutenção de Fornecedores"));
            var l1 = Controles.Linha();
            l1.Controls.Add(Controles.Campo("Razão Social *", txtRazaoSocial));
            l1.Controls.Add(Controles.Campo("Nome Fantasia", txtNomeFantasia));
            l1.Controls.Add(Controles.Campo("CNPJ *", txtCnpj));
            var l2 = Controles.Linha();
            l2.Controls.Add(Controles.Campo("Telefone *", txtTelefoneForn));
            l2.Controls.Add(Controles.Campo("E-mail Comercial", txtEmailForn));
            l2.Controls.Add(Controles.Campo("Contato Responsável", txtContato));
            form.Controls.Add(l1); form.Controls.Add(l2);

            var btnNovoFornecedor = Controles.Botao("btnNovoFornecedor", "+ Novo Fornecedor", EstiloBotao.Primario, 155);
            var btnSalvarFornecedor = Controles.Botao("btnSalvarFornecedor", "Salvar Fornecedor", EstiloBotao.Primario, 155);
            var btnEditarFornecedor = Controles.Botao("btnEditarFornecedor", "Editar Fornecedor", EstiloBotao.Secundario, 155);
            var btnExcluirFornecedor = Controles.Botao("btnExcluirFornecedor", "Excluir Fornecedor", EstiloBotao.Perigo, 155);
            var btnLimparFornecedor = Controles.Botao("btnLimparFornecedor", "Limpar Campos", EstiloBotao.Secundario, 140);
            var btnProdutosFornecedor = Controles.Botao("btnProdutosFornecedor", "Produtos do Fornecedor", EstiloBotao.Secundario, 190);
            var acoes = Controles.Linha();
            acoes.Controls.AddRange(new Control[] { btnNovoFornecedor, btnSalvarFornecedor, btnEditarFornecedor,
                btnExcluirFornecedor, btnLimparFornecedor, btnProdutosFornecedor });
            form.Controls.Add(acoes);

            var cartao = Controles.Cartao(); cartao.Dock = DockStyle.Top; Controles.PreencherCartao(cartao, form);
            pnlAbaFornecedores.Controls.Add(gridFornecedores);  // Fill
            pnlAbaFornecedores.Controls.Add(cartao);

            // ================= Aba 2: Pedidos =================
            var btnNovoPedidoCompra = Controles.Botao("btnNovoPedidoCompra", "+ Novo Pedido Compra", EstiloBotao.Primario, 200);
            var btnConfirmarRecebimento = Controles.Botao("btnConfirmarRecebimento", "Confirmar Recebimento (+Estoque)", EstiloBotao.Sucesso, 280);
            var btnCancelarPedidoCompra = Controles.Botao("btnCancelarPedidoCompra", "Cancelar Pedido", EstiloBotao.Perigo, 160);
            var acoesPed = Controles.Linha(); acoesPed.Dock = DockStyle.Top; acoesPed.Padding = new Padding(0, 0, 0, 8);
            acoesPed.Controls.AddRange(new Control[] { btnNovoPedidoCompra, btnConfirmarRecebimento, btnCancelarPedidoCompra });

            var tituloPed = Controles.Titulo("2. Pedidos de Compra & Reposição de Estoque"); tituloPed.Dock = DockStyle.Top;
            pnlAbaPedidos.Controls.Add(gridPedidos);   // Fill
            pnlAbaPedidos.Controls.Add(acoesPed);
            pnlAbaPedidos.Controls.Add(tituloPed);

            pnlConteudo.Controls.Add(pnlAbaFornecedores);
            pnlConteudo.Controls.Add(pnlAbaPedidos);
            pnlConteudo.Controls.Add(abas);

            // ================= Eventos =================
            btnAbaFornecedores.Click += (s, e) => MostrarAba(true);
            btnAbaPedidos.Click += (s, e) => MostrarAba(false);

            btnNovoFornecedor.Click += (s, e) => Limpar();
            btnLimparFornecedor.Click += (s, e) => Limpar();
            btnSalvarFornecedor.Click += (s, e) => Salvar();
            btnEditarFornecedor.Click += (s, e) => PreencherDaGrade();
            gridFornecedores.CellDoubleClick += (s, e) => PreencherDaGrade();
            btnExcluirFornecedor.Click += (s, e) => Excluir();
            btnProdutosFornecedor.Click += (s, e) => ProdutosDoFornecedor();

            btnNovoPedidoCompra.Click += (s, e) => NovoPedido();
            btnConfirmarRecebimento.Click += (s, e) => ConfirmarRecebimento();
            btnCancelarPedidoCompra.Click += (s, e) => CancelarPedido();
            gridPedidos.DataBindingComplete += (s, e) => PintarStatusPedidos();

            Load += (s, e) =>
            {
                CarregarFornecedores(); Limpar();
                if (_produtoSugerido.HasValue) { MostrarAba(false); BeginInvoke(NovoPedido); }
            };
        }

        // ---------------- Abas ----------------
        private void MostrarAba(bool fornecedores)
        {
            pnlAbaFornecedores.Visible = fornecedores;
            pnlAbaPedidos.Visible = !fornecedores;
            Pintar(btnAbaFornecedores, fornecedores); Pintar(btnAbaPedidos, !fornecedores);
            if (!fornecedores) CarregarPedidos();
        }

        private static void Pintar(Button b, bool ativo)
        {
            b.BackColor = ativo ? Tema.AzulPrimario : Tema.MenuLateral;
            b.ForeColor = ativo ? Color.White : Tema.AzulProfundo;
        }

        // ---------------- Fornecedores ----------------
        private void CarregarFornecedores() => gridFornecedores.DataSource = FornecedorDAO.Listar();

        private void Limpar()
        {
            _idSel = 0;
            foreach (var t in new[] { txtRazaoSocial, txtNomeFantasia, txtCnpj, txtTelefoneForn, txtEmailForn, txtContato }) t.Clear();
            gridFornecedores.CurrentCell = null;
            gridFornecedores.ClearSelection();
            txtRazaoSocial.Focus();
        }

        private void PreencherDaGrade()
        {
            if (gridFornecedores.CurrentRow == null) return;
            var f = FornecedorDAO.ObterPorId(Convert.ToInt32(gridFornecedores.CurrentRow.Cells["ID"].Value));
            if (f == null) return;
            _idSel = f.Id; txtRazaoSocial.Text = f.RazaoSocial; txtNomeFantasia.Text = f.NomeFantasia;
            txtCnpj.Text = f.Cnpj; txtTelefoneForn.Text = f.Telefone; txtEmailForn.Text = f.Email; txtContato.Text = f.ContatoResponsavel;
        }

        private void Salvar()
        {
            try
            {
            if (txtRazaoSocial.Text.Trim() == "" || txtCnpj.Text.Trim() == "" || txtTelefoneForn.Text.Trim() == "")
            { MessageBox.Show("Razão Social, CNPJ e Telefone são obrigatórios.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (FornecedorDAO.CnpjExiste(txtCnpj.Text.Trim(), _idSel))
            { MessageBox.Show("Já existe um fornecedor com este CNPJ.", "Duplicidade"); return; }

            FornecedorDAO.Salvar(new Fornecedor
            {
                Id = _idSel,
                RazaoSocial = txtRazaoSocial.Text.Trim(),
                NomeFantasia = txtNomeFantasia.Text.Trim(),
                Cnpj = txtCnpj.Text.Trim(),
                Telefone = txtTelefoneForn.Text.Trim(),
                Email = txtEmailForn.Text.Trim(),
                ContatoResponsavel = txtContato.Text.Trim()
            });
            MessageBox.Show("Fornecedor salvo.", "Sucesso");
            Limpar(); CarregarFornecedores(); Limpar();
                    }
            catch (Exception ex) { MessageBox.Show("Erro ao salvar fornecedor: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Excluir()
        {
            try
            {
            if (_idSel == 0) { MessageBox.Show("Selecione e edite um fornecedor primeiro."); return; }
            if (FornecedorDAO.PossuiPedidos(_idSel))
            { MessageBox.Show("Este fornecedor possui pedidos de compra e não pode ser excluído.", "Bloqueado"); return; }
            if (MessageBox.Show("Excluir este fornecedor?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            FornecedorDAO.Excluir(_idSel);
            Limpar(); CarregarFornecedores(); Limpar();
                    }
            catch (Exception ex) { MessageBox.Show("Erro ao excluir fornecedor: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ProdutosDoFornecedor()
        {
            if (_idSel == 0) { MessageBox.Show("Selecione e edite um fornecedor primeiro."); return; }
            using var f = new FrmProdutosFornecedor(_idSel, txtRazaoSocial.Text);
            f.ShowDialog(this);
        }

        // ---------------- Pedidos ----------------
        private void CarregarPedidos()
        {
            gridPedidos.DataSource = PedidoCompraDAO.Listar();
            if (gridPedidos.Columns.Contains("Valor Total")) gridPedidos.Columns["Valor Total"].DefaultCellStyle.Format = "C2";
        }

        private void PintarStatusPedidos()
        {
            foreach (DataGridViewRow row in gridPedidos.Rows)
            {
                var c = row.Cells["Status"];
                switch (c.Value?.ToString())
                {
                    case "ABERTO": c.Style.BackColor = Tema.Lavanda; c.Style.ForeColor = Tema.TextoLavanda; break;
                    case "RECEBIDO": c.Style.BackColor = Tema.VerdeMenta; c.Style.ForeColor = Tema.TextoVerde; break;
                    case "CANCELADO": c.Style.BackColor = Tema.CoralPastel; c.Style.ForeColor = Tema.TextoCoral; break;
                }
            }
        }

        private void NovoPedido()
        {
            using var f = new FrmNovoPedidoCompra(_produtoSugerido);
            if (f.ShowDialog(this) != DialogResult.OK) return;
            try { PedidoCompraDAO.Criar(f.Resultado!); CarregarPedidos(); }
            catch (Exception ex) { MessageBox.Show("Erro ao criar pedido: " + ex.Message); }
        }

        private (int id, string status)? PedidoSelecionado()
        {
            if (gridPedidos.CurrentRow == null) { MessageBox.Show("Selecione um pedido."); return null; }
            return (Convert.ToInt32(gridPedidos.CurrentRow.Cells["Pedido"].Value),
                    gridPedidos.CurrentRow.Cells["Status"].Value?.ToString() ?? "");
        }

        private void ConfirmarRecebimento()
        {
            var p = PedidoSelecionado(); if (p == null) return;
            if (p.Value.status != "ABERTO") { MessageBox.Show("Apenas pedidos ABERTOS podem ser recebidos."); return; }
            if (MessageBox.Show($"Confirmar o recebimento do pedido #{p.Value.id}? O estoque será atualizado.",
                "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                PedidoCompraDAO.ConfirmarRecebimento(p.Value.id, Sessao.Id);
                MessageBox.Show("Recebimento confirmado e estoque atualizado.", "Sucesso");
                CarregarPedidos();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro"); }
        }

        private void CancelarPedido()
        {
            var p = PedidoSelecionado(); if (p == null) return;
            if (p.Value.status != "ABERTO") { MessageBox.Show("Apenas pedidos ABERTOS podem ser cancelados."); return; }
            if (MessageBox.Show($"Cancelar o pedido #{p.Value.id}?", "Confirmação", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            PedidoCompraDAO.Cancelar(p.Value.id);
            CarregarPedidos();
        }
    }
}