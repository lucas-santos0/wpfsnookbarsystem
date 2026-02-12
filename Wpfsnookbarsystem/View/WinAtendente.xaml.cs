using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Wpfsnookbarsystem
{
    public partial class WinAtendente : Window
    {
        public WinAtendente()
        {
            InitializeComponent();
            CarregarComandas();
        }

        public void CarregarComandas()
        {
            panelComandas.Children.Clear(); // limpa antes de recarregar

            List<Comanda> lista = ComandaDAO.BuscarTodas();

            foreach (var comanda in lista)
            {
                panelComandas.Children.Add(
                    CriarCard(comanda)
                );
            }
        }

        // Criação dos cards
        private Button CriarCard(Comanda comanda)
        {
            Button botao = new Button();
            botao.Margin = new Thickness(2); // MENOR ESPAÇO ENTRE CARDS
            botao.Padding = new Thickness(10);
            botao.Background = Brushes.Transparent;
            botao.BorderThickness = new Thickness(0);
            botao.Width = 310;   // MAIOR
            botao.Height = 240;  // MAIOR
            botao.Tag = comanda;
            botao.Click += btnComandaEspecifica_Click;

            Border borda = new Border();
            borda.Background = (Brush)new BrushConverter().ConvertFromString("#FFD1CFCF");
            borda.CornerRadius = new CornerRadius(0);
            borda.BorderThickness = new Thickness(6);
            borda.BorderBrush = Brushes.Gray;
            borda.Padding = new Thickness(10);
            borda.Width = 290;   
            borda.Height = 220;

            Grid grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());

            // Nome
            Label lblNome = new Label()
            {
                Content = $"Nome: {comanda.Cliente}",
                FontSize = 32,
                FontFamily = new FontFamily("Arial Black"),
                Padding = new Thickness(0)
            };
            Grid.SetRow(lblNome, 0);
            grid.Children.Add(lblNome);

            // Código
            Label lblCodigo = new Label()
            {
                Content = $"Código: {comanda.Codigo}",
                FontSize = 32,
                FontFamily = new FontFamily("Arial Black"),
                Padding = new Thickness(0)
            };
            Grid.SetRow(lblCodigo, 1);
            grid.Children.Add(lblCodigo);

            // Data
            Label lblDataHora = new Label()
            {
                Content = $"Data: {comanda.Criacao}",
                FontSize = 28,
                FontFamily = new FontFamily("Arial Black"),
                Padding = new Thickness(0)
            };
            Grid.SetRow(lblDataHora, 2);
            grid.Children.Add(lblDataHora);

            borda.Child = grid;
            botao.Content = borda;

            return botao;
        }

        // Botões
        private void btnCriarComanda_Click(object sender, RoutedEventArgs e)
        {
            WinCriarComanda telaCriarcomanda = new WinCriarComanda(this);
            telaCriarcomanda.ShowDialog();
        }

        private void btnComandaEspecifica_Click(object sender, RoutedEventArgs e)
        {
            Button botao = sender as Button;
            Comanda comanda = botao.Tag as Comanda;  

            WinComandaEspecifica telaComandaEspecifica = new WinComandaEspecifica(comanda);
            telaComandaEspecifica.Show();
            this.Close();
        }

        private void btnVoltar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow telainicial = new MainWindow();
            telainicial.Show();
            this.Close();
        }
    }
}
