using System.Data;
using Papelaria.Model;
namespace Papelaria.DAO;
public static class UsuarioDAO {
 public static Usuario? Autenticar(string login,string senha) {var d=Conexao.Consultar("SELECT id,nome,login,perfil FROM usuarios WHERE login=@l AND senha_hash=SHA2(@s,256) AND ativo=1",("@l",login),("@s",senha)); if(d.Rows.Count==0)return null; var r=d.Rows[0]; return new Usuario((int)r["id"],(string)r["nome"],(string)r["login"],(string)r["perfil"]);}
 public static DataTable Listar(string q)=>Conexao.Consultar("SELECT id,nome,login,perfil,ativo,criado_em FROM usuarios WHERE nome LIKE @q OR login LIKE @q ORDER BY nome",("@q","%"+q+"%"));
 public static void Salvar(Usuario u,string senha) {if(string.IsNullOrWhiteSpace(u.Nome)||string.IsNullOrWhiteSpace(u.Login)||(u.Id==0&&string.IsNullOrWhiteSpace(senha)))throw new ArgumentException("Preencha nome, login e senha no novo cadastro."); var sql=u.Id==0?"INSERT INTO usuarios(nome,login,perfil,ativo,senha_hash) VALUES(@n,@l,@p,@a,SHA2(@s,256))":"UPDATE usuarios SET nome=@n,login=@l,perfil=@p,ativo=@a,senha_hash=IF(@s='',senha_hash,SHA2(@s,256)) WHERE id=@id"; Conexao.Executar(sql,("@n",u.Nome),("@l",u.Login),("@p",u.Perfil),("@a",u.Ativo),("@s",senha),("@id",u.Id));}
 public static void Senha(int id,string senha)=>Conexao.Executar("UPDATE usuarios SET senha_hash=SHA2(@s,256) WHERE id=@id",("@s",senha),("@id",id));
 public static void Alternar(int id)=>Conexao.Executar("UPDATE usuarios SET ativo=NOT ativo WHERE id=@id",("@id",id));
 public static void Excluir(int id)=>Conexao.Executar("DELETE FROM usuarios WHERE id=@id",("@id",id));
}
