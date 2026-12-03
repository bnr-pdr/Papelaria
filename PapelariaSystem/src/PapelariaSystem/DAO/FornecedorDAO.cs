using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using PapelariaSystem.Models;
using static PapelariaSystem.DAO.Conexao;

namespace PapelariaSystem.DAO
{
    public static class FornecedorDAO
    {
        public static DataTable Listar() =>
            Consultar(@"SELECT id AS ID, razao_social AS 'Razão Social', nome_fantasia AS 'Nome Fantasia',
                               cnpj AS CNPJ, telefone AS Telefone, email AS 'E-mail'
                        FROM fornecedores ORDER BY razao_social");

        public static DataTable ListarSimples() =>
            Consultar("SELECT id, razao_social FROM fornecedores ORDER BY razao_social");

        public static Fornecedor? ObterPorId(int id)
        {
            var dt = Consultar("SELECT * FROM fornecedores WHERE id=@i", P("@i", id));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new Fornecedor
            {
                Id = id,
                RazaoSocial = r["razao_social"].ToString()!,
                NomeFantasia = r["nome_fantasia"].ToString(),
                Cnpj = r["cnpj"].ToString()!,
                Telefone = r["telefone"].ToString()!,
                Email = r["email"].ToString(),
                ContatoResponsavel = r["contato_responsavel"].ToString()
            };
        }

        public static bool CnpjExiste(string cnpj, int idIgnorar) =>
            Convert.ToInt32(Escalar("SELECT COUNT(*) FROM fornecedores WHERE cnpj=@c AND id<>@i",
                P("@c", cnpj), P("@i", idIgnorar))) > 0;

        public static void Salvar(Fornecedor f)
        {
            string sql = f.Id == 0
                ? @"INSERT INTO fornecedores (razao_social,nome_fantasia,cnpj,telefone,email,contato_responsavel)
                    VALUES (@rs,@nf,@cnpj,@tel,@em,@ct)"
                : @"UPDATE fornecedores SET razao_social=@rs,nome_fantasia=@nf,cnpj=@cnpj,telefone=@tel,
                    email=@em,contato_responsavel=@ct WHERE id=@id";
            Executar(sql, P("@rs", f.RazaoSocial), P("@nf", f.NomeFantasia), P("@cnpj", f.Cnpj),
                P("@tel", f.Telefone), P("@em", f.Email), P("@ct", f.ContatoResponsavel), P("@id", f.Id));
        }

        public static bool PossuiPedidos(int id) =>
            Convert.ToInt32(Escalar("SELECT COUNT(*) FROM pedidos_compra WHERE fornecedor_id=@i", P("@i", id))) > 0;

        public static void Excluir(int id)
        {
            Executar("DELETE FROM fornecedor_produto WHERE fornecedor_id=@i", P("@i", id));
            Executar("DELETE FROM fornecedores WHERE id=@i", P("@i", id));
        }

        // ---- vínculo N:N (fornecedor_produto) ----
        public static DataTable ListarProdutos(int fornecedorId) =>
            Consultar(@"SELECT p.id AS pid, p.nome AS Produto, fp.codigo_sku_fornecedor AS 'SKU do Fornecedor',
                               fp.preco_custo_fornecedor AS 'Preço de Custo', fp.prazo_entrega_dias AS 'Prazo (dias)'
                        FROM fornecedor_produto fp JOIN produtos p ON p.id=fp.produto_id
                        WHERE fp.fornecedor_id=@f ORDER BY p.nome", P("@f", fornecedorId));

        public static void VincularProduto(int fornecedorId, int produtoId, string? sku, decimal? preco, int? prazo) =>
            Executar(@"INSERT INTO fornecedor_produto (fornecedor_id,produto_id,codigo_sku_fornecedor,preco_custo_fornecedor,prazo_entrega_dias)
                       VALUES (@f,@p,@s,@pc,@pz)
                       ON DUPLICATE KEY UPDATE codigo_sku_fornecedor=@s, preco_custo_fornecedor=@pc, prazo_entrega_dias=@pz",
                P("@f", fornecedorId), P("@p", produtoId), P("@s", sku), P("@pc", preco), P("@pz", prazo));

        public static void DesvincularProduto(int fornecedorId, int produtoId) =>
            Executar("DELETE FROM fornecedor_produto WHERE fornecedor_id=@f AND produto_id=@p",
                P("@f", fornecedorId), P("@p", produtoId));
    }
}