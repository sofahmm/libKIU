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

namespace BibliotDistant.Windows
{
    /// <summary>
    /// Логика взаимодействия для MenuBibliotWindow.xaml
    /// </summary>
    public partial class MenuBibliotWindow : Window
    {
        public MenuBibliotWindow()
        {
            InitializeComponent();

        }

        private void readerBtn_Click(object sender, RoutedEventArgs e)
        {
            navigationFrame.NavigationService.Navigate(new Pages.ReaderPage());
        }

        private void bookBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void authorsBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
