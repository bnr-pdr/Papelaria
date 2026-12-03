using System;
using System.Data;
using static PapelariaSystem.DAO.Conexao;

namespace PapelariaSystem.DAO
{
    public static class CategoriaDAO
    {
        public static DataTable Listar() =>
            Consultar("SELECT id, nome, IFNULL(descricao, '') AS descricao FROM categorias ORDER BY nome");

        public static bool NomeExiste(string nome, int idIgnorar = 0) =>
            Convert.ToInt32(Escalar("SELECT COUNT(*) FROM categorias WHERE nome=@n AND id<>@i",
                P("@n", nome), P("@i", idIgnorar))) > 0;

        public static void Salvar(int id, string nome, string descricao)
        {
            if (id == 0)
                Executar("INSERT INTO categorias (nome, descricao) VALUES (@n, @d)",
                    P("@n", nome), P("@d", string.IsNullOrWhiteSpace(descricao) ? null : descricao));
            else
                Executar("UPDATE categorias SET nome=@n, descricao=@d WHERE id=@id",
                    P("@n", nome), P("@d", string.IsNullOrWhiteSpace(descricao) ? null : descricao), P("@id", id));
        }

        public static bool PossuiProdutos(int id) =>
            Convert.ToInt32(Escalar("SELECT COUNT(*) FROM produtos WHERE categoria_id=@i", P("@i", id))) > 0;

        public static void Excluir(int id) =>
            Executar("DELETE FROM categorias WHERE id=@i", P("@i", id));
    }
}
