using System;
using System.Collections.Generic;
using System.Text;
using PapelariaSystem.DAO;
using PapelariaSystem.Models;
using PapelariaSystem.UI;
using PapelariaSystem.Util;

namespace PapelariaSystem.Forms
{
    public class FrmUsuarios : FormBase
    {
        private int _idSel;
        private bool _carregando;

        private readonly TextBox txtNomeUsuario = Controles.Texto("txtNomeUsuario", 280);
        private readonly TextBox txtLoginUsuario = Controles.Texto("txtLoginUsuario", 180);
        private readonly TextBox txtNovaSenha = Controles.Texto("txtNovaSenha", 200, true);
        private readonly ComboBox cmbPerfil = Controles.Combo("cmbPerfil", 170);
        private readonly CheckBox chkAtivo = new()
        {
            Name = "chkAtivo",
            Text = "Ativo (liberado)",
            Checked = true,
            AutoSize = true,
            ForeColor = Tema.AzulProfundo,
            Font = Tema.FonteNormal,
            Margin = new Padding(0, 6, 0, 0)
        };
        private readonly TextBox txtBuscaUsuario = Controles.Texto("txtBuscaUsuario", 300);
        private readonly DataGridView gridUsuarios = Controles.Grade("gridUsuarios");

        public FrmUsuarios() : base("Administração de Usuários (FrmUsuarios) [Acesso Restrito: ADMIN]", "usuarios")
        {
            if (!GarantirPerfil("ADMIN")) return;

            cmbPerfil.Items.AddRange(new object[] { "ADMIN", "VENDEDOR", "ESTOQUISTA" });
            cmbPerfil.SelectedIndex = 1;

            // ---- Cartão do formulário ----
            var form = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };

            var cab = Controles.Linha();
            cab.Controls.Add(Controles.Titulo("Cadastro e Modificação de Colaboradores"));
            cab.Controls.Add(new Label
            {
                Text = " Acesso Restrito: ADMIN ",
                AutoSize = true,
                UseMnemonic = false,
                BackColor = Tema.Lavanda,
                ForeColor = Tema.TextoLavanda,
                Font = Tema.FonteNegrito,
                Margin = new Padding(12, 6, 0, 0)
            });
            form.Controls.Add(cab);

            var l1 = Controles.Linha();
            l1.Controls.Add(Controles.Campo("Nome Completo *", txtNomeUsuario));
            l1.Controls.Add(Controles.Campo("Login Único *", txtLoginUsuario));
            l1.Controls.Add(Controles.Campo("Nova Senha (SHA-256)", txtNovaSenha));
            l1.Controls.Add(Controles.Campo("Perfil *", cmbPerfil));
            l1.Controls.Add(Controles.Campo("Situação *", chkAtivo));
            form.Controls.Add(l1);

            var btnNovoUsuario = Controles.Botao("btnNovoUsuario", "+ Novo Usuário", EstiloBotao.Primario, 160);
            var btnSalvarUsuario = Controles.Botao("btnSalvarUsuario", "Salvar Alterações", EstiloBotao.Primario, 170);
            var btnRedefinirSenha = Controles.Botao("btnRedefinirSenha", "Redefinir Senha", EstiloBotao.Promo, 160);
            var btnAlternarStatusUsuario = Controles.Botao("btnAlternarStatusUsuario", "Ativar / Inativar Conta", EstiloBotao.Secundario, 200);
            var btnExcluirUsuario = Controles.Botao("btnExcluirUsuario", "Excluir Usuário", EstiloBotao.Perigo, 160);
            var acoes = Controles.Linha();
            acoes.Controls.AddRange(new Control[] { btnNovoUsuario, btnSalvarUsuario, btnRedefinirSenha, btnAlternarStatusUsuario, btnExcluirUsuario });
            form.Controls.Add(acoes);

            var cartao = Controles.Cartao(); cartao.Dock = DockStyle.Top; Controles.PreencherCartao(cartao, form);

            // ---- Pesquisa ----
            var btnPesquisarUsuario = Controles.Botao("btnPesquisarUsuario", "Pesquisar", EstiloBotao.Primario, 110, 28);
            var pesquisa = Controles.Linha(); pesquisa.Dock = DockStyle.Top; pesquisa.Padding = new Padding(0, 4, 0, 8);
            pesquisa.Controls.Add(Controles.Rotulo("Buscar por Nome ou Login:", true));
            pesquisa.Controls.Add(txtBuscaUsuario); pesquisa.Controls.Add(btnPesquisarUsuario);

            pnlConteudo.Controls.Add(gridUsuarios);   // Fill
            pnlConteudo.Controls.Add(pesquisa);
            pnlConteudo.Controls.Add(cartao);

            // ---- Eventos ----
            btnNovoUsuario.Click += (s, e) => Limpar();
            btnSalvarUsuario.Click += (s, e) => Salvar();
            btnRedefinirSenha.Click += (s, e) => RedefinirSenha();
            btnAlternarStatusUsuario.Click += (s, e) => AlternarStatus();
            btnExcluirUsuario.Click += (s, e) => Excluir();
            btnPesquisarUsuario.Click += (s, e) => { Carregar(); Limpar(); };
            gridUsuarios.CellClick += (s, e) => { if (e.RowIndex >= 0) PreencherDaGrade(); };
            gridUsuarios.SelectionChanged += (s, e) => { if (gridUsuarios.Focused) PreencherDaGrade(); };
            gridUsuarios.DataBindingComplete += (s, e) => Pintar();

