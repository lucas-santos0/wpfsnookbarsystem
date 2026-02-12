using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wpfsnookbarsystem
{
    internal class ProdutosDaComanda
    {
        public int Codigo { get; set; }
        public int CodigoComanda { get; set; }
        public int CodigoProduto { get; set; }
        public string NomeProduto { get; set; }
        public int Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal ValorTotal { get; set; }
    }
}
