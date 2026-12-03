using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Globalization;
using System.Text;
using PapelariaSystem.DAO;
using PapelariaSystem.UI;
using PapelariaSystem.Util;

namespace PapelariaSystem.Forms
{
    public class FrmRelatorios : FormBase
    {
        private static readonly string[] FormasTxt = { "Todas", "PIX", "Dinheiro", "Débito", "Crédito" };
        private static readonly string[] FormasVal = { "", "PIX", "DINHEIRO", "CARTAO_DEBITO", "CARTAO_CREDITO" };

        private DataTable? _dados;
        private readonly DateTimePicker dtpDataInicio = Controles.Data("dtpDataInicio");
        private readonly DateTimePicker dtpDataFim = Controles.Data("dtpDataFim");
        private readonly ComboBox cmbFormaPagamento = Controles.Combo("cmbFormaPagamento", 160);
        private readonly DataGridView gridVendas = Controles.Grade("gridVendas");
        private readonly DataGridView gridItensVenda = Controles.Grade("gridItensVenda");
        private readonly Label lblTotalPeriodo = new()
        {
            AutoSize = true,
            UseMnemonic = false,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            ForeColor = Tema.TextoVerde,
            BackColor = Tema.VerdeMenta,
            Padding = new Padding(8, 4, 8, 4),
            Margin = new Padding(0, 4, 0, 0)
        };

        public FrmRelatorios() : base("Histórico de Vendas & Relatórios (FrmRelatorios)", "relatorios")
        {
            if (!GarantirPerfil("ADMIN", "VENDEDOR")) return;

            cmbFormaPagamento.Items.AddRange(FormasTxt); cmbFormaPagamento.SelectedIndex = 0;
            dtpDataInicio.Value = DateTime.Today; dtpDataFim.Value = DateTime.Today;

            // ---- Filtros ----
            var form = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            form.Controls.Add(Controles.Titulo("Filtros de Consulta e Faturamento"));

            var btnFiltrarRelatorio = Controles.Botao("btnFiltrarRelatorio", "Filtrar Período", EstiloBotao.Primario, 150);
            var btnExportarRelatorio = Controles.Botao("btnExportarRelatorio", "Exportar Relatório", EstiloBotao.Secundario, 170);
            var btnEstornarVenda = Controles.Botao("btnEstornarVenda", "Cancelar / Estornar Venda", EstiloBotao.Perigo, 210);

            var l1 = Controles.Linha();
            l1.Controls.Add(Controles.Campo("Data Início", dtpDataInicio));
            l1.Controls.Add(Controles.Campo("Data Fim", dtpDataFim));
            l1.Controls.Add(Controles.Campo("Forma Pagamento", cmbFormaPagamento));
            l1.Controls.Add(Controles.Campo("Total do Período (concluídas)", lblTotalPeriodo));
            form.Controls.Add(l1);

            var acoes = Controles.Linha();
            acoes.Controls.AddRange(new Control[] { btnFiltrarRelatorio, btnExportarRelatorio, btnEstornarVenda });
            form.Controls.Add(acoes);

            var cartao = Controles.Cartao(); cartao.Dock = DockStyle.Top; Controles.PreencherCartao(cartao, form);

            // ---- Detalhe (embaixo) ----
            var detalhe = new Panel { Dock = DockStyle.Bottom, Height = 230, Padding = new Padding(0, 8, 0, 0) };
            var tituloDet = Controles.Rotulo("Detalhamento dos Itens da Venda Selecionada (itens_venda)", true);
            tituloDet.Dock = DockStyle.Top;
            detalhe.Controls.Add(gridItensVenda);   // Fill
            detalhe.Controls.Add(tituloDet);

            // ---- Mestre (centro) ----
            var mestre = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 0, 0) };
            var tituloMestre = Controles.Rotulo("Vendas Registradas no Período (vendas)", true); tituloMestre.Dock = DockStyle.Top;
            mestre.Controls.Add(gridVendas);        // Fill
            mestre.Controls.Add(tituloMestre);

