using Papelaria.DAO;
using Papelaria.Model;
namespace Papelaria.Formularios;
public class FrmClientes:Form {
 int id; readonly TextBox txtNome=Tema.Campo("txtNome",120),txtCpfCnpj=Tema.Campo("txtCpfCnpj",18),txtTelefone=Tema.Campo("txtTelefone",20),txtEmail=Tema.Campo("txtEmail",120),txtEndereco=Tema.Campo("txtEndereco",255),txtBusca=Tema.Campo("txtBusca"); readonly DataGridView dgvClientes=Tema.Grade("dgvClientes");
 public FrmClientes(){Name="FrmClientes";Tema.Janela(this,"Gerenciamento de Clientes");Controls.Add(Tema.Layout(Tema.Titulo("Dados cadastrais do cliente"),Tema.Linha(Tema.Rotulo("Nome completo / Razão social *",txtNome),Tema.Rotulo("CPF ou CNPJ *",txtCpfCnpj),Tema.Rotulo("Telefone",txtTelefone),Tema.Rotulo("E-mail",txtEmail),Tema.Rotulo("Endereço completo",txtEndereco)),Tema.Linha(Tema.Botao("btnNovoCliente","+ Novo Cliente",Limpar,Tema.Menu),Tema.Botao("btnSalvarCliente","Salvar Cliente",Salvar),Tema.Botao("btnEditarCliente","Editar Selecionado",Editar,Tema.Menu),Tema.Botao("btnExcluirCliente","Excluir Cliente",Excluir,Tema.Coral),Tema.Botao("btnLimparCliente","Limpar",Limpar,Tema.Menu)),Tema.Linha(Tema.Rotulo("Buscar por nome ou CPF/CNPJ",txtBusca),Tema.Botao("btnPesquisarCliente","Pesquisar",Carregar),Tema.Botao("btnListarTodosClientes","Listar Todos",()=>{if(txtBusca.Text.Length==0)Carregar();else txtBusca.Clear();},Tema.Menu)),dgvClientes));Tema.Busca(txtBusca,Carregar);Load+=(_,_)=>Tema.Seguro(Carregar);dgvClientes.CellDoubleClick+=(_,e)=>{if(e.RowIndex>=0)Tema.Seguro(Editar);};}
 public void FocarBusca()=>txtBusca.Focus();
 void Carregar(){Tema.Vincular(dgvClientes,ClienteDAO.Listar(txtBusca.Text.Trim()));Tema.RenomearColuna(dgvClientes,"criado_em","Data de cadastro");}
 void Limpar(){id=0;foreach(var t in new[]{txtNome,txtCpfCnpj,txtTelefone,txtEmail,txtEndereco})t.Clear();txtNome.Focus();}
 void Editar(){var r=Tema.Selecionado(dgvClientes)??throw new InvalidOperationException("Selecione um cliente.");id=Convert.ToInt32(r["id"]);txtNome.Text=r["nome"].ToString();txtCpfCnpj.Text=r["cpf_cnpj"].ToString();txtTelefone.Text=r["telefone"].ToString();txtEmail.Text=r["email"].ToString();txtEndereco.Text=r["endereco"].ToString();}
 void Salvar(){ClienteDAO.Salvar(new Cliente(id,txtNome.Text.Trim(),txtCpfCnpj.Text.Trim(),txtTelefone.Text.Trim(),txtEmail.Text.Trim(),txtEndereco.Text.Trim()));Limpar();Carregar();MessageBox.Show("Cliente salvo com sucesso.");}
 void Excluir(){int alvo=Tema.Id(dgvClientes);if(!Tema.Confirmar("Excluir o cliente selecionado?"))return;ClienteDAO.Excluir(alvo);Limpar();Carregar();}
}