            Load += (s, e) => { Carregar(); Limpar(); };
        }

        private void Carregar()
        {
            _carregando = true;
            gridUsuarios.DataSource = UsuarioDAO.Listar(txtBuscaUsuario.Text.Trim());
            gridUsuarios.ClearSelection();
            _carregando = false;
        }

        private void Pintar()
        {
            foreach (DataGridViewRow row in gridUsuarios.Rows)
            {
                var st = row.Cells["Status"]; bool ativo = st.Value?.ToString() == "Ativo";
                st.Style.BackColor = ativo ? Tema.VerdeMenta : Tema.CoralPastel;
                st.Style.ForeColor = ativo ? Tema.TextoVerde : Tema.TextoCoral;

                var pf = row.Cells["Perfil"];
                if (pf.Value?.ToString() == "ADMIN") { pf.Style.BackColor = Tema.Lavanda; pf.Style.ForeColor = Tema.TextoLavanda; }
            }
        }

        private void PreencherDaGrade()
        {
            if (_carregando || gridUsuarios.CurrentRow == null || gridUsuarios.SelectedRows.Count == 0) return;
            var u = UsuarioDAO.ObterPorId(Convert.ToInt32(gridUsuarios.CurrentRow.Cells["ID"].Value));
            if (u == null) return;
            _idSel = u.Id;
            txtNomeUsuario.Text = u.Nome; txtLoginUsuario.Text = u.Login;
            cmbPerfil.SelectedItem = u.Perfil; chkAtivo.Checked = u.Ativo;
            txtNovaSenha.Clear();
        }

        private void Limpar()
        {
            _carregando = true;
            _idSel = 0;
            txtNomeUsuario.Clear(); txtLoginUsuario.Clear(); txtNovaSenha.Clear();
            cmbPerfil.SelectedIndex = 1; chkAtivo.Checked = true;
            gridUsuarios.CurrentCell = null;
            gridUsuarios.ClearSelection();
            _carregando = false;
            txtNomeUsuario.Focus();
        }

        private void Salvar()
        {
            try
            {
                string nome = txtNomeUsuario.Text.Trim(), login = txtLoginUsuario.Text.Trim();
                if (nome == "" || login == "" || cmbPerfil.SelectedItem == null)
                { MessageBox.Show("Preencha nome, login e perfil.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (_idSel == 0 && txtNovaSenha.Text == "")
                { MessageBox.Show("Informe a senha do novo usuário.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (_idSel == Sessao.Id && _idSel != 0 && !chkAtivo.Checked)
                { MessageBox.Show("Você não pode inativar a própria conta.", "Atenção"); return; }
                if (UsuarioDAO.LoginExiste(login, _idSel))
                { MessageBox.Show("Este login já está em uso.", "Duplicidade"); return; }

                UsuarioDAO.Salvar(new Usuario
                {
                    Id = _idSel,
                    Nome = nome,
                    Login = login,
                    Perfil = cmbPerfil.SelectedItem!.ToString()!,
                    Ativo = chkAtivo.Checked
                }, txtNovaSenha.Text);

                MessageBox.Show("Usuário salvo.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Carregar();
                Limpar();
            }
            catch (Exception ex) { MessageBox.Show("Erro ao salvar usuário: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void RedefinirSenha()
        {
            if (_idSel == 0) { MessageBox.Show("Selecione um usuário na grade."); return; }
            if (txtNovaSenha.Text == "") { MessageBox.Show("Digite a nova senha no campo 'Nova Senha'."); return; }
            var conf = Dialogo.Pedir("Redefinir Senha", "Digite a nova senha novamente para confirmar:");
            if (conf == null) return;
            if (conf != txtNovaSenha.Text) { MessageBox.Show("As senhas não conferem.", "Atenção"); return; }
            UsuarioDAO.RedefinirSenha(_idSel, txtNovaSenha.Text);
            txtNovaSenha.Clear();
            MessageBox.Show("Senha redefinida.", "Sucesso");
        }

        private void AlternarStatus()
        {
            if (_idSel == 0) { MessageBox.Show("Selecione um usuário na grade."); return; }
            if (_idSel == Sessao.Id) { MessageBox.Show("Você não pode inativar a própria conta."); return; }
            UsuarioDAO.AlternarStatus(_idSel);
            int id = _idSel; Carregar();
            foreach (DataGridViewRow r in gridUsuarios.Rows)
                if (Convert.ToInt32(r.Cells["ID"].Value) == id) { gridUsuarios.CurrentCell = r.Cells[1]; PreencherDaGrade(); break; }
        }

        private void Excluir()
        {
            try
            {
                if (_idSel == 0) { MessageBox.Show("Selecione um usuário na grade."); return; }
                if (_idSel == Sessao.Id) { MessageBox.Show("Não é possível excluir o usuário logado."); return; }
                if (UsuarioDAO.PossuiVinculos(_idSel))
                { MessageBox.Show("Este usuário possui vendas/movimentações. Use 'Ativar / Inativar Conta'.", "Bloqueado"); return; }
                if (MessageBox.Show("Excluir este usuário?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                UsuarioDAO.Excluir(_idSel);
                Carregar();
                Limpar();
            }
            catch (Exception ex) { MessageBox.Show("Erro ao excluir usuário: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
