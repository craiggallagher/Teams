using System.Windows;
using Wpf.Ui.Controls;
using Teams.Desktop.ViewModels;

namespace Teams.Desktop
{
    public partial class MainWindow : FluentWindow
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new TeamsViewModel();
        }
    }
}