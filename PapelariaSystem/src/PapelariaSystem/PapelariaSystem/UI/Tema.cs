using System;
using System.Collections.Generic;
using System.Text;
namespace PapelariaSystem.UI
{
    public static class Tema
    {
        // Paleta oficial do PDF
        public static readonly Color FundoPrincipal = ColorTranslator.FromHtml("#F4F8FC");
        public static readonly Color Cartao = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color MenuLateral = ColorTranslator.FromHtml("#E6F0FA");
        public static readonly Color AzulPrimario = ColorTranslator.FromHtml("#4A89DC");
        public static readonly Color AzulProfundo = ColorTranslator.FromHtml("#2C5E9E");
        public static readonly Color VerdeMenta = ColorTranslator.FromHtml("#E6F7F1");
        public static readonly Color CoralPastel = ColorTranslator.FromHtml("#FDECE8");
        public static readonly Color Lavanda = ColorTranslator.FromHtml("#EFEAFA");

        // Textos para dar contraste sobre os fundos pastel
        public static readonly Color TextoVerde = ColorTranslator.FromHtml("#1E7A58");
        public static readonly Color TextoCoral = ColorTranslator.FromHtml("#C0452B");
        public static readonly Color TextoLavanda = ColorTranslator.FromHtml("#6B4FB3");
        public static readonly Color TextoComum = ColorTranslator.FromHtml("#2B3A4A");

        public static readonly Font FonteNormal = new("Segoe UI", 10f);
        public static readonly Font FonteNegrito = new("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font FonteTitulo = new("Segoe UI", 16f, FontStyle.Bold);
        public static readonly Font FonteKpi = new("Segoe UI", 20f, FontStyle.Bold);
    }
}