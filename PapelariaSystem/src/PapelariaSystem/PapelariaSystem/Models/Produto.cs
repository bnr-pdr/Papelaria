using System;
using System.Collections.Generic;
using System.Text;

namespace PapelariaSystem.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string CodigoBarras { get; set; } = "";
        public string Nome { get; set; } = "";
        public string? Marca { get; set; }
        public int CategoriaId { get; set; }
        public decimal PrecoCusto { get; set; }
        public decimal PrecoVenda { get; set; }
        public bool Ativo { get; set; } = true;
        // tabela estoque
        public int QuantidadeAtual { get; set; }
        public int EstoqueMinimo { get; set; }
        public string? Localizacao { get; set; }
    }
}
