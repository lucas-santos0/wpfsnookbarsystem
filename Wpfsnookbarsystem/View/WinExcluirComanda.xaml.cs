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
    /// Lógica interna para WinExcluirComanda.xaml
    /// </summary>
    public partial class WinExcluirComanda : Window
    {
        Comanda comandaCliente;
        WinComandaEspecifica telaComandaEspecifica;
        decimal Total;
        public WinExcluirComanda(Comanda comanda, WinComandaEspecifica telaComandaEspec, decimal total)
        {
            InitializeComponent();
            comandaCliente = comanda;
            telaComandaEspecifica = telaComandaEspec;
            Total = total;
            carregarDados();
        }


        private void carregarDados()
        {
            lblNomeCliente.Content = comandaCliente.Cliente;
            lblTotal.Content = Total;
        }


        private void btnExcluir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ComandaDAO.Deletar(comandaCliente.Codigo);
                WinAtendente telaatendente = new WinAtendente();
                telaComandaEspecifica.Close();
                telaatendente.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao exluir Comanda: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
