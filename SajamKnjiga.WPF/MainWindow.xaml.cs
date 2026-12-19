using System;
using System.Windows;

namespace SajamKnjiga.WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // prozor zauzima 3/4 sirine i visine ekrana, centriran je preko WindowStartupLocation
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;
        }
    }
}
