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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpfsnookbarsystem
{
    /// <summary>
    /// Interação lógica para MainWindow.xam
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnAdimistrador_Click(object sender, RoutedEventArgs e)
        {
            WinAdministrador telaAdiministrador = new WinAdministrador();
            telaAdiministrador.Show();
            this.Close();

        }

        private void btnAtendente_Click(object sender, RoutedEventArgs e)
        {
            WinAtendente telaAtendente = new WinAtendente();
            telaAtendente.Show();
            this.Close();
        }

        private void btnFechar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


    }
}
