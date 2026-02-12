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
    /// Lógica interna para WinAdicionarProduto.xaml
    /// </summary>
    public partial class WinAdicionarProduto : Window
    {
        private WinAdministrador telaAdm;
        private Produto produtoNovo;
        public WinAdicionarProduto(WinAdministrador telaADM)
        {
            InitializeComponent();
            telaAdm = telaADM;
            produtoNovo = new Produto();
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnAdicionar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                produtoNovo.Nome = txtNomeProduto.Text;
                produtoNovo.Valor = Convert.ToDecimal(txtValorProduto.Text);

                ProdutoDAO.Adicionar(produtoNovo);
                telaAdm.CarregarProdutos();

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao Adicionar produto: " + ex.Message);
            }

        }
    }
}
