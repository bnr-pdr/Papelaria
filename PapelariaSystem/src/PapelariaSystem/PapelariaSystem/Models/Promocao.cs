using System;
using System.Collections.Generic;
using System.Text;
namespace PapelariaSystem.Models
{
    public class Promocao
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public string? Descricao { get; set; }
        public DateTime DataInicio { get; set; } = DateTime.Today;
        public DateTime DataFim { get; set; } = DateTime.Today.AddDays(7);
        public bool Ativa { get; set; } = true;
    }
}
