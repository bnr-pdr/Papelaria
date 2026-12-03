using System;
using System.Collections.Generic;
using System.Text;
using System;
using System.Collections.Generic;
using System.Text;
namespace PapelariaSystem.UI
{
    public enum EstiloBotao { Primario, Secundario, Perigo, Promo, Sucesso }

    public static class Controles
    {
        public static Button Botao(string nome, string texto, EstiloBotao estilo = EstiloBotao.Primario,
                                   int largura = 150, int altura = 36)
        {
            var b = new Button
            {
                Name = nome,
                Text = texto,
                Width = largura,
                Height = altura,
                UseMnemonic = false,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = Tema.FonteNegrito,
                Margin = new Padding(0, 0, 8, 8)
            };
            b.FlatAppearance.BorderSize = 0;
            switch (estilo)
            {
                case EstiloBotao.Primario: b.BackColor = Tema.AzulPrimario; b.ForeColor = Color.White; break;
                case EstiloBotao.Secundario: b.BackColor = Tema.MenuLateral; b.ForeColor = Tema.AzulProfundo; break;
                case EstiloBotao.Perigo: b.BackColor = Tema.CoralPastel; b.ForeColor = Tema.TextoCoral; break;
                case EstiloBotao.Promo: b.BackColor = Tema.Lavanda; b.ForeColor = Tema.TextoLavanda; break;
                case EstiloBotao.Sucesso: b.BackColor = Tema.VerdeMenta; b.ForeColor = Tema.TextoVerde; break;
            }
            return b;
        }

        public static Label Rotulo(string texto, bool negrito = false) => new()
        {
            Text = texto,
            AutoSize = true,
            ForeColor = Tema.AzulProfundo,
            UseMnemonic = false,
            Font = negrito ? Tema.FonteNegrito : Tema.FonteNormal,
            Margin = new Padding(0, 6, 0, 2)
        };

        public static Label Titulo(string texto) => new()
        {
            Text = texto,
            AutoSize = true,
            UseMnemonic = false,
            ForeColor = Tema.AzulProfundo,
            Font = Tema.FonteTitulo,
            Margin = new Padding(0, 0, 0, 12)
        };

        public static TextBox Texto(string nome, int largura = 220, bool senha = false) => new()
        {
            Name = nome,
            Width = largura,
            Font = Tema.FonteNormal,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Tema.Cartao,
            UseSystemPasswordChar = senha
        };

        public static DateTimePicker Data(string nome, int largura = 130) => new()
        {
            Name = nome,
            Width = largura,
            Format = DateTimePickerFormat.Short,
            Font = Tema.FonteNormal
        };

        public static ComboBox Combo(string nome, int largura = 220) => new()
        {
            Name = nome,
            Width = largura,
            Font = Tema.FonteNormal,
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            BackColor = Tema.Cartao
        };

        // Painel branco que cresce conforme o conteúdo
        public static Panel Cartao() => new()
        {
            BackColor = Tema.Cartao,
            Padding = new Padding(16),
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0, 0, 0, 12)
        };

        // Adiciona o formulário dentro do Cartão ajustando a largura máxima das linhas
        // para que botões ou campos que quebrem de linha expandam a altura do cartão
        public static void PreencherCartao(Panel cartao, FlowLayoutPanel form)
        {
            form.Dock = DockStyle.None;
            form.Location = new Point(cartao.Padding.Left, cartao.Padding.Top);
            form.AutoSize = true;
            form.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cartao.Controls.Add(form);

            void Ajustar()
            {
                int larguraUtil = Math.Max(200, cartao.ClientSize.Width - cartao.Padding.Horizontal);
                form.MaximumSize = new Size(larguraUtil, 0);
                foreach (Control c in form.Controls)
                {
                    if (c is FlowLayoutPanel flp)
                        flp.MaximumSize = new Size(larguraUtil, 0);
                }
            }

            cartao.SizeChanged += (s, e) => Ajustar();
            cartao.Layout += (s, e) => Ajustar();
        }

        // Linha que quebra automaticamente (botões lado a lado)
        public static FlowLayoutPanel Linha() => new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Margin = new Padding(0)
        };

        // Rótulo em cima + campo embaixo
        public static FlowLayoutPanel Campo(string rotulo, Control entrada)
        {
            var p = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                WrapContents = false,
                Margin = new Padding(0, 0, 14, 6)
            };
            p.Controls.Add(Rotulo(rotulo, true));
            p.Controls.Add(entrada);
            return p;
        }

        public static DataGridView Grade(string nome)
        {
            var g = new DataGridView
            {
                Name = nome,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Tema.Cartao,
                EnableHeadersVisualStyles = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Tema.MenuLateral,
                Font = Tema.FonteNormal
            };
            g.RowTemplate.Height = 30;
            g.ColumnHeadersHeight = 34;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersDefaultCellStyle.BackColor = Tema.AzulProfundo;   // cabeçalho azul profundo
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = Tema.FonteNegrito;
            g.DefaultCellStyle.BackColor = Tema.Cartao;
            g.DefaultCellStyle.SelectionBackColor = Tema.MenuLateral;
            g.DefaultCellStyle.SelectionForeColor = Tema.AzulProfundo;
            g.AlternatingRowsDefaultCellStyle.BackColor = Tema.FundoPrincipal; // linhas alternadas
            return g;
        }
    }
}