using Papelaria.DAO;
namespace Papelaria.Formularios;
public class FrmLogin:Form {
 readonly TextBox txtLogin=Tema.Campo("txtLogin",50),txtSenha=Tema.Campo("txtSenha",255,true);
 public FrmLogin(){
  Name="FrmLogin";Tema.Janela(this,"Login de Usuário");Size=new Size(920,560);MinimumSize=new Size(820,500);
  var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Padding=new Padding(24)};
  layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,45));layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,55));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));
  var marca=new FlowLayoutPanel{AutoSize=true,FlowDirection=FlowDirection.TopDown,WrapContents=false,BackColor=Tema.Menu,Padding=new Padding(24),Margin=System.Windows.Forms.Padding.Empty};
  marca.Controls.Add(Tema.Titulo("Papelaria & Escritório"));
  marca.Controls.Add(new Label{Text="Sistema Integrado de Gestão Comercial\nControle de Estoque e Ponto de Venda",AutoSize=true,MaximumSize=new Size(310,0),Margin=new Padding(3,8,3,24)});
  marca.Controls.Add(new Label{Text="Banco de dados: MySQL (papelaria_db)\nPerfis: Administrador, Vendedor e Estoquista",AutoSize=true,MaximumSize=new Size(310,0)});
  var entrar=Tema.Botao("btnEntrarSistema","Entrar no Sistema",Entrar);
  Button? alternar=null;alternar=Tema.Botao("btnAlternarSenha","Mostrar",()=>{txtSenha.UseSystemPasswordChar=!txtSenha.UseSystemPasswordChar;alternar!.Text=txtSenha.UseSystemPasswordChar?"Mostrar":"Ocultar";},Tema.Menu);
  var sair=Tema.Botao("btnSairSistema","Sair",()=>{if(Tema.Confirmar("Encerrar o sistema?"))Application.Exit();},Tema.Coral);
  txtLogin.Width=300;txtSenha.Width=190;
  var linhaSenha=new FlowLayoutPanel{AutoSize=true,WrapContents=false,Margin=System.Windows.Forms.Padding.Empty,Padding=System.Windows.Forms.Padding.Empty};
  txtSenha.Margin=new Padding(3,10,3,3);alternar.MinimumSize=new Size(88,30);alternar.Margin=new Padding(8,3,3,3);linhaSenha.Controls.AddRange(new Control[]{txtSenha,alternar});
  var form=new FlowLayoutPanel{AutoSize=true,FlowDirection=FlowDirection.TopDown,WrapContents=false,BackColor=Tema.Branco,Padding=new Padding(24),Margin=System.Windows.Forms.Padding.Empty};
  form.Controls.Add(Tema.Titulo("Acesso ao Sistema"));
  form.Controls.Add(new Label{Text="Informe suas credenciais cadastradas.",AutoSize=true,Margin=new Padding(6,0,6,14)});
  form.Controls.Add(Tema.Rotulo("Login do Usuário *",txtLogin));form.Controls.Add(Tema.Rotulo("Senha *",linhaSenha));
  var acoes=new FlowLayoutPanel{AutoSize=true,WrapContents=false,Margin=new Padding(3,12,3,3)};acoes.Controls.AddRange(new Control[]{entrar,sair});form.Controls.Add(acoes);
  layout.Controls.Add(Centralizar(marca,Tema.Menu),0,0);layout.Controls.Add(Centralizar(form,Tema.Branco),1,0);Controls.Add(layout);AcceptButton=entrar;
 }
 static TableLayoutPanel Centralizar(Control c,Color cor){var p=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,BackColor=cor};p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));p.RowStyles.Add(new RowStyle(SizeType.Percent,50));p.RowStyles.Add(new RowStyle(SizeType.AutoSize));p.RowStyles.Add(new RowStyle(SizeType.Percent,50));c.Anchor=AnchorStyles.None;p.Controls.Add(c,0,1);return p;}
 void Entrar(){if(string.IsNullOrWhiteSpace(txtLogin.Text)||string.IsNullOrWhiteSpace(txtSenha.Text))throw new ArgumentException("Informe login e senha.");var u=UsuarioDAO.Autenticar(txtLogin.Text.Trim(),txtSenha.Text);if(u==null)throw new InvalidOperationException("Login ou senha inválidos, ou conta inativa.");txtSenha.Clear();Hide();try{using var principal=new FrmPrincipal(u);principal.ShowDialog();}finally{Show();txtLogin.Focus();}}
}
