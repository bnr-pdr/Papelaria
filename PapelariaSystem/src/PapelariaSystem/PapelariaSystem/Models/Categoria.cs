using System;
using System.Collections.Generic;
using System.Text;

namespace PapelariaSystem.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public string? Descricao { get; set; }
    }
}