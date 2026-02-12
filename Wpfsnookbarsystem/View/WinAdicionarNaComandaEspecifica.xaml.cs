using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Wpfsnookbarsystem
{
    public partial class WinAdicionarNaComandaEspecifica : Window
    {
        private int codigoComanda;
        private WinComandaEspecifica telaComandaEspecifica;

        public WinAdicionarNaComandaEspecifica(int codigo, WinComandaEspecifica telaComandaespecifica)
        {
            InitializeComponent();
            codigoComanda = codigo;
            telaComandaEspecifica = telaComandaespecifica;
            CarregarProdutos();
        }

        // ==============================
        //  CARREGA LISTA DE PRODUTOS
        // ==============================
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

        // ==============================
        //  CRIA UM CARD DE PRODUTO
        // ==============================
        private Button CriarCard(string nome, string codigo, string valor)
        {
            Button botao = new Button
            {
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(0),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Height = 70,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                Tag = codigo
            };

            Border borda = new Border
            {
                Width = 540,
                Background = (Brush)new BrushConverter().ConvertFromString("#FFD1CFCF"),
                CornerRadius = new CornerRadius(0),
                BorderThickness = new Thickness(4),
                BorderBrush = Brushes.Gray,
                Padding = new Thickness(10)
            };


            botao.Click += btnAdicionarNaComanda_Click;

            // Estilo simples para remover hover exagerado
            Style style = new Style(typeof(Button));
            style.Setters.Add(new Setter(Button.BorderThicknessProperty, new Thickness(0)));
            style.Setters.Add(new Setter(Button.PaddingProperty, new Thickness(0)));
            botao.Style = style;


            // Grid interno
            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Nome
            Label lblNome = new Label
            {
                Content = nome,
                FontSize = 24,
                FontFamily = new FontFamily("Arial Black"),
                Foreground = Brushes.Black,
                Padding = new Thickness(0)
            };
            Grid.SetColumn(lblNome, 0);
            grid.Children.Add(lblNome);

            // Separador
            Label sep = new Label
            {
                Content = "|",
                FontSize = 24,
                FontFamily = new FontFamily("Arial Black"),
                Foreground = Brushes.Black,
                Padding = new Thickness(20, 0, 20, 0)
            };
            Grid.SetColumn(sep, 1);
            grid.Children.Add(sep);

            // Valor
            Label lblValor = new Label
            {
                Content = $"R$ {valor}",
                FontSize = 24,
                FontFamily = new FontFamily("Arial Black"),
                Foreground = Brushes.Black,
                Padding = new Thickness(0)
            };
            Grid.SetColumn(lblValor, 2);
            grid.Children.Add(lblValor);

            borda.Child = grid;
            botao.Content = borda;

            return botao;
        }

       
        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnAdicionarNaComanda_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button botao = (Button)sender;

                int codigoProduto = int.Parse(botao.Tag.ToString());

                Produto produto = ProdutoDAO.CarregarDadosProduto(codigoProduto);

                if (produto == null)
                {
                    MessageBox.Show("Produto não encontrado!");
                    return;
                }

                ProdutosDaComandaDAO.AdicionarNaComanda(
                    codigoComanda,
                    produto.Codigo,
                    produto.Valor
                );

                telaComandaEspecifica.CarregarProdutos(codigoComanda);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao Adicionar produto: " + ex.Message);
            }
        }
    }
}
