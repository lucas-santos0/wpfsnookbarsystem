using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Wpfsnookbarsystem
{
    public partial class WinComandaEspecifica : Window
    {
        private Comanda comandaCliente;

        public WinComandaEspecifica(Comanda comanda)
        {
            InitializeComponent();
            comandaCliente = comanda;
            CarregarProdutos(comanda.Codigo);
        }

        public void CarregarProdutos(int codigoComanda)
        {
            panelProdutos.Children.Clear();

            List<ProdutosDaComanda> lista = ProdutosDaComandaDAO.BuscarPorComanda(codigoComanda);

            foreach (var item in lista)
            {
                panelProdutos.Children.Add(
                    CriarCardProduto(
                        item.CodigoProduto,
                        item.NomeProduto,
                        item.Quantidade,
                        item.ValorUnitario,
                        item.ValorTotal
                    )
                );
            }

            lblComandaCliente.Content = comandaCliente.Cliente;

            CalcularTotal();
        }

        public void CalcularTotal()
        {
            decimal total = ProdutosDaComandaDAO.SomarTotalDaComanda(comandaCliente.Codigo);

            lblTotal.Content = $"{total}";
        }



        private Button CriarCardProduto(int codigoProduto, string nome, int quantidade, decimal valorUnitario, decimal valorTotal)
        {
            Button botao = new Button
            {
                Margin = new Thickness(5),
                Padding = new Thickness(10),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Width = 310,
                Height = 240,
            };

            botao.Tag = (codigoProduto, quantidade);
            botao.Click += DetalhesDoProduto_Click;

            Border borda = new Border
            {
                Background = (Brush)new BrushConverter().ConvertFromString("#FFD1CFCF"),
                CornerRadius = new CornerRadius(0),
                BorderThickness = new Thickness(6),
                BorderBrush = Brushes.Gray,
                Padding = new Thickness(10),
                Width = 290,
                Height = 220
            };

            Grid grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());

            // Nome do produto
            Label lblNome = new Label
            {
                Content = $"{nome}",
                FontSize = 26,
                FontFamily = new FontFamily("Arial Black"),
                Padding = new Thickness(0)
            };
            Grid.SetRow(lblNome, 0);
            grid.Children.Add(lblNome);

            // Quantidade
            Label lblQtd = new Label
            {
                Content = $"Quantidade: {quantidade}",
                FontSize = 26,
                FontFamily = new FontFamily("Arial Black"),
                Padding = new Thickness(0)
            };
            Grid.SetRow(lblQtd, 1);
            grid.Children.Add(lblQtd);

            // Valor Unitário
            Label lblValorUnitario = new Label
            {
                Content = $"Valor : R$ {valorUnitario:F2}",
                FontSize = 24,
                FontFamily = new FontFamily("Arial Black"),
                Padding = new Thickness(0)
            };
            Grid.SetRow(lblValorUnitario, 2);
            grid.Children.Add(lblValorUnitario);

            // Valor Total
            Label lblValorTotal = new Label
            {
                Content = $"Total: R$ {valorTotal:F2}",
                FontSize = 28,
                FontFamily = new FontFamily("Arial Black"),
                Padding = new Thickness(0),
                Foreground = Brushes.DarkGreen
            };
            Grid.SetRow(lblValorTotal, 3);
            grid.Children.Add(lblValorTotal);

            borda.Child = grid;
            botao.Content = borda;

            return botao;
        }

        private void btnVoltar_Click(object sender, RoutedEventArgs e)
        {
            WinAtendente telaatendente = new WinAtendente();
            telaatendente.Show();
            this.Close();
        }

        private void btnAdicionarNaComanda_Click(object sender, RoutedEventArgs e)
        {
            WinAdicionarNaComandaEspecifica telaAdicionarNaComandaEspecifica = new WinAdicionarNaComandaEspecifica(comandaCliente.Codigo, this);
            telaAdicionarNaComandaEspecifica.ShowDialog();
        }

        private void DetalhesDoProduto_Click(object sender, RoutedEventArgs e)
        {
            Button botao = sender as Button;

            // RECEBENDO A TUPLA:
            var dados = ((int codigoProduto, int quantidade))botao.Tag;

            int codigo = dados.codigoProduto;
            int quantidade = dados.quantidade;

            WinDetalhesProduto telaDetalhesProduto = new WinDetalhesProduto(codigo, quantidade, this, comandaCliente.Codigo);
            telaDetalhesProduto.ShowDialog();
        }

        private void btnFinalizarCompra_Click(object sender, RoutedEventArgs e)
        {
            decimal total = Convert.ToDecimal(lblTotal.Content);
            WinExcluirComanda telaexcluirComanda = new WinExcluirComanda(comandaCliente, this, total);
            telaexcluirComanda.ShowDialog();

        }
    }
}
