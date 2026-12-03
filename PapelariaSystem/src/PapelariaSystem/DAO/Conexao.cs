using System;
using System.Data;
using System.IO;
using MySql.Data.MySqlClient;

namespace PapelariaSystem.DAO
{
    public static class Conexao
    {
        private const string StrPadrao =
            "Server=localhost;Port=3306;Database=papelaria_db;Uid=root;Pwd=Uninove10;CharSet=utf8mb4;";

        private static string ObterConnectionString()
        {
            var env = Environment.GetEnvironmentVariable("PAPELARIA_MYSQL");
            if (!string.IsNullOrWhiteSpace(env))
                return env.Trim();

            var arquivo = Path.Combine(AppContext.BaseDirectory, "conexao.txt");
            if (File.Exists(arquivo))
            {
                var conteudo = File.ReadAllText(arquivo).Trim();
                if (!string.IsNullOrWhiteSpace(conteudo))
                    return conteudo;
            }

            return StrPadrao;
        }

        public static MySqlConnection Abrir()
        {
            var c = new MySqlConnection(ObterConnectionString());
            c.Open();
            return c;
        }

        public static MySqlParameter P(string nome, object? valor) => new(nome, valor ?? DBNull.Value);

        public static DataTable Consultar(string sql, params MySqlParameter[] ps)
        {
            using var c = Abrir();
            using var cmd = new MySqlCommand(sql, c);
            cmd.Parameters.AddRange(ps);
            var dt = new DataTable();
            new MySqlDataAdapter(cmd).Fill(dt);
            return dt;
        }

        public static int Executar(string sql, params MySqlParameter[] ps)
        {
            using var c = Abrir();
            using var cmd = new MySqlCommand(sql, c);
            cmd.Parameters.AddRange(ps);
            return cmd.ExecuteNonQuery();
        }

        public static object? Escalar(string sql, params MySqlParameter[] ps)
        {
            using var c = Abrir();
            using var cmd = new MySqlCommand(sql, c);
            cmd.Parameters.AddRange(ps);
            return cmd.ExecuteScalar();
        }
    }
}
