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
    /// Lógica interna para WinEditarProduto.xaml
    /// </summary>

    

    public partial class WinEditarProduto : Window
    {
        private Produto produtoAtual;
        private WinAdministrador telaAdm;

        public WinEditarProduto(int codigoProduto, WinAdministrador telaADM)
        {
            InitializeComponent();
            telaAdm = telaADM;
            CarregarDados(codigoProduto);
        }

        private void CarregarDados(int codigo)
        {
             produtoAtual = ProdutoDAO.CarregarDadosProduto(codigo);

            if (produtoAtual != null)
            {
                txtNomeProduto.Text = produtoAtual.Nome;
                txtValorProduto.Text = produtoAtual.Valor.ToString("F2");
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnAtualizar_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                produtoAtual.Nome = txtNomeProduto.Text;
                produtoAtual.Valor = Convert.ToDecimal(txtValorProduto.Text);

                ProdutoDAO.Atualizar(produtoAtual);
                telaAdm.CarregarProdutos();

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao Atualizar produto: " + ex.Message);
            }
            
            
        }

        private void btnExcluir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                produtoAtual.Nome = txtNomeProduto.Text;
                produtoAtual.Valor = Convert.ToDecimal(txtValorProduto.Text);

                ProdutoDAO.Deletar(produtoAtual);
                telaAdm.CarregarProdutos();

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao Atualizar produto: " + ex.Message);
            }
            
            

            this.Close();
            

        }
    }
}
