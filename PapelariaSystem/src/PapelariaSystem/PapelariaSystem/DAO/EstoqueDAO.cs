using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using static PapelariaSystem.DAO.Conexao;

namespace PapelariaSystem.DAO
{
    public static class EstoqueDAO
    {
        public static void Movimentar(int produtoId, int usuarioId, string tipo, int qtd, string motivo)
        {
            using var c = Abrir();
            using var tx = c.BeginTransaction();
            try
            {
                string set = tipo switch
                {
                    "ENTRADA" => "quantidade_atual = quantidade_atual + @q",
                    "SAIDA" => "quantidade_atual = quantidade_atual - @q",
                    _ => "quantidade_atual = @q"
                };
                var up = new MySqlCommand($"UPDATE estoque SET {set} WHERE produto_id=@p" +
                    (tipo == "SAIDA" ? " AND quantidade_atual >= @q" : ""), c, tx);
                up.Parameters.Add(P("@q", qtd)); up.Parameters.Add(P("@p", produtoId));
                if (up.ExecuteNonQuery() == 0) throw new Exception("Saldo insuficiente para a saída.");

                var mov = new MySqlCommand(@"INSERT INTO movimentacoes_estoque (produto_id,usuario_id,tipo_movimentacao,quantidade,motivo)
                    VALUES (@p,@u,@t,@q,@m)", c, tx);
                mov.Parameters.Add(P("@p", produtoId)); mov.Parameters.Add(P("@u", usuarioId));
                mov.Parameters.Add(P("@t", tipo)); mov.Parameters.Add(P("@q", qtd)); mov.Parameters.Add(P("@m", motivo));
                mov.ExecuteNonQuery();
                tx.Commit();
            }
            catch { tx.Rollback(); throw; }
        }
    }
}