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
    /// Lógica interna para WinCriarComanda.xaml
    /// </summary>
    public partial class WinCriarComanda : Window
    {
        private WinAtendente telaAtend;
        private Comanda comandaNova;
        public WinCriarComanda(WinAtendente telaATEND)
        {
            InitializeComponent();
            telaAtend = telaATEND;
            comandaNova = new Comanda();

        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnCriar_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                comandaNova.Cliente = txtNomeCliente.Text;
                DateTime dataHora = DateTime.Now;
                comandaNova.Criacao = dataHora;

                ComandaDAO.Criar(comandaNova);
                telaAtend.CarregarComandas();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao Criar Comanda: " + ex.Message);
            }
            
            
        }
    }
}
