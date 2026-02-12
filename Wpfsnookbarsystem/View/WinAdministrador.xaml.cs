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
    /// Lógica interna para WinAdministrador.xaml
    /// </summary>
    public partial class WinAdministrador : Window
    {
        public WinAdministrador()
        {
            InitializeComponent();
            CarregarProdutos();
        }
        public void CarregarProdutos()
        {
            panelProdutos.Children.Clear(); // limpa antes de recarregar

            List<Produto> lista = ProdutoDAO.BuscarTodos();

            foreach (var produto in lista)
            {
                panelProdutos.Children.Add(
                    CriarCard(produto.Nome, produto.Codigo.ToString(), produto.Valor.ToString())
                );
            }
        }

        private Button CriarCard(string nome, string codigo, string valor)
        {
            Button botao = new Button();
            botao.Margin = new Thickness(2); // MENOR ESPAÇO ENTRE CARDS
            botao.Padding = new Thickness(10);
            botao.Background = Brushes.Transparent;
            botao.BorderThickness = new Thickness(0);
            botao.Width = 300;   // MAIOR
            botao.Height = 240;  // MAIOR
            botao.Tag = codigo;
            botao.Click += btnEditarProduto_Click;

            Border borda = new Border();
            borda.Background = (Brush)new BrushConverter().ConvertFromString("#FFD1CFCF");
            borda.CornerRadius = new CornerRadius(0);
            borda.BorderThickness = new Thickness(6);
            borda.BorderBrush = Brushes.Gray;
            borda.Padding = new Thickness(10);
            borda.Width = 280;
            borda.Height = 220;

            Grid grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());

            // Nome
            Label lblNome = new Label()
            {
                Content = $"{nome}",
                FontSize = 32,
                FontFamily = new FontFamily("Arial Black"),
                Padding = new Thickness(0)
            };
            Grid.SetRow(lblNome, 0);
            grid.Children.Add(lblNome);

            // Código
            Label lblCodigo = new Label()
            {
                Content = $"Codigo: {codigo}",
                FontSize = 32,
                FontFamily = new FontFamily("Arial Black"),
                Padding = new Thickness(0)
            };
            Grid.SetRow(lblCodigo, 1);
            grid.Children.Add(lblCodigo);

            // Data
            Label lblValor = new Label()
            {
                Content = $"Valor: {valor}",
                FontSize = 28,
                FontFamily = new FontFamily("Arial Black"),
                Padding = new Thickness(0)
            };
            Grid.SetRow(lblValor, 2);
            grid.Children.Add(lblValor);

            borda.Child = grid;
            botao.Content = borda;

            return botao;
        }


        private void btnAdicionar_Click(object sender, RoutedEventArgs e)
        {
            WinAdicionarProduto telaadicionarproduto = new WinAdicionarProduto(this);
            telaadicionarproduto.ShowDialog();

        }
        private void btnEditarProduto_Click(object sender, RoutedEventArgs e)
        {
            Button botao = sender as Button;

            int codigo = Convert.ToInt32(botao.Tag);


            WinEditarProduto telaEditarProduto = new WinEditarProduto(codigo, this);
            telaEditarProduto.ShowDialog();
        }

        private void btnVoltar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow telainicial = new MainWindow();
            telainicial.Show();
            this.Close();
        }
    }
}
