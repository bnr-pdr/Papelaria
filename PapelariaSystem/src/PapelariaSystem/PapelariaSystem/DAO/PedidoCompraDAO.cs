using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using PapelariaSystem.Models;
using static PapelariaSystem.DAO.Conexao;

namespace PapelariaSystem.DAO
{
    public static class PedidoCompraDAO
    {
        public static DataTable Listar() =>
            Consultar(@"SELECT pc.id AS Pedido, f.razao_social AS Fornecedor,
                               DATE_FORMAT(pc.data_pedido,'%d/%m/%Y') AS 'Data Pedido',
                               DATE_FORMAT(pc.data_previsao_entrega,'%d/%m/%Y') AS 'Prev. Entrega',
                               pc.valor_total AS 'Valor Total', pc.status AS Status
                        FROM pedidos_compra pc JOIN fornecedores f ON f.id=pc.fornecedor_id
                        ORDER BY pc.id DESC");

        // pedidos_compra + itens_pedido_compra, status inicial 'ABERTO'
        public static int Criar(PedidoCompra p, int usuarioId)
        {
            using var c = Abrir();
            using var tx = c.BeginTransaction();

            try
            {
                var cmd = new MySqlCommand(@"INSERT INTO pedidos_compra
                    (fornecedor_id,usuario_id,data_pedido,data_previsao_entrega,valor_total,status)
                    VALUES (@f,@u,@d,@pe,@vt,'ABERTO');
                    SELECT LAST_INSERT_ID();", c, tx);

                cmd.Parameters.Add(P("@f", p.FornecedorId));
                cmd.Parameters.Add(P("@u", usuarioId));
                cmd.Parameters.Add(P("@d", p.DataPedido));
                cmd.Parameters.Add(P("@pe", p.PrevisaoEntrega?.Date));
                cmd.Parameters.Add(P("@vt", p.ValorTotal));

                p.Id = Convert.ToInt32(cmd.ExecuteScalar());

                foreach (var i in p.Itens)
                {
                    var it = new MySqlCommand(@"INSERT INTO itens_pedido_compra
                        (pedido_compra_id,produto_id,quantidade,custo_unitario,subtotal)
                        VALUES (@pd,@pr,@q,@pu,@st)", c, tx);

                    it.Parameters.Add(P("@pd", p.Id));
                    it.Parameters.Add(P("@pr", i.ProdutoId));
                    it.Parameters.Add(P("@q", i.Quantidade));
                    it.Parameters.Add(P("@pu", i.PrecoUnitario));
                    it.Parameters.Add(P("@st", i.Quantidade * i.PrecoUnitario));

                    it.ExecuteNonQuery();
                }

                tx.Commit();
                return p.Id;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        // Status -> RECEBIDO, soma estoque e grava ENTRADA em movimentacoes_estoque
        public static void ConfirmarRecebimento(int pedidoId, int usuarioId)
        {
            using var c = Abrir();
            using var tx = c.BeginTransaction();

            try
            {
                var up = new MySqlCommand(
                    "UPDATE pedidos_compra SET status='RECEBIDO' WHERE id=@p AND status='ABERTO'",
                    c, tx);

                up.Parameters.Add(P("@p", pedidoId));

                if (up.ExecuteNonQuery() == 0)
                    throw new Exception("Só é possível receber pedidos com status ABERTO.");

                var itens = new DataTable();

                var sel = new MySqlCommand(
                    "SELECT produto_id, quantidade FROM itens_pedido_compra WHERE pedido_compra_id=@p",
                    c, tx);

                sel.Parameters.Add(P("@p", pedidoId));

                new MySqlDataAdapter(sel).Fill(itens);

                foreach (DataRow r in itens.Rows)
                {
                    int prod = Convert.ToInt32(r["produto_id"]);
                    int qtd = Convert.ToInt32(r["quantidade"]);

                    var e = new MySqlCommand(
                        "UPDATE estoque SET quantidade_atual = quantidade_atual + @q WHERE produto_id=@p",
                        c, tx);

                    e.Parameters.Add(P("@q", qtd));
                    e.Parameters.Add(P("@p", prod));

                    e.ExecuteNonQuery();

                    var m = new MySqlCommand(@"INSERT INTO movimentacoes_estoque
                        (produto_id,usuario_id,tipo_movimentacao,quantidade,motivo)
                        VALUES (@p,@u,'ENTRADA',@q,@m)", c, tx);

                    m.Parameters.Add(P("@p", prod));
                    m.Parameters.Add(P("@u", usuarioId));
                    m.Parameters.Add(P("@q", qtd));
                    m.Parameters.Add(P("@m", "Recebimento do pedido de compra #" + pedidoId));

                    m.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public static bool Cancelar(int pedidoId) =>
            Executar(
                "UPDATE pedidos_compra SET status='CANCELADO' WHERE id=@p AND status='ABERTO'",
                P("@p", pedidoId)) > 0;
    }
}