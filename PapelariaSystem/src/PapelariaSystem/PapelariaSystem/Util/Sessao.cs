using System;
using System.Collections.Generic;
using System.Text;

namespace PapelariaSystem.Util
{
    public static class Sessao
    {
        public static int Id;
        public static string Nome = "";
        public static string Perfil = "";   // ADMIN | VENDEDOR | ESTOQUISTA
        public static void Limpar() { Id = 0; Nome = ""; Perfil = ""; }
    }
}