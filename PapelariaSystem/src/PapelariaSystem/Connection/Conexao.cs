using MySqlConnector;
using System.Data;
namespace Papelaria.DAO;
public static class Conexao {
 public static MySqlConnection Abrir() { var s=Environment.GetEnvironmentVariable("PAPELARIA_MYSQL") ?? File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"conexao.txt")).Trim(); var c=new MySqlConnection(s); try {c.Open(); return c;} catch {c.Dispose(); throw;} }
 public static MySqlCommand Comando(MySqlConnection c, string sql, MySqlTransaction? t, params (string,object?)[] p) {var cmd=new MySqlCommand(sql,c,t); foreach(var (k,v) in p) cmd.Parameters.AddWithValue(k,v??DBNull.Value); return cmd;}
 public static DataTable Consultar(string sql, params (string,object?)[] p) {using var c=Abrir(); using var cmd=Comando(c,sql,null,p); using var r=cmd.ExecuteReader(); var d=new DataTable(); d.Load(r); return d;}
 public static int Executar(string sql, params (string,object?)[] p) {using var c=Abrir(); using var cmd=Comando(c,sql,null,p); return cmd.ExecuteNonQuery();}
}
