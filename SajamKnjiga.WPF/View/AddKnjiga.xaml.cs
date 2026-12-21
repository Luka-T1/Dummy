using System;
using System.Collections.ObjectModel;
using System.Windows;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.Models;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View
{
    /// <summary>
    /// Interaction logic for AddKnjiga.xaml
    /// </summary>
    // Po uzoru na AddVehicle iz ValidationExample (vezbe 8)
    public partial class AddKnjiga : Window
    {
        public KnjigaDTO Knjiga { get; set; }
        public ObservableCollection<IzdavacDTO> Izdavaci { get; set; }

        private readonly KnjigaController _knjigaController;

        public AddKnjiga(KnjigaController knjigaController, IzdavacController izdavacController)
        {
            InitializeComponent();
            DataContext = this;
            Knjiga = new KnjigaDTO();
            _knjigaController = knjigaController;

            Izdavaci = new ObservableCollection<IzdavacDTO>();
            foreach (Izdavac izdavac in izdavacController.GetAllIzdavaci())
            {
                Izdavaci.Add(new IzdavacDTO(izdavac));
            }
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!Knjiga.IsValid)
            {
                MessageBox.Show(this, "Knjiga ne moze biti dodata. Nisu sva polja ispravno popunjena.", "Dodavanje knjige");
                return;
            }

            if (_knjigaController.Add(Knjiga.ToKnjiga()) == null)
            {
                MessageBox.Show(this, "Knjiga sa tim ISBN-om vec postoji.", "Dodavanje knjige");
                return;
            }

            DialogResult = true;
        }
    }
}
