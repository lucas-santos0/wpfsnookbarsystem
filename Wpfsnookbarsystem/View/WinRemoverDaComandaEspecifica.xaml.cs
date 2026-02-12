using System;
using System.Windows;
using System.Windows.Controls;

namespace Wpfsnookbarsystem
{
    public partial class WinRemoverDaComandaEspecifica : Window
    {
        private Produto produtoAtual;
        private int quantidadeDisponivel;
        private int codigoProduto;
        private int codigoComanda;
        WinComandaEspecifica telaComanda;

        public WinRemoverDaComandaEspecifica(int codigoproduto, int quantidade, WinComandaEspecifica TelaComanda, int CodigoComanda)
        {
            InitializeComponent();

            codigoProduto = codigoproduto;
            quantidadeDisponivel = quantidade;
            telaComanda = TelaComanda;

            CarregarDadosDoProduto();
            codigoComanda = CodigoComanda;
        }

        private void CarregarDadosDoProduto()
        {
            produtoAtual = ProdutoDAO.CarregarDadosProduto(codigoProduto);

            if (produtoAtual != null)
            {
                lblNomeProduto.Content = produtoAtual.Nome;
                lblValorProduto.Content = produtoAtual.Valor.ToString("F2");
                txtQuantidade.Text = quantidadeDisponivel.ToString();
            }
        }

        private void btnExcluir_Click(object sender, RoutedEventArgs e)
        {
            //  Validar quantidade digitada
            if (!int.TryParse(txtQuantidade.Text, out int qtdRemover) || qtdRemover <= 0)
            {
                MessageBox.Show("Digite uma quantidade válida.", "Erro", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Certificar que não está removendo mais do que existe
            if (qtdRemover > quantidadeDisponivel)
            {
                MessageBox.Show("A quantidade inserida é maior do que a disponível na comanda.", "Erro", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Remover do banco
            try
            {
                ProdutosDaComandaDAO.RemoverQuantidade(codigoProduto, qtdRemover);

                telaComanda.CarregarProdutos(codigoComanda);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao remover produto: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
