using System;
using System.Collections.Generic;
using System.Text;
namespace PapelariaSystem.Models
{
    public class Fornecedor
    {
        public int Id { get; set; }
        public string RazaoSocial { get; set; } = "";
        public string? NomeFantasia { get; set; }
        public string Cnpj { get; set; } = "";
        public string Telefone { get; set; } = "";
        public string? Email { get; set; }
        public string? ContatoResponsavel { get; set; }
    }
}