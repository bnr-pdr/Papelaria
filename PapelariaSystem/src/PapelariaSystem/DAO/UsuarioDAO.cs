using System;
using System.Collections.Generic;
using System.Text;
using PapelariaSystem.Models;
using static PapelariaSystem.DAO.Conexao;
using System.Data;

namespace PapelariaSystem.DAO
{
    public static class UsuarioDAO
    {
        public static Usuario? Autenticar(string login, string senha)
        {
            var dt = Consultar(
                "SELECT id, nome, login, perfil FROM usuarios WHERE login=@l AND senha_hash=SHA2(@s,256) AND ativo=1",
                P("@l", login), P("@s", senha));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new Usuario
            {
                Id = Convert.ToInt32(r["id"]),
                Nome = r["nome"].ToString()!,
                Login = r["login"].ToString()!,
                Perfil = r["perfil"].ToString()!,
                Ativo = true
            };
        }

        public static DataTable Listar(string termo) =>
            Consultar(@"SELECT id AS ID, nome AS 'Nome do Colaborador', login AS Login, perfil AS Perfil,
                               IF(ativo=1,'Ativo','Inativo') AS Status,
                               DATE_FORMAT(criado_em,'%d/%m/%Y') AS 'Criado em'
                        FROM usuarios
                        WHERE @t='' OR nome LIKE CONCAT('%',@t,'%') OR login LIKE CONCAT('%',@t,'%')
                        ORDER BY nome", P("@t", termo));

        public static Usuario? ObterPorId(int id)
        {
            var dt = Consultar("SELECT id, nome, login, perfil, ativo FROM usuarios WHERE id=@i", P("@i", id));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new Usuario
            {
                Id = id,
                Nome = r["nome"].ToString()!,
                Login = r["login"].ToString()!,
                Perfil = r["perfil"].ToString()!,
                Ativo = Convert.ToInt32(r["ativo"]) == 1
            };
        }

        public static bool LoginExiste(string login, int idIgnorar) =>
            Convert.ToInt32(Escalar("SELECT COUNT(*) FROM usuarios WHERE login=@l AND id<>@i",
                P("@l", login), P("@i", idIgnorar))) > 0;

        // Novo usuário exige senha. Na edição, a senha só é alterada se for informada.
        public static void Salvar(Usuario u, string senha)
        {
            if (u.Id == 0)
                Executar(@"INSERT INTO usuarios (nome,login,senha_hash,perfil,ativo)
                           VALUES (@n,@l,SHA2(@s,256),@p,@a)",
                    P("@n", u.Nome), P("@l", u.Login), P("@s", senha), P("@p", u.Perfil), P("@a", u.Ativo ? 1 : 0));
            else
            {
                Executar("UPDATE usuarios SET nome=@n, login=@l, perfil=@p, ativo=@a WHERE id=@id",
                    P("@n", u.Nome), P("@l", u.Login), P("@p", u.Perfil), P("@a", u.Ativo ? 1 : 0), P("@id", u.Id));
                if (!string.IsNullOrEmpty(senha)) RedefinirSenha(u.Id, senha);
            }
        }

        public static void RedefinirSenha(int id, string senha) =>
            Executar("UPDATE usuarios SET senha_hash=SHA2(@s,256) WHERE id=@id", P("@s", senha), P("@id", id));

        public static void AlternarStatus(int id) =>
            Executar("UPDATE usuarios SET ativo = 1 - ativo WHERE id=@id", P("@id", id));

        public static bool PossuiVinculos(int id) =>
            Convert.ToInt32(Escalar(@"SELECT (SELECT COUNT(*) FROM vendas WHERE usuario_id=@i)
                                           + (SELECT COUNT(*) FROM movimentacoes_estoque WHERE usuario_id=@i)",
                P("@i", id))) > 0;

        public static void Excluir(int id) => Executar("DELETE FROM usuarios WHERE id=@i", P("@i", id));
    }
}