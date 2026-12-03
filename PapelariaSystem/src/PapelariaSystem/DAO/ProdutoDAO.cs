using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using PapelariaSystem.Models;
using static PapelariaSystem.DAO.Conexao;

namespace PapelariaSystem.DAO
{
    public static class ProdutoDAO
    {
        public static DataTable ListarSimples() =>
            Consultar("SELECT id, nome FROM produtos WHERE ativo=1 ORDER BY nome");

        public static DataTable Listar(string termo, int categoriaId, bool somenteBaixo) =>
            Consultar(@"SELECT p.id, p.codigo_barras AS 'Cód. Barras', p.nome AS Produto, c.nome AS Categoria,
                               p.preco_venda AS Venda, e.quantidade_atual AS Atual, e.estoque_minimo AS 'Mín.',
                               IF(e.quantidade_atual <= e.estoque_minimo,'Estoque Baixo','Normal') AS 'Situação'
                        FROM produtos p
                        JOIN categorias c ON c.id=p.categoria_id
                        JOIN estoque e ON e.produto_id=p.id
                        WHERE p.ativo=1
                          AND (@t='' OR p.nome LIKE CONCAT('%',@t,'%') OR p.marca LIKE CONCAT('%',@t,'%')
                               OR p.codigo_barras LIKE CONCAT('%',@t,'%'))
                          AND (@c=0 OR p.categoria_id=@c)
                          AND (@b=0 OR e.quantidade_atual <= e.estoque_minimo)
                        ORDER BY p.nome",
                P("@t", termo), P("@c", categoriaId), P("@b", somenteBaixo ? 1 : 0));

        public static DataTable ListarParaPdv(string termo, int? categoriaId) =>
            Consultar(@"SELECT p.id, p.nome, p.preco_venda, e.quantidade_atual, e.estoque_minimo,
                               (SELECT pp.preco_promocional FROM promocao_produto pp
                                  JOIN promocoes pr ON pr.id=pp.promocao_id
                                 WHERE pp.produto_id=p.id AND pr.ativa=1
                                   AND CURDATE() BETWEEN pr.data_inicio AND pr.data_fim LIMIT 1) AS preco_promo
                        FROM produtos p JOIN estoque e ON e.produto_id=p.id
                        WHERE p.ativo=1
                          AND (@t='' OR p.nome LIKE CONCAT('%',@t,'%') OR p.codigo_barras=@t)
                          AND (@c IS NULL OR p.categoria_id=@c)
                        ORDER BY p.nome",
                P("@t", termo), P("@c", categoriaId));

