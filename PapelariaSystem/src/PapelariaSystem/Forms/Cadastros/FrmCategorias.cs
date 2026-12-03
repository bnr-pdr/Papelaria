using System;
using System.Data;
using MySql.Data.MySqlClient;
using PapelariaSystem.DAO;
using PapelariaSystem.UI;

namespace PapelariaSystem.Forms
{
    public class FrmCategorias : Form
    {
        private int _idSel;
        private bool _carregando;

        private readonly TextBox txtNomeCategoria = Controles.Texto("txtNomeCategoria", 230);
        private readonly TextBox txtDescricaoCategoria = Controles.Texto("txtDescricaoCategoria", 310);
        private readonly DataGridView gridCategorias = Controles.Grade("gridCategorias");

        public FrmCategorias()
        {
            Text = "Consultar e Gerenciar Categorias";
            Size = new Size(640, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Tema.FundoPrincipal;
            Font = Tema.FonteNormal;

            var l1 = Controles.Rotulo("Nome da Categoria *", true); l1.Location = new Point(20, 14);
            txtNomeCategoria.Location = new Point(20, 38);

            var l2 = Controles.Rotulo("Descrição", true); l2.Location = new Point(265, 14);
            txtDescricaoCategoria.Location = new Point(265, 38);

            var btnNovaCategoria = Controles.Botao("btnNovaCategoria", "+ Nova", EstiloBotao.Secundario, 95, 34);
            btnNovaCategoria.Location = new Point(20, 78);

            var btnSalvarCategoria = Controles.Botao("btnSalvarCategoria", "Salvar Categoria", EstiloBotao.Primario, 155, 34);
            btnSalvarCategoria.Location = new Point(123, 78);

            var btnExcluirCategoria = Controles.Botao("btnExcluirCategoria", "Excluir", EstiloBotao.Perigo, 100, 34);
            btnExcluirCategoria.Location = new Point(286, 78);

            var btnFechar = Controles.Botao("btnFecharCategorias", "Fechar", EstiloBotao.Secundario, 100, 34);
            btnFechar.Location = new Point(394, 78);
            btnFechar.DialogResult = DialogResult.Cancel;

            gridCategorias.Dock = DockStyle.None;
            gridCategorias.Location = new Point(20, 126);
            gridCategorias.Size = new Size(584, 295);

            Controls.AddRange(new Control[]
            {
                l1, txtNomeCategoria, l2, txtDescricaoCategoria,
                btnNovaCategoria, btnSalvarCategoria, btnExcluirCategoria, btnFechar,
                gridCategorias
            });
            CancelButton = btnFechar;

            btnNovaCategoria.Click += (s, e) => Limpar();
            btnSalvarCategoria.Click += (s, e) => Salvar();
            btnExcluirCategoria.Click += (s, e) => Excluir();
            gridCategorias.CellClick += (s, e) => { if (e.RowIndex >= 0) PreencherDaGrade(); };
            gridCategorias.SelectionChanged += (s, e) => { if (gridCategorias.Focused) PreencherDaGrade(); };

            Load += (s, e) => { Carregar(); Limpar(); };
        }

        private void Carregar()
        {
            _carregando = true;
            gridCategorias.DataSource = CategoriaDAO.Listar();
            if (gridCategorias.Columns.Contains("id"))
            {
                gridCategorias.Columns["id"]!.HeaderText = "ID";
                gridCategorias.Columns["id"]!.FillWeight = 25;
            }
            if (gridCategorias.Columns.Contains("nome"))
            {
                gridCategorias.Columns["nome"]!.HeaderText = "Categoria";
                gridCategorias.Columns["nome"]!.FillWeight = 80;
            }
            if (gridCategorias.Columns.Contains("descricao"))
            {
                gridCategorias.Columns["descricao"]!.HeaderText = "Descrição";
                gridCategorias.Columns["descricao"]!.FillWeight = 130;
            }
            gridCategorias.ClearSelection();
            _carregando = false;
        }

        private void Limpar()
        {
            _carregando = true;
            _idSel = 0;
            txtNomeCategoria.Clear();
            txtDescricaoCategoria.Clear();
            gridCategorias.CurrentCell = null;
            gridCategorias.ClearSelection();
            _carregando = false;
            txtNomeCategoria.Focus();
        }

        private void PreencherDaGrade()
        {
            if (_carregando || gridCategorias.CurrentRow == null || gridCategorias.SelectedRows.Count == 0) return;
            _idSel = Convert.ToInt32(gridCategorias.CurrentRow.Cells["id"].Value);
            txtNomeCategoria.Text = gridCategorias.CurrentRow.Cells["nome"].Value?.ToString() ?? "";
            txtDescricaoCategoria.Text = gridCategorias.CurrentRow.Cells["descricao"].Value?.ToString() ?? "";
        }

        private void Salvar()
        {
            string nome = txtNomeCategoria.Text.Trim();
            if (string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show("Informe o nome da categoria.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (CategoriaDAO.NomeExiste(nome, _idSel))
            {
                MessageBox.Show($"A categoria '{nome}' já está cadastrada.", "Categoria Duplicada",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                CategoriaDAO.Salvar(_idSel, nome, txtDescricaoCategoria.Text.Trim());
                MessageBox.Show("Categoria salva com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Carregar();
                Limpar();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show($"A categoria '{nome}' já existe no banco de dados.", "Categoria Duplicada",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar categoria: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Excluir()
        {
            if (_idSel == 0)
            {
                MessageBox.Show("Selecione uma categoria na lista para excluir.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (CategoriaDAO.PossuiProdutos(_idSel))
            {
                MessageBox.Show("Esta categoria possui produtos vinculados e não pode ser excluída.", "Operação Bloqueada",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Deseja excluir esta categoria?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                CategoriaDAO.Excluir(_idSel);
                Carregar();
                Limpar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir categoria: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
