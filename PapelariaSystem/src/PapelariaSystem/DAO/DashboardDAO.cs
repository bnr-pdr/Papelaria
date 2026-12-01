using System.Data;
namespace Papelaria.DAO;
public static class DashboardDAO {
 public static DataTable Indicadores()=>Conexao.Consultar("SELECT (SELECT COALESCE(SUM(valor_total),0) FROM vendas WHERE status='CONCLUIDA' AND DATE(data_venda)=CURDATE()) AS faturamento,(SELECT COUNT(*) FROM vendas WHERE status='CONCLUIDA' AND DATE(data_venda)=CURDATE()) AS vendas,(SELECT COUNT(*) FROM estoque e JOIN produtos p ON p.id=e.produto_id WHERE p.ativo=1 AND e.quantidade_atual<=e.estoque_minimo) AS baixo,(SELECT COUNT(*) FROM promocoes WHERE ativa=1 AND CURDATE() BETWEEN data_inicio AND data_fim) AS promocoes");
 public static DataTable Baixo()=>Conexao.Consultar("SELECT p.id,p.nome,e.quantidade_atual,e.estoque_minimo FROM produtos p JOIN estoque e ON e.produto_id=p.id WHERE p.ativo=1 AND e.quantidade_atual<=e.estoque_minimo ORDER BY e.quantidade_atual,p.nome");
}
