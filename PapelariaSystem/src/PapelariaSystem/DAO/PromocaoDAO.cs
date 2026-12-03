using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using PapelariaSystem.Models;
using static PapelariaSystem.DAO.Conexao;

namespace PapelariaSystem.DAO
{
    public static class PromocaoDAO
    {
        public static int QuantidadeAtivas() => Convert.ToInt32(Escalar(
            "SELECT COUNT(*) FROM promocoes WHERE ativa=1 AND CURDATE() BETWEEN data_inicio AND data_fim"));

        public static DataTable Listar() =>
            Consultar(@"SELECT id AS ID, nome AS 'Promoção',
                               DATE_FORMAT(data_inicio,'%d/%m/%Y') AS 'Início',
                               DATE_FORMAT(data_fim,'%d/%m/%Y') AS 'Fim',
                               IF(ativa=1,'Ativa','Encerrada') AS Status
                        FROM promocoes ORDER BY data_inicio DESC");

        public static Promocao? ObterPorId(int id)
        {
            var dt = Consultar("SELECT * FROM promocoes WHERE id=@i", P("@i", id));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new Promocao
            {
                Id = id,
                Nome = r["nome"].ToString()!,
                Descricao = r["descricao"].ToString(),
                DataInicio = Convert.ToDateTime(r["data_inicio"]),
                DataFim = Convert.ToDateTime(r["data_fim"]),
                Ativa = Convert.ToInt32(r["ativa"]) == 1
            };
        }

        // Devolve o id (novo ou existente) para o formulário já poder vincular produtos
        public static int Salvar(Promocao p)
        {
            if (p.Id == 0)
                return Convert.ToInt32(Escalar(
                    @"INSERT INTO promocoes (nome,descricao,data_inicio,data_fim,ativa)
                      VALUES (@n,@d,@i,@f,@a); SELECT LAST_INSERT_ID();",
                    P("@n", p.Nome), P("@d", p.Descricao), P("@i", p.DataInicio.Date),
                    P("@f", p.DataFim.Date), P("@a", p.Ativa ? 1 : 0)));

            Executar(@"UPDATE promocoes SET nome=@n, descricao=@d, data_inicio=@i, data_fim=@f, ativa=@a WHERE id=@id",
                P("@n", p.Nome), P("@d", p.Descricao), P("@i", p.DataInicio.Date),
                P("@f", p.DataFim.Date), P("@a", p.Ativa ? 1 : 0), P("@id", p.Id));
            return p.Id;
        }

        public static void Encerrar(int id) => Executar("UPDATE promocoes SET ativa=0 WHERE id=@i", P("@i", id));

        // ON DELETE CASCADE apaga os vínculos em promocao_produto
        public static void Excluir(int id) => Executar("DELETE FROM promocoes WHERE id=@i", P("@i", id));

        public static DataTable ListarProdutos(int promocaoId) =>
            Consultar(@"SELECT p.id AS pid, p.codigo_barras AS 'Cód. Barras', p.nome AS 'Produto Vinculado',
                               p.preco_venda AS 'Preço Normal', pp.percentual_desconto AS 'Desconto (%)',
                               pp.preco_promocional AS 'Preço Promo'
                        FROM promocao_produto pp JOIN produtos p ON p.id=pp.produto_id
                        WHERE pp.promocao_id=@i ORDER BY p.nome", P("@i", promocaoId));

        public static void Vincular(int promocaoId, int produtoId, decimal pct, decimal precoPromo) =>
            Executar(@"INSERT INTO promocao_produto (promocao_id,produto_id,percentual_desconto,preco_promocional)
                       VALUES (@pr,@p,@d,@pp)
                       ON DUPLICATE KEY UPDATE percentual_desconto=@d, preco_promocional=@pp",
                P("@pr", promocaoId), P("@p", produtoId), P("@d", pct), P("@pp", precoPromo));

        public static void RemoverProduto(int promocaoId, int produtoId) =>
            Executar("DELETE FROM promocao_produto WHERE promocao_id=@pr AND produto_id=@p",
                P("@pr", promocaoId), P("@p", produtoId));
    }
}