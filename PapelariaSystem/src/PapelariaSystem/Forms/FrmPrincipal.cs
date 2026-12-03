using System;
using System.Collections.Generic;
using System.Text;
using PapelariaSystem.DAO;
using PapelariaSystem.UI;
using PapelariaSystem.Util;

namespace PapelariaSystem.Forms
{
    public class FrmPrincipal : FormBase
    {
        private readonly Label lblFaturamento = new(), lblVendas = new(), lblBaixo = new(), lblPromo = new();
        private readonly DataGridView gridEstoqueBaixo = Controles.Grade("gridEstoqueBaixo");

        public FrmPrincipal() : base("Painel Principal (FrmPrincipal)", "dashboard")
        {
            bool podePdv = Sessao.Perfil is "ADMIN" or "VENDEDOR";

            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.F2 && podePdv)
                    Navegador.Ir(new FrmPDV());
            };

            // ---- Estrutura (de baixo para cima, por causa do Dock) ----
            var cartaoGrade = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Cartao, Padding = new Padding(12) };
            var btnSolicitarReposicao = Controles.Botao("btnSolicitarReposicao", "+ Pedir Reposição", EstiloBotao.Primario, 160, 32);
            btnSolicitarReposicao.Dock = DockStyle.Bottom;
            btnSolicitarReposicao.Visible = Sessao.Perfil is "ADMIN" or "ESTOQUISTA";
            btnSolicitarReposicao.Click += (s, e) =>
            {
                int? produtoId = gridEstoqueBaixo.CurrentRow != null && gridEstoqueBaixo.Columns.Contains("id")
                    ? Convert.ToInt32(gridEstoqueBaixo.CurrentRow.Cells["id"].Value)
                    : null;
                Navegador.Ir(new FrmFornecedoresCompras(produtoId));
            };
            var tituloGrade = Controles.Rotulo("Produtos com Estoque Baixo", true); tituloGrade.Dock = DockStyle.Top;
            cartaoGrade.Controls.Add(gridEstoqueBaixo);
            cartaoGrade.Controls.Add(btnSolicitarReposicao);
            cartaoGrade.Controls.Add(tituloGrade);

            // Atalhos operacionais filtrados pelo perfil do usuário
            var atalhos = Controles.Linha(); atalhos.Dock = DockStyle.Top; atalhos.Padding = new Padding(0, 4, 0, 6);
            if (Sessao.Perfil == "ADMIN")
            {
                Atalho(atalhos, "btnAtalhoPdv", "Abrir Frente de Caixa (PDV - F2)", EstiloBotao.Primario, () => new FrmPDV());
                Atalho(atalhos, "btnAtalhoNovoProduto", "Cadastrar Novo Produto", EstiloBotao.Secundario, () => new FrmProdutos());
                Atalho(atalhos, "btnAtalhoMovimentarEstoque", "Movimentar Estoque", EstiloBotao.Secundario, () => new FrmProdutos());
                Atalho(atalhos, "btnAtalhoClientes", "Consultar / Cadastrar Cliente", EstiloBotao.Secundario, () => new FrmClientes());
                Atalho(atalhos, "btnAtalhoRelatorios", "Relatório de Vendas", EstiloBotao.Secundario, () => new FrmRelatorios());
            }
            else if (Sessao.Perfil == "VENDEDOR")
            {
                Atalho(atalhos, "btnAtalhoPdv", "Abrir Frente de Caixa (PDV - F2)", EstiloBotao.Primario, () => new FrmPDV());
                Atalho(atalhos, "btnAtalhoProdutos", "Consultar Produtos & Estoque", EstiloBotao.Secundario, () => new FrmProdutos());
                Atalho(atalhos, "btnAtalhoClientes", "Consultar / Cadastrar Cliente", EstiloBotao.Secundario, () => new FrmClientes());
                Atalho(atalhos, "btnAtalhoRelatorios", "Relatório de Vendas", EstiloBotao.Secundario, () => new FrmRelatorios());
            }
            else if (Sessao.Perfil == "ESTOQUISTA")
            {
                Atalho(atalhos, "btnAtalhoNovoProduto", "Cadastrar Novo Produto", EstiloBotao.Primario, () => new FrmProdutos());
                Atalho(atalhos, "btnAtalhoMovimentarEstoque", "Movimentar Estoque", EstiloBotao.Secundario, () => new FrmProdutos());
                Atalho(atalhos, "btnAtalhoFornecedores", "Fornecedores & Compras", EstiloBotao.Secundario, () => new FrmFornecedoresCompras());
                Atalho(atalhos, "btnAtalhoNovoPedido", "Novo Pedido de Compra", EstiloBotao.Secundario, () => new FrmFornecedoresCompras(0));
            }

            // KPIs
            var kpis = Controles.Linha(); kpis.Dock = DockStyle.Top;
            if (Sessao.Perfil != "ESTOQUISTA")
            {
                kpis.Controls.Add(Kpi("Faturamento Hoje", lblFaturamento, Tema.Cartao, Tema.AzulProfundo));
                kpis.Controls.Add(Kpi("Vendas Realizadas", lblVendas, Tema.VerdeMenta, Tema.TextoVerde));
            }
            kpis.Controls.Add(Kpi("Alerta Estoque Baixo", lblBaixo, Tema.CoralPastel, Tema.TextoCoral));
            if (Sessao.Perfil != "ESTOQUISTA")
            {
                kpis.Controls.Add(Kpi("Promoções Ativas", lblPromo, Tema.Lavanda, Tema.TextoLavanda));
            }

            // Cabeçalho
            var topo = new Panel { Dock = DockStyle.Top, Height = 42 };
            var titulo = Controles.Titulo($"Visão Geral da Papelaria — {Sessao.Nome} ({Sessao.Perfil})");
            titulo.Location = new Point(0, 0);
            topo.Controls.Add(titulo);

            if (podePdv)
            {
                var dicaF2 = new Label
                {
                    Text = "Atalho: pressione F2 para abrir o PDV",
                    AutoSize = true,
                    ForeColor = Tema.TextoComum,
                    Font = Tema.FonteNormal,
                    Dock = DockStyle.Right,
                    TextAlign = ContentAlignment.MiddleRight,
                    Padding = new Padding(0, 8, 4, 0)
                };
                topo.Controls.Add(dicaF2);
            }

            pnlConteudo.Controls.Add(cartaoGrade);   // Fill
            pnlConteudo.Controls.Add(atalhos);
            pnlConteudo.Controls.Add(kpis);
            pnlConteudo.Controls.Add(topo);

            Load += (s, e) => CarregarIndicadores();
        }

        private void Atalho(FlowLayoutPanel host, string nome, string texto, EstiloBotao est, Func<Form> criar)
        {
            var b = Controles.Botao(nome, texto, est, 215, 40);
            b.Margin = new Padding(0, 0, 12, 10);
            b.Click += (s, e) => Navegador.Ir(criar());
            host.Controls.Add(b);
        }

        private static Panel Kpi(string titulo, Label valor, Color fundo, Color texto)
        {
            var p = new Panel { Size = new Size(215, 95), BackColor = fundo, Margin = new Padding(0, 0, 12, 12), Padding = new Padding(12) };
            var t = new Label { Text = titulo, Dock = DockStyle.Top, Height = 24, ForeColor = texto, Font = Tema.FonteNegrito };
            valor.Dock = DockStyle.Fill; valor.Font = Tema.FonteKpi; valor.ForeColor = texto; valor.Text = "0";
            p.Controls.Add(valor); p.Controls.Add(t);
            return p;
        }

        private void CarregarIndicadores()
        {
            lblFaturamento.Text = VendaDAO.FaturamentoHoje().ToString("C2");
            lblVendas.Text = VendaDAO.QuantidadeHoje().ToString();
            lblPromo.Text = PromocaoDAO.QuantidadeAtivas().ToString();
            var baixo = ProdutoDAO.ListarEstoqueBaixo();
            lblBaixo.Text = baixo.Rows.Count.ToString();
            gridEstoqueBaixo.DataSource = baixo;
            if (gridEstoqueBaixo.Columns.Contains("id")) gridEstoqueBaixo.Columns["id"].Visible = false;
        }
    }
}
