using System;
using System.Collections.Generic;
using System.Text;
using PapelariaSystem.DAO;
using PapelariaSystem.Models;
using PapelariaSystem.UI;

namespace PapelariaSystem.Forms
{
    public class FrmClientes : FormBase
    {
        private int _idSel;
        private readonly TextBox txtNomeCliente = Controles.Texto("txtNomeCliente", 300);
        private readonly TextBox txtCpfCnpj = Controles.Texto("txtCpfCnpj", 170);
        private readonly TextBox txtTelefone = Controles.Texto("txtTelefone", 150);
        private readonly TextBox txtEmail = Controles.Texto("txtEmail", 240);
        private readonly TextBox txtEndereco = Controles.Texto("txtEndereco", 480);
        private readonly TextBox txtBuscaCliente = Controles.Texto("txtBuscaCliente", 300);
        private readonly DataGridView gridClientes = Controles.Grade("gridClientes");

        public FrmClientes() : base("Gerenciamento de Clientes (FrmClientes)", "clientes")
        {
            if (!GarantirPerfil("ADMIN", "VENDEDOR")) return;

            var form = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            form.Controls.Add(Controles.Titulo("Dados Cadastrais do Cliente (Pessoa Física ou Jurídica)"));
            var l1 = Controles.Linha();
            l1.Controls.Add(Controles.Campo("Nome Completo / Razão Social *", txtNomeCliente));
            l1.Controls.Add(Controles.Campo("CPF ou CNPJ *", txtCpfCnpj));
            l1.Controls.Add(Controles.Campo("Telefone", txtTelefone));
            l1.Controls.Add(Controles.Campo("E-mail", txtEmail));
            var l2 = Controles.Linha();
            l2.Controls.Add(Controles.Campo("Endereço Completo", txtEndereco));
            form.Controls.Add(l1); form.Controls.Add(l2);

            var btnNovoCliente = Controles.Botao("btnNovoCliente", "+ Novo Cliente", EstiloBotao.Primario);
            var btnSalvarCliente = Controles.Botao("btnSalvarCliente", "Salvar Cliente", EstiloBotao.Primario);
            var btnEditarCliente = Controles.Botao("btnEditarCliente", "Editar Selecionado", EstiloBotao.Secundario, 170);
            var btnExcluirCliente = Controles.Botao("btnExcluirCliente", "Excluir Cliente", EstiloBotao.Perigo);
            var btnLimparCliente = Controles.Botao("btnLimparCliente", "Limpar Campos", EstiloBotao.Secundario, 140);
            var acoes = Controles.Linha();
            acoes.Controls.AddRange(new Control[] { btnNovoCliente, btnSalvarCliente, btnEditarCliente, btnExcluirCliente, btnLimparCliente });
            form.Controls.Add(acoes);

            var cartao = Controles.Cartao(); cartao.Dock = DockStyle.Top; Controles.PreencherCartao(cartao, form);

            var btnPesquisarCliente = Controles.Botao("btnPesquisarCliente", "Pesquisar", EstiloBotao.Primario, 110, 28);
            var btnListarTodosClientes = Controles.Botao("btnListarTodosClientes", "Listar Todos", EstiloBotao.Secundario, 120, 28);
            var pesquisa = Controles.Linha(); pesquisa.Dock = DockStyle.Top; pesquisa.Padding = new Padding(0, 4, 0, 8);
            pesquisa.Controls.AddRange(new Control[] { txtBuscaCliente, btnPesquisarCliente, btnListarTodosClientes });

            pnlConteudo.Controls.Add(gridClientes);
            pnlConteudo.Controls.Add(pesquisa);
            pnlConteudo.Controls.Add(cartao);

            btnNovoCliente.Click += (s, e) => Limpar();
            btnLimparCliente.Click += (s, e) => Limpar();
            btnSalvarCliente.Click += (s, e) => Salvar();
            btnEditarCliente.Click += (s, e) => PreencherDaGrade();
            btnExcluirCliente.Click += (s, e) => Excluir();
            btnPesquisarCliente.Click += (s, e) => Carregar();
            btnListarTodosClientes.Click += (s, e) => { txtBuscaCliente.Clear(); Carregar(); };
            gridClientes.CellDoubleClick += (s, e) => PreencherDaGrade();

            Load += (s, e) => { Carregar(); Limpar(); };
        }

        private void Carregar() => gridClientes.DataSource = ClienteDAO.Listar(txtBuscaCliente.Text.Trim());

        private void Limpar()
        {
            _idSel = 0;
            foreach (var t in new[] { txtNomeCliente, txtCpfCnpj, txtTelefone, txtEmail, txtEndereco }) t.Clear();
            gridClientes.CurrentCell = null;
            gridClientes.ClearSelection();
            txtNomeCliente.Focus();
        }

        private void PreencherDaGrade()
        {
            if (gridClientes.CurrentRow == null) return;
            var c = ClienteDAO.ObterPorId(Convert.ToInt32(gridClientes.CurrentRow.Cells["ID"].Value));
            if (c == null) return;
            _idSel = c.Id; txtNomeCliente.Text = c.Nome; txtCpfCnpj.Text = c.CpfCnpj;
            txtTelefone.Text = c.Telefone; txtEmail.Text = c.Email; txtEndereco.Text = c.Endereco;
        }

        private void Salvar()
        {
            try
            {
            if (string.IsNullOrWhiteSpace(txtNomeCliente.Text) || string.IsNullOrWhiteSpace(txtCpfCnpj.Text))
            { MessageBox.Show("Nome e CPF/CNPJ são obrigatórios.", "Atenção"); return; }

            if (ClienteDAO.CpfCnpjExiste(txtCpfCnpj.Text.Trim(), _idSel))
            { MessageBox.Show("Já existe um cliente com este CPF/CNPJ.", "Duplicidade"); return; }

            ClienteDAO.Salvar(new Cliente
            {
                Id = _idSel,
                Nome = txtNomeCliente.Text.Trim(),
                CpfCnpj = txtCpfCnpj.Text.Trim(),
                Telefone = txtTelefone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Endereco = txtEndereco.Text.Trim()
            });
            MessageBox.Show("Cliente salvo.", "Sucesso");
            Limpar(); Carregar();
                    }
            catch (Exception ex) { MessageBox.Show("Erro ao salvar cliente: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Excluir()
        {
            try
            {
            if (_idSel == 0) { MessageBox.Show("Selecione e edite um cliente primeiro."); return; }
            if (MessageBox.Show("Excluir este cliente? As vendas antigas serão mantidas sem cliente.",
                "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            ClienteDAO.Excluir(_idSel);
            Limpar(); Carregar();
                    }
            catch (Exception ex) { MessageBox.Show("Erro ao excluir cliente: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}