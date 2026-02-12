using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Wpfsnookbarsystem
{
    /// <summary>
    /// Lógica interna para WinDetalhesProduto.xaml
    /// </summary>
    public partial class WinDetalhesProduto : Window
    {
        private Produto produtoAtual;
        private int Quantidade;
        WinComandaEspecifica telaComanda;
        private int codigoComanda;
        public WinDetalhesProduto(int codigoProduto, int quantidade, WinComandaEspecifica TelaComanda, int CodigoComanda)
        {
            InitializeComponent();

            telaComanda = TelaComanda;
            Quantidade = quantidade;   // <-- salvar a quantidade

            carregarDadosDoProduto(codigoProduto, quantidade);
            codigoComanda = CodigoComanda;
        }


        private void carregarDadosDoProduto(int codigo, int quantidade)
        {
            produtoAtual = ProdutoDAO.CarregarDadosProduto(codigo);

            if (produtoAtual != null)
            {
                lblNomeProduto.Content = produtoAtual.Nome;
                lblValorProduto.Content = produtoAtual.Valor.ToString("F2");
                lblQuantidade.Content = quantidade.ToString("F2");
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnExcluir_Click(object sender, RoutedEventArgs e)
        {
            WinRemoverDaComandaEspecifica telaRemoverproduto = new WinRemoverDaComandaEspecifica(produtoAtual.Codigo, Quantidade, telaComanda, codigoComanda);
            telaRemoverproduto.ShowDialog();
            this.Close();


        }
    }
}
