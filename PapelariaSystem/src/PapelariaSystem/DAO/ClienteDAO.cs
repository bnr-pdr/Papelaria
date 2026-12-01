using System.Data;
using Papelaria.Model;
namespace Papelaria.DAO;
public static class ClienteDAO {
 public static DataTable Listar(string q)=>Conexao.Consultar("SELECT id,nome,cpf_cnpj,telefone,email,endereco,criado_em FROM clientes WHERE nome LIKE @q OR cpf_cnpj LIKE @q ORDER BY nome",("@q","%"+q+"%"));
 public static void Salvar(Cliente c) {if(string.IsNullOrWhiteSpace(c.Nome)||string.IsNullOrWhiteSpace(c.CpfCnpj))throw new ArgumentException("Nome e CPF/CNPJ são obrigatórios."); Conexao.Executar(c.Id==0?"INSERT INTO clientes(nome,cpf_cnpj,telefone,email,endereco) VALUES(@n,@d,@t,@e,@a)":"UPDATE clientes SET nome=@n,cpf_cnpj=@d,telefone=@t,email=@e,endereco=@a WHERE id=@id",("@n",c.Nome),("@d",c.CpfCnpj),("@t",c.Telefone),("@e",c.Email),("@a",c.Endereco),("@id",c.Id));}
 public static void Excluir(int id)=>Conexao.Executar("DELETE FROM clientes WHERE id=@id",("@id",id));
}
