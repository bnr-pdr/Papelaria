using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PapelariaSystem.Forms;
using PapelariaSystem.Util;

namespace PapelariaSystem.UI
{
    public class FormBase : Form
    {
        protected Panel pnlMenu = new();
        protected Panel pnlConteudo = new();
        private readonly string _menuAtivo;

        public FormBase(string tituloJanela, string menuAtivo)
        {
            _menuAtivo = menuAtivo;
            Text = "Papelaria System — " + tituloJanela;
            Size = new Size(1280, 780);
            MinimumSize = new Size(1100, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.FundoPrincipal;
            Font = Tema.FonteNormal;
            DoubleBuffered = true;

            pnlConteudo.Dock = DockStyle.Fill;
            pnlConteudo.Padding = new Padding(20);
            pnlConteudo.BackColor = Tema.FundoPrincipal;

            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Width = 240;
            pnlMenu.BackColor = Tema.MenuLateral;
            pnlMenu.Padding = new Padding(10, 14, 10, 10);

            Controls.Add(pnlConteudo);   // Fill primeiro
            Controls.Add(pnlMenu);       // Left depois
            MontarMenu();
        }

        protected bool GarantirPerfil(params string[] perfisPermitidos)
        {
            if (perfisPermitidos.Contains(Sessao.Perfil))
                return true;

            Load += (s, e) => BeginInvoke(() => Navegador.Ir(new FrmPrincipal()));
            return false;
        }

        private void MontarMenu()
        {
            var titulo = new Label
            {
                Text = "Menu Lateral",
                Dock = DockStyle.Top,
                Height = 40,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Tema.AzulProfundo
            };

            var sair = Controles.Botao("btnSairUsuario", "Sair / Trocar Usuário", EstiloBotao.Perigo, 218, 40);
            sair.Dock = DockStyle.Bottom;
            sair.Click += (s, e) => { Sessao.Limpar(); Navegador.Ir(new FrmLogin()); };

            var lista = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };

            //        nome do botão          rótulo                    chave          ADMIN  VEND   ESTOQ
            Item(lista, "btnMenuDashboard", "Dashboard", "dashboard", true, true, true, () => new FrmPrincipal());
            Item(lista, "btnMenuPdv", "Frente de Caixa (PDV)", "pdv", true, true, false, () => new FrmPDV());
            Item(lista, "btnMenuProdutos", "Produtos & Estoque", "produtos", true, true, true, () => new FrmProdutos());
            Item(lista, "btnMenuClientes", "Clientes", "clientes", true, true, false, () => new FrmClientes());
            Item(lista, "btnMenuFornecedores", "Fornecedores & Compras", "fornecedores", true, false, true, () => new FrmFornecedoresCompras());
            Item(lista, "btnMenuPromocoes", "Promoções", "promocoes", true, false, false, () => new FrmPromocoes());
            Item(lista, "btnMenuRelatorios", "Histórico & Relatórios", "relatorios", true, true, false, () => new FrmRelatorios());
            Item(lista, "btnMenuUsuarios", "Administração (Usuários)", "usuarios", true, false, false, () => new FrmUsuarios());

            pnlMenu.Controls.Add(lista);
            pnlMenu.Controls.Add(sair);
            pnlMenu.Controls.Add(titulo);
        }

        private void Item(FlowLayoutPanel host, string nome, string rotulo, string chave,
                          bool admin, bool vendedor, bool estoquista, Func<Form> criar)
        {
            bool liberado = Sessao.Perfil switch
            {
                "ADMIN" => admin,
                "VENDEDOR" => vendedor,
                "ESTOQUISTA" => estoquista,
                _ => false
            };
            if (!liberado) return;

            bool ativo = chave == _menuAtivo;
            var b = Controles.Botao(nome, (ativo ? ">  " : "•  ") + rotulo,
                ativo ? EstiloBotao.Primario : EstiloBotao.Secundario, 218, 40);
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Click += (s, e) => { if (!ativo) Navegador.Ir(criar()); };
            host.Controls.Add(b);
        }
    }
}
