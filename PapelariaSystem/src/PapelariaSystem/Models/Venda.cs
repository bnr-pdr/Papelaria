using System;
using System.Collections.Generic;
using System.Text;

namespace PapelariaSystem.Models
{
    public class Venda
    {
        public int Id { get; set; }
        public int? ClienteId { get; set; }
        public int UsuarioId { get; set; }
        public string FormaPagamento { get; set; } = "PIX";
        public List<ItemVenda> Itens { get; set; } = new();
        public decimal ValorBruto => Itens.Sum(i => i.Quantidade * i.PrecoUnitario);
        public decimal DescontoTotal => Itens.Sum(i => i.DescontoItem);
        public decimal ValorTotal => ValorBruto - DescontoTotal;
    }
}