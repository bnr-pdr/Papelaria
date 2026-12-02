using System;
using System.Collections.Generic;
using System.Text;
using PapelariaSystem.DAO;
using PapelariaSystem.UI;
using PapelariaSystem.Util;

namespace PapelariaSystem.Forms
{
    public class FrmLogin : Form
    {
        private readonly TextBox txtLogin = Controles.Texto("txtLogin", 340);
        private readonly TextBox txtSenha = Controles.Texto("txtSenha", 240, true);

        public FrmLogin()
        {
            Text = "Papelaria System — Login de Usuário (FrmLogin)";
            Size = new Size(880, 520);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.FundoPrincipal;
            Font = Tema.FonteNormal;

            // Painel esquerdo (identidade)
            var esquerda = new Panel { Dock = DockStyle.Left, Width = 340, BackColor = Tema.MenuLateral, Padding = new Padding(30) };
            esquerda.Controls.Add(new Label
            {
                Text = "Sistema Integrado de Gestão Comercial, Controle de Estoque e Ponto de Venda.\n\n" +
                       "Banco Alvo: MySQL (papelaria_db)\nPerfis: ADMIN • VENDEDOR • ESTOQUISTA",
                Dock = DockStyle.Top,
                Height = 170,
                ForeColor = Tema.TextoComum
            });
            esquerda.Controls.Add(new Label
            {
                Text = "Papelaria &\nEscritório",
                Dock = DockStyle.Top,
                Height = 100,
                UseMnemonic = false,
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Tema.AzulProfundo
            });

            // Cartão branco do formulário
            var cartao = new Panel { BackColor = Tema.Cartao, Size = new Size(460, 340), Location = new Point(375, 70) };

            var titulo = new Label
            {
                Text = "Acesso ao Sistema",
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = Tema.AzulProfundo,
                AutoSize = true,
                Location = new Point(25, 20)
            };
            var sub = new Label
            {
                Text = "Informe suas credenciais cadastradas:",
                ForeColor = Tema.TextoComum,
                AutoSize = true,
                Location = new Point(25, 55)
            };

            var lblLogin = Controles.Rotulo("Login do Usuário *", true); lblLogin.Location = new Point(25, 95);
            txtLogin.Location = new Point(25, 120);
            var lblSenha = Controles.Rotulo("Senha *", true); lblSenha.Location = new Point(25, 160);
            txtSenha.Location = new Point(25, 185);

            var btnAlternarSenha = Controles.Botao("btnAlternarSenha", "Mostrar", EstiloBotao.Secundario, 90, 27);
            btnAlternarSenha.Location = new Point(275, 184);
            btnAlternarSenha.Click += (s, e) =>
            {
                txtSenha.UseSystemPasswordChar = !txtSenha.UseSystemPasswordChar;
                btnAlternarSenha.Text = txtSenha.UseSystemPasswordChar ? "Mostrar" : "Ocultar";
            };

            var btnEntrarSistema = Controles.Botao("btnEntrarSistema", "Entrar no Sistema", EstiloBotao.Primario, 210, 42);
            btnEntrarSistema.Location = new Point(25, 250);
            btnEntrarSistema.Click += (s, e) => Entrar();

            var btnSairSistema = Controles.Botao("btnSairSistema", "Sair", EstiloBotao.Perigo, 110, 42);
            btnSairSistema.Location = new Point(245, 250);
            btnSairSistema.Click += (s, e) => Application.Exit();

            cartao.Controls.AddRange(new Control[] { titulo, sub, lblLogin, txtLogin, lblSenha, txtSenha,
                btnAlternarSenha, btnEntrarSistema, btnSairSistema });

            Controls.Add(cartao);
            Controls.Add(esquerda);
            AcceptButton = btnEntrarSistema;
            Shown += (s, e) => txtLogin.Focus();
        }

        private void Entrar()
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Informe login e senha.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var u = UsuarioDAO.Autenticar(txtLogin.Text.Trim(), txtSenha.Text);
                if (u == null)
                {
                    MessageBox.Show("Login ou senha inválidos, ou usuário inativo.", "Acesso negado",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Sessao.Id = u.Id; Sessao.Nome = u.Nome; Sessao.Perfil = u.Perfil;
                Navegador.Ir(new FrmPrincipal());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar ao banco: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
