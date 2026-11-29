using Papelaria.Model;
namespace Papelaria.Formularios;
// Contrato de integração: o colega registra as fábricas de formulários antes de abrir FrmLogin.
public static class Modulos {
 public static Func<Usuario,Form>? Pdv {get;set;}
 public static Func<Usuario,bool,Form>? Produtos {get;set;} // bool: somente consulta
 public static Func<Usuario,int?,Form>? FornecedoresCompras {get;set;} // produto para reposição
 public static Func<Usuario,Form>? Promocoes {get;set;}
 public static Func<Usuario,Form>? MovimentacaoEstoque {get;set;}
}