        public static DataTable ListarEstoqueBaixo() =>
            Consultar(@"SELECT p.id, p.nome AS Produto, e.quantidade_atual AS Atual, e.estoque_minimo AS 'Mínimo'
                        FROM produtos p JOIN estoque e ON e.produto_id=p.id
                        WHERE p.ativo=1 AND e.quantidade_atual <= e.estoque_minimo");

        public static Produto? ObterPorId(int id)
        {
            var dt = Consultar(@"SELECT p.*, e.quantidade_atual, e.estoque_minimo, e.localizacao
                                 FROM produtos p JOIN estoque e ON e.produto_id=p.id WHERE p.id=@i", P("@i", id));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new Produto
            {
                Id = id,
                CodigoBarras = r["codigo_barras"].ToString()!,
                Nome = r["nome"].ToString()!,
                Marca = r["marca"].ToString(),
                CategoriaId = Convert.ToInt32(r["categoria_id"]),
                PrecoCusto = Convert.ToDecimal(r["preco_custo"]),
                PrecoVenda = Convert.ToDecimal(r["preco_venda"]),
                QuantidadeAtual = Convert.ToInt32(r["quantidade_atual"]),
                EstoqueMinimo = Convert.ToInt32(r["estoque_minimo"]),
                Localizacao = r["localizacao"].ToString()
            };
        }

        // INSERT ou UPDATE em produtos + registro 1:1 em estoque (transação)
        public static int Salvar(Produto p)
        {
            using var c = Abrir();
            using var tx = c.BeginTransaction();
            try
            {
                if (p.Id == 0)
                {
                    var cmd = new MySqlCommand(@"INSERT INTO produtos
                        (codigo_barras,nome,marca,preco_custo,preco_venda,categoria_id)
                        VALUES (@cb,@n,@m,@pc,@pv,@cat); SELECT LAST_INSERT_ID();", c, tx);
                    Preencher(cmd, p);
                    p.Id = Convert.ToInt32(cmd.ExecuteScalar());

                    var e = new MySqlCommand(@"INSERT INTO estoque (produto_id,quantidade_atual,estoque_minimo,localizacao)
                        VALUES (@pid,@q,@mn,@l)", c, tx);
                    e.Parameters.Add(P("@pid", p.Id)); e.Parameters.Add(P("@q", p.QuantidadeAtual));
                    e.Parameters.Add(P("@mn", p.EstoqueMinimo)); e.Parameters.Add(P("@l", p.Localizacao));
                    e.ExecuteNonQuery();
                }
                else
                {
                    var cmd = new MySqlCommand(@"UPDATE produtos SET codigo_barras=@cb, nome=@n, marca=@m,
                        preco_custo=@pc, preco_venda=@pv, categoria_id=@cat WHERE id=@id", c, tx);
                    Preencher(cmd, p); cmd.Parameters.Add(P("@id", p.Id)); cmd.ExecuteNonQuery();

                    var e = new MySqlCommand(@"UPDATE estoque SET estoque_minimo=@mn, localizacao=@l
                        WHERE produto_id=@pid", c, tx);
                    e.Parameters.Add(P("@mn", p.EstoqueMinimo)); e.Parameters.Add(P("@l", p.Localizacao));
                    e.Parameters.Add(P("@pid", p.Id)); e.ExecuteNonQuery();
                }
                tx.Commit();
                return p.Id;
            }
            catch { tx.Rollback(); throw; }
        }

        private static void Preencher(MySqlCommand cmd, Produto p)
        {
            cmd.Parameters.Add(P("@cb", p.CodigoBarras)); cmd.Parameters.Add(P("@n", p.Nome));
            cmd.Parameters.Add(P("@m", p.Marca)); cmd.Parameters.Add(P("@pc", p.PrecoCusto));
            cmd.Parameters.Add(P("@pv", p.PrecoVenda)); cmd.Parameters.Add(P("@cat", p.CategoriaId));
        }

        // Inativa se houver histórico de vendas ou pedidos de compra; senão exclui fisicamente (limpando movimentações avulsas)
        public static string Excluir(int id)
        {
            using var c = Abrir();
            using var tx = c.BeginTransaction();
            try
            {
                var cmdVendas = new MySqlCommand("SELECT COUNT(*) FROM itens_venda WHERE produto_id=@p", c, tx);
                cmdVendas.Parameters.Add(P("@p", id));
                int histVendas = Convert.ToInt32(cmdVendas.ExecuteScalar());

                var cmdCompras = new MySqlCommand("SELECT COUNT(*) FROM itens_pedido_compra WHERE produto_id=@p", c, tx);
                cmdCompras.Parameters.Add(P("@p", id));
                int histCompras = Convert.ToInt32(cmdCompras.ExecuteScalar());

                if (histVendas > 0 || histCompras > 0)
                {
                    var cmdInativar = new MySqlCommand("UPDATE produtos SET ativo=0 WHERE id=@p", c, tx);
                    cmdInativar.Parameters.Add(P("@p", id));
                    cmdInativar.ExecuteNonQuery();
                    tx.Commit();
                    return "Produto inativado (possui histórico de vendas ou pedidos de compra).";
                }

                // Remove o histórico de movimentação de estoque do produto antes da exclusão física (permite apagar produtos de teste)
                var cmdMov = new MySqlCommand("DELETE FROM movimentacoes_estoque WHERE produto_id=@p", c, tx);
                cmdMov.Parameters.Add(P("@p", id));
                cmdMov.ExecuteNonQuery();

                var cmdDel = new MySqlCommand("DELETE FROM produtos WHERE id=@p", c, tx);
                cmdDel.Parameters.Add(P("@p", id));
                cmdDel.ExecuteNonQuery();

                tx.Commit();
                return "Produto excluído com sucesso.";
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                tx.Rollback();
                Executar("UPDATE produtos SET ativo=0 WHERE id=@p", P("@p", id));
                return "Produto inativado (possui registros vinculados no sistema).";
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
