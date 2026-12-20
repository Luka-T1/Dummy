using System;
using System.Windows;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View
{
    /// <summary>
    /// Interaction logic for AddAutor.xaml
    /// </summary>
    // Po uzoru na AddVehicle iz ValidationExample (vezbe 8)
    public partial class AddAutor : Window
    {
        public AutorDTO Autor { get; set; }

        private readonly AutorController _autorController;

        public AddAutor(AutorController autorController)
        {
            InitializeComponent();
            DataContext = this;
            Autor = new AutorDTO();
            _autorController = autorController;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!Autor.IsValid)
            {
                MessageBox.Show(this, "Autor ne moze biti dodat. Nisu sva polja ispravno popunjena.", "Dodavanje autora");
                return;
            }

            if (_autorController.Add(Autor.ToAutor()) == null)
            {
                MessageBox.Show(this, "Autor sa tim brojem licne karte vec postoji.", "Dodavanje autora");
                return;
            }

            DialogResult = true;
        }
    }
}