            pnlConteudo.Controls.Add(mestre);       // Fill
            pnlConteudo.Controls.Add(detalhe);      // Bottom
            pnlConteudo.Controls.Add(cartao);       // Top

            // ---- Eventos ----
            btnFiltrarRelatorio.Click += (s, e) => Filtrar();
            btnExportarRelatorio.Click += (s, e) => Exportar();
            btnEstornarVenda.Click += (s, e) => Estornar();
            gridVendas.SelectionChanged += (s, e) => CarregarItens();
            gridVendas.DataBindingComplete += (s, e) => PintarStatus();

            Load += (s, e) => Filtrar();
        }

        private void Filtrar()
        {
            if (dtpDataFim.Value.Date < dtpDataInicio.Value.Date)
            { MessageBox.Show("A data final deve ser maior ou igual à inicial.", "Atenção"); return; }

            _dados = VendaDAO.Listar(dtpDataInicio.Value, dtpDataFim.Value, FormasVal[cmbFormaPagamento.SelectedIndex]);
            gridVendas.DataSource = _dados;
            if (gridVendas.Columns.Contains("Total")) gridVendas.Columns["Total"].DefaultCellStyle.Format = "C2";

            decimal total = _dados.AsEnumerable()
                .Where(r => r["Status"].ToString() == "CONCLUIDA")
                .Sum(r => Convert.ToDecimal(r["Total"]));
            lblTotalPeriodo.Text = total.ToString("C2");
            CarregarItens();
        }

        private void PintarStatus()
        {
            foreach (DataGridViewRow row in gridVendas.Rows)
            {
                var c = row.Cells["Status"]; bool ok = c.Value?.ToString() == "CONCLUIDA";
                c.Style.BackColor = ok ? Tema.VerdeMenta : Tema.CoralPastel;
                c.Style.ForeColor = ok ? Tema.TextoVerde : Tema.TextoCoral;
            }
        }

        private void CarregarItens()
        {
            if (gridVendas.CurrentRow == null) { gridItensVenda.DataSource = null; return; }
            gridItensVenda.DataSource = VendaDAO.ListarItens(Convert.ToInt32(gridVendas.CurrentRow.Cells["Venda"].Value));
            foreach (var col in new[] { "Preço Unit.", "Desconto Item", "Subtotal" })
                if (gridItensVenda.Columns.Contains(col)) gridItensVenda.Columns[col].DefaultCellStyle.Format = "C2";
        }

        private void Estornar()
        {
            if (gridVendas.CurrentRow == null) { MessageBox.Show("Selecione uma venda."); return; }
            int id = Convert.ToInt32(gridVendas.CurrentRow.Cells["Venda"].Value);
            if (gridVendas.CurrentRow.Cells["Status"].Value?.ToString() != "CONCLUIDA")
            { MessageBox.Show("Esta venda já está cancelada."); return; }

            if (MessageBox.Show($"Estornar a venda #{id}? Os itens voltarão ao estoque.", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                VendaDAO.Estornar(id, Sessao.Id);
                MessageBox.Show("Venda estornada.", "Sucesso");
                Filtrar();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Exportar()
        {
            if (_dados == null || _dados.Rows.Count == 0) { MessageBox.Show("Não há dados para exportar."); return; }
            using var dlg = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = $"vendas_{DateTime.Today:yyyyMMdd}.csv" };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            using var sw = new StreamWriter(dlg.FileName, false, new UTF8Encoding(true));
            sw.WriteLine(string.Join(";", _dados.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));
            foreach (DataRow r in _dados.Rows)
                sw.WriteLine(string.Join(";", r.ItemArray.Select(v =>
                    (Convert.ToString(v, CultureInfo.CurrentCulture) ?? "").Replace(";", ","))));
            MessageBox.Show("Relatório exportado.", "Sucesso");
        }
    }
}