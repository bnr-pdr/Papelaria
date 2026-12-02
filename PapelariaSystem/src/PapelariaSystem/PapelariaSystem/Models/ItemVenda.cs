using System;
using System.Collections.Generic;
using System.Text;

namespace PapelariaSystem.Models
{
    public class ItemVenda
    {
        public int ProdutoId { get; set; }
        public string Produto { get; set; } = "";
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal DescontoUnitario { get; set; }
        public decimal DescontoItem => Quantidade * DescontoUnitario;
        public decimal Subtotal => Quantidade * (PrecoUnitario - DescontoUnitario);
    }
}