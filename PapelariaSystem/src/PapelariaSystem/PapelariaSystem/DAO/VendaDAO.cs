using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using PapelariaSystem.Models;
using static PapelariaSystem.DAO.Conexao;

namespace PapelariaSystem.DAO
{
    public static class VendaDAO
    {
        public static decimal FaturamentoHoje() => Convert.ToDecimal(Escalar(
            "SELECT IFNULL(SUM(valor_total),0) FROM vendas WHERE status='CONCLUIDA' AND DATE(data_venda)=CURDATE()"));

        public static int QuantidadeHoje() => Convert.ToInt32(Escalar(
            "SELECT COUNT(*) FROM vendas WHERE status='CONCLUIDA' AND DATE(data_venda)=CURDATE()"));

        // Transação ACID: vendas + itens_venda + baixa de estoque + movimentação 'SAIDA'
        public static int Finalizar(Venda v)
        {
            using var c = Abrir();
            using var tx = c.BeginTransaction();
            try
            {
                var cmd = new MySqlCommand(@"INSERT INTO vendas
                    (cliente_id,usuario_id,valor_bruto,desconto_total,valor_total,forma_pagamento,status)
                    VALUES (@c,@u,@b,@d,@t,@f,'CONCLUIDA'); SELECT LAST_INSERT_ID();", c, tx);
                cmd.Parameters.Add(P("@c", v.ClienteId)); cmd.Parameters.Add(P("@u", v.UsuarioId));
                cmd.Parameters.Add(P("@b", v.ValorBruto)); cmd.Parameters.Add(P("@d", v.DescontoTotal));
                cmd.Parameters.Add(P("@t", v.ValorTotal)); cmd.Parameters.Add(P("@f", v.FormaPagamento));
                v.Id = Convert.ToInt32(cmd.ExecuteScalar());

                foreach (var i in v.Itens)
                {
                    var it = new MySqlCommand(@"INSERT INTO itens_venda
                        (venda_id,produto_id,quantidade,preco_unitario,desconto_item,subtotal)
                        VALUES (@v,@p,@q,@pu,@di,@st)", c, tx);
                    it.Parameters.Add(P("@v", v.Id)); it.Parameters.Add(P("@p", i.ProdutoId));
                    it.Parameters.Add(P("@q", i.Quantidade)); it.Parameters.Add(P("@pu", i.PrecoUnitario));
                    it.Parameters.Add(P("@di", i.DescontoItem)); it.Parameters.Add(P("@st", i.Subtotal));
                    it.ExecuteNonQuery();

                    var up = new MySqlCommand(@"UPDATE estoque SET quantidade_atual = quantidade_atual - @q
                        WHERE produto_id=@p AND quantidade_atual >= @q", c, tx);
                    up.Parameters.Add(P("@q", i.Quantidade)); up.Parameters.Add(P("@p", i.ProdutoId));
                    if (up.ExecuteNonQuery() == 0) throw new Exception($"Estoque insuficiente para {i.Produto}.");

                    var mv = new MySqlCommand(@"INSERT INTO movimentacoes_estoque (produto_id,usuario_id,tipo_movimentacao,quantidade,motivo)
                        VALUES (@p,@u,'SAIDA',@q,@m)", c, tx);
                    mv.Parameters.Add(P("@p", i.ProdutoId)); mv.Parameters.Add(P("@u", v.UsuarioId));
                    mv.Parameters.Add(P("@q", i.Quantidade)); mv.Parameters.Add(P("@m", "Venda #" + v.Id));
                    mv.ExecuteNonQuery();
                }
                tx.Commit();
                return v.Id;
            }
            catch { tx.Rollback(); throw; }
        }

        public static DataTable Listar(DateTime ini, DateTime fim, string forma) =>
            Consultar(@"SELECT v.id AS Venda, DATE_FORMAT(v.data_venda,'%d/%m/%Y %H:%i') AS Data,
                               IFNULL(c.nome,'Avulsa') AS Cliente, u.nome AS Vendedor,
                               v.forma_pagamento AS Pagamento, v.valor_total AS Total, v.status AS Status
                        FROM vendas v
                        LEFT JOIN clientes c ON c.id=v.cliente_id
                        JOIN usuarios u ON u.id=v.usuario_id
                        WHERE DATE(v.data_venda) BETWEEN @i AND @f AND (@fp='' OR v.forma_pagamento=@fp)
                        ORDER BY v.id DESC",
                P("@i", ini.Date), P("@f", fim.Date), P("@fp", forma));

        public static DataTable ListarItens(int vendaId) =>
            Consultar(@"SELECT p.nome AS Produto, iv.quantidade AS 'Qtd.', iv.preco_unitario AS 'Preço Unit.',
                               iv.desconto_item AS 'Desconto Item', iv.subtotal AS Subtotal
                        FROM itens_venda iv JOIN produtos p ON p.id=iv.produto_id
                        WHERE iv.venda_id=@v", P("@v", vendaId));

        // CONCLUIDA -> CANCELADA, devolve itens ao estoque e registra 'AJUSTE'
        public static void Estornar(int vendaId, int usuarioId)
        {
            using var c = Abrir();
            using var tx = c.BeginTransaction();
            try
            {
                var up = new MySqlCommand("UPDATE vendas SET status='CANCELADA' WHERE id=@v AND status='CONCLUIDA'", c, tx);
                up.Parameters.Add(P("@v", vendaId));
                if (up.ExecuteNonQuery() == 0) throw new Exception("A venda já está cancelada ou não existe.");

                var itens = new DataTable();
                var sel = new MySqlCommand("SELECT produto_id, quantidade FROM itens_venda WHERE venda_id=@v", c, tx);
                sel.Parameters.Add(P("@v", vendaId));
                new MySqlDataAdapter(sel).Fill(itens);

                foreach (DataRow r in itens.Rows)
                {
                    int prod = Convert.ToInt32(r["produto_id"]), qtd = Convert.ToInt32(r["quantidade"]);

                    var e = new MySqlCommand("UPDATE estoque SET quantidade_atual = quantidade_atual + @q WHERE produto_id=@p", c, tx);
                    e.Parameters.Add(P("@q", qtd)); e.Parameters.Add(P("@p", prod)); e.ExecuteNonQuery();

                    var m = new MySqlCommand(@"INSERT INTO movimentacoes_estoque (produto_id,usuario_id,tipo_movimentacao,quantidade,motivo)
                        VALUES (@p,@u,'AJUSTE',@q,@m)", c, tx);
                    m.Parameters.Add(P("@p", prod)); m.Parameters.Add(P("@u", usuarioId));
                    m.Parameters.Add(P("@q", qtd)); m.Parameters.Add(P("@m", "Estorno da venda #" + vendaId));
                    m.ExecuteNonQuery();
                }
                tx.Commit();
            }
            catch { tx.Rollback(); throw; }
        }
    }
}