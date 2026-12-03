using System;
using System.Collections.Generic;
using System.Linq;

namespace PapelariaSystem.Models
{
    public class ItemPedidoCompra
    {
        public int ProdutoId { get; set; }
        public string Produto { get; set; } = "";
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal => Quantidade * PrecoUnitario;
    }

    public class PedidoCompra
    {
        public int Id { get; set; }
        public int FornecedorId { get; set; }
        public int UsuarioId { get; set; }
        public DateTime DataPedido { get; set; } = DateTime.Today;
        public DateTime? PrevisaoEntrega { get; set; }
        public List<ItemPedidoCompra> Itens { get; set; } = new();
        public decimal ValorTotal => Itens.Sum(i => i.Subtotal);
    }
}
