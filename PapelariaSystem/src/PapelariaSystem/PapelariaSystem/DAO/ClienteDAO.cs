using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using PapelariaSystem.Models;
using static PapelariaSystem.DAO.Conexao;

namespace PapelariaSystem.DAO
{
    public static class ClienteDAO
    {
        public static DataTable Listar(string termo) =>
            Consultar(@"SELECT id AS ID, nome AS Nome, cpf_cnpj AS 'CPF / CNPJ', telefone AS Telefone,
                               email AS 'E-mail', DATE_FORMAT(criado_em,'%d/%m/%Y') AS 'Data Cadastro'
                        FROM clientes
                        WHERE @t='' OR nome LIKE CONCAT('%',@t,'%') OR cpf_cnpj LIKE CONCAT('%',@t,'%')
                        ORDER BY nome", P("@t", termo));

        public static Cliente? ObterPorId(int id)
        {
            var dt = Consultar("SELECT * FROM clientes WHERE id=@i", P("@i", id));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new Cliente
            {
                Id = id,
                Nome = r["nome"].ToString()!,
                CpfCnpj = r["cpf_cnpj"].ToString(),
                Telefone = r["telefone"].ToString(),
                Email = r["email"].ToString(),
                Endereco = r["endereco"].ToString()
            };
        }

        public static Cliente? BuscarUm(string termo)
        {
            var dt = Consultar("SELECT id FROM clientes WHERE nome LIKE CONCAT('%',@t,'%') OR cpf_cnpj=@t LIMIT 1", P("@t", termo));
            return dt.Rows.Count == 0 ? null : ObterPorId(Convert.ToInt32(dt.Rows[0]["id"]));
        }

        public static bool CpfCnpjExiste(string cpfCnpj, int idIgnorar) =>
            Convert.ToInt32(Escalar("SELECT COUNT(*) FROM clientes WHERE cpf_cnpj=@c AND id<>@i",
                P("@c", cpfCnpj), P("@i", idIgnorar))) > 0;

        public static void Salvar(Cliente c)
        {
            string sql = c.Id == 0
                ? "INSERT INTO clientes (nome,cpf_cnpj,telefone,email,endereco) VALUES (@n,@c,@t,@e,@en)"
                : "UPDATE clientes SET nome=@n,cpf_cnpj=@c,telefone=@t,email=@e,endereco=@en WHERE id=@id";
            Executar(sql, P("@n", c.Nome), P("@c", string.IsNullOrWhiteSpace(c.CpfCnpj) ? null : c.CpfCnpj),
                P("@t", c.Telefone), P("@e", c.Email), P("@en", c.Endereco), P("@id", c.Id));
        }

        public static void Excluir(int id) => Executar("DELETE FROM clientes WHERE id=@i", P("@i", id));
    }
}