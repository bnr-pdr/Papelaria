namespace Papelaria.Model;
public record Usuario(int Id, string Nome, string Login, string Perfil, bool Ativo = true);
public record Cliente(int Id, string Nome, string CpfCnpj, string Telefone, string Email, string Endereco);
