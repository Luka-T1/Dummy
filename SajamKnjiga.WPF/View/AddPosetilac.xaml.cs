using System;
using System.Windows;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View
{
    /// <summary>
    /// Interaction logic for AddPosetilac.xaml
    /// </summary>
    // Po uzoru na AddVehicle iz ValidationExample (vezbe 8)
    public partial class AddPosetilac : Window
    {
        public PosetilacDTO Posetilac { get; set; }

        private readonly PosetilacController _posetilacController;

        public AddPosetilac(PosetilacController posetilacController)
        {
            InitializeComponent();
            DataContext = this;
            Posetilac = new PosetilacDTO();
            _posetilacController = posetilacController;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!Posetilac.IsValid)
            {
                MessageBox.Show(this, "Posetilac ne moze biti dodat. Nisu sva polja ispravno popunjena.", "Dodavanje posetioca");
                return;
            }

            if (_posetilacController.Add(Posetilac.ToPosetilac()) == null)
            {
                MessageBox.Show(this, "Posetilac sa tim brojem clanske karte vec postoji.", "Dodavanje posetioca");
                return;
            }

            DialogResult = true;
        }
    }
}
