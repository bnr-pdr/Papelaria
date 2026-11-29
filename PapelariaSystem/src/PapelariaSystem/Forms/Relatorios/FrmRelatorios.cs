using System.Data;
using System.Text;
using Papelaria.DAO;
using Papelaria.Model;
namespace Papelaria.Formularios;
public class FrmRelatorios:Form {
 readonly Usuario sessao;
 readonly DateTimePicker dtInicio=new(){Name="dtInicio",Format=DateTimePickerFormat.Custom,CustomFormat="dd/MM/yyyy"},dtFim=new(){Name="dtFim",Format=DateTimePickerFormat.Custom,CustomFormat="dd/MM/yyyy"};
 readonly ComboBox cboPagamento=new(){Name="cboPagamento",DropDownStyle=ComboBoxStyle.DropDownList,Width=190};
 readonly DataGridView dgvVendas=Tema.Grade("dgvVendas"),dgvItens=Tema.Grade("dgvItens");
 readonly Label lblTotal=new(){AutoSize=true,Font=new Font("Segoe UI",12,FontStyle.Bold),Margin=new Padding(4,12,12,4)};
 readonly Label lblSemVendas=new(){AutoSize=true,Text="Nenhuma venda encontrada para o período e os filtros selecionados.",Margin=new Padding(8,8,8,8),Visible=false};
 readonly Button btnEstornarVenda;
 readonly RowStyle linhaSemVendas=new(SizeType.Absolute,0);
 DataTable dados=new();bool carregando;
 public FrmRelatorios(Usuario u){
  if(u.Perfil=="ESTOQUISTA")throw new UnauthorizedAccessException("Seu perfil não permite acessar relatórios.");sessao=u;Name="FrmRelatorios";Tema.Janela(this,"Histórico de Vendas & Relatórios");
  foreach(var valor in new[]{"","PIX","DINHEIRO","CARTAO_DEBITO","CARTAO_CREDITO"})cboPagamento.Items.Add(new Tema.Opcao(valor,valor==""?"Todos":Tema.Pagamento(valor)));
  cboPagamento.SelectedIndex=0;btnEstornarVenda=Tema.Botao("btnEstornarVenda","Cancelar / Estornar Venda",Estornar,Tema.Coral);btnEstornarVenda.Enabled=false;
  var filtros=Tema.Linha(Tema.Rotulo("Data inicial",dtInicio),Tema.Rotulo("Data final",dtFim),Tema.Rotulo("Forma de pagamento",cboPagamento),Tema.Botao("btnFiltrarRelatorio","Filtrar Período",Carregar),Tema.Botao("btnExportarRelatorio","Exportar Relatório",Exportar,Tema.Menu));
  // Agrupa o título com a tabela de itens: somente as grades ocupam o espaço flexível.
  var detalhes=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,Margin=Padding.Empty};
  detalhes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
  detalhes.RowStyles.Add(new RowStyle(SizeType.AutoSize));detalhes.RowStyles.Add(new RowStyle(SizeType.Percent,100));
  var tituloItens=Tema.Titulo("Itens da venda selecionada");tituloItens.Dock=DockStyle.Top;tituloItens.Margin=new Padding(0,8,0,8);
  dgvItens.Margin=Padding.Empty;detalhes.Controls.Add(tituloItens,0,0);detalhes.Controls.Add(dgvItens,0,1);
  var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=6,Padding=new Padding(20),AutoScroll=false};
  layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
  for(int i=0;i<3;i++)layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
  layout.RowStyles.Add(linhaSemVendas);layout.RowStyles.Add(new RowStyle(SizeType.Percent,50));layout.RowStyles.Add(new RowStyle(SizeType.Percent,50));
  var topo=new Control[]{Tema.Titulo("Histórico de vendas e relatórios"),filtros,Tema.Linha(lblTotal,btnEstornarVenda)};
  for(int i=0;i<topo.Length;i++){topo[i].Dock=DockStyle.Top;topo[i].Margin=new Padding(0,0,0,8);layout.Controls.Add(topo[i],0,i);}
  lblSemVendas.Dock=DockStyle.Fill;lblSemVendas.Margin=new Padding(0,4,0,4);layout.Controls.Add(lblSemVendas,0,3);
  dgvVendas.Margin=new Padding(0,0,0,8);layout.Controls.Add(dgvVendas,0,4);layout.Controls.Add(detalhes,0,5);
  Controls.Add(layout);
  Load+=(_,_)=>Tema.Seguro(Carregar);dgvVendas.SelectionChanged+=(_,_)=>{if(!carregando)Tema.Seguro(Detalhar);};
 }
 void Carregar(){
  if(dtFim.Value.Date<dtInicio.Value.Date)throw new ArgumentException("Data final deve ser igual ou posterior à inicial.");
  dados=RelatorioDAO.Listar(dtInicio.Value,dtFim.Value,(cboPagamento.SelectedItem as Tema.Opcao)?.Valor??"");
  carregando=true;try{Tema.Vincular(dgvVendas,dados);Tema.RenomearColuna(dgvVendas,"id","Venda");}finally{carregando=false;}
  lblTotal.Text="Faturamento concluído: "+Tema.Dinheiro(dados.AsEnumerable().Where(r=>r["status"].ToString()=="CONCLUIDA").Sum(r=>Convert.ToDecimal(r["valor_total"])));
  bool semVendas=dados.Rows.Count==0;lblSemVendas.Visible=semVendas;linhaSemVendas.Height=semVendas?lblSemVendas.GetPreferredSize(Size.Empty).Height+16:0;Detalhar();
 }
 void Detalhar(){var r=Tema.Selecionado(dgvVendas);btnEstornarVenda.Enabled=r!=null&&r["status"].ToString()=="CONCLUIDA";if(r==null){dgvItens.DataSource=null;return;}Tema.Vincular(dgvItens,RelatorioDAO.Itens(Convert.ToInt32(r["id"])));}
 void Estornar(){var r=Tema.Selecionado(dgvVendas)??throw new InvalidOperationException("Selecione uma venda.");if(r["status"].ToString()!="CONCLUIDA")throw new InvalidOperationException("Esta venda já foi cancelada e não pode ser estornada novamente.");int id=Convert.ToInt32(r["id"]);if(Tema.Confirmar($"Estornar venda #{id} e devolver os itens ao estoque?")){RelatorioDAO.Estornar(id,sessao.Id);Carregar();MessageBox.Show("Venda estornada com sucesso.");}}
 static string Csv(object? x){var s=Convert.ToString(x,Tema.Cultura)??"";if(s.Length>0&&"=+-@\t\r".Contains(s[0]))s="'"+s;return "\""+s.Replace("\"","\"\"")+"\"";}
 static object? ValorCsv(DataRow r,DataColumn c)=>c.ColumnName switch{"forma_pagamento"=>Tema.Pagamento(r[c].ToString()??""),"status"=>Tema.Status(r[c].ToString()??""),"data_venda"=>Convert.ToDateTime(r[c]).ToString("dd/MM/yyyy HH:mm:ss",Tema.Cultura),_=>r[c]};
 void Exportar(){using var d=new SaveFileDialog{Filter="CSV (*.csv)|*.csv",FileName="relatorio_vendas.csv"};if(d.ShowDialog()!=DialogResult.OK)return;var s=new StringBuilder();s.AppendLine(string.Join(";",dados.Columns.Cast<DataColumn>().Select(c=>Csv(c.ColumnName=="id"?"Venda":Tema.Cabecalho(c.ColumnName)))));foreach(DataRow r in dados.Rows)s.AppendLine(string.Join(";",dados.Columns.Cast<DataColumn>().Select(c=>Csv(ValorCsv(r,c)))));s.AppendLine(string.Join(";",new[]{Csv(lblTotal.Text),"","","","","",""}));File.WriteAllText(d.FileName,s.ToString(),new UTF8Encoding(true));MessageBox.Show("Relatório exportado com sucesso.");}
}
