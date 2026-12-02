using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using static PapelariaSystem.DAO.Conexao;

namespace PapelariaSystem.DAO
{
    public static class CategoriaDAO
    {
        public static DataTable Listar() => Consultar("SELECT id, nome FROM categorias ORDER BY nome");
        public static void Inserir(string nome) =>
            Executar("INSERT INTO categorias (nome) VALUES (@n)", P("@n", nome));
    }
}