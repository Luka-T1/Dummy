using System;
using System.Collections.ObjectModel;
using System.Windows;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.Models;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View
{
    /// <summary>
    /// Interaction logic for EditPosetilac.xaml
    /// </summary>
    public partial class EditPosetilac : Window
    {
        public PosetilacDTO Posetilac { get; set; }
        public ObservableCollection<KupovinaDTO> Kupovine { get; set; }
        public ObservableCollection<KnjigaDTO> Zelje { get; set; }

        private readonly PosetilacController _posetilacController;

        public EditPosetilac(PosetilacController posetilacController, Posetilac posetilac)
        {
            InitializeComponent();
            DataContext = this;
            _posetilacController = posetilacController;

            // forma radi nad kopijom, pa se izmene ne vide u tabeli dok se ne potvrde
            Posetilac = new PosetilacDTO(posetilac);

            Kupovine = new ObservableCollection<KupovinaDTO>();
            foreach (Kupovina kupovina in posetilac.ListaKupovina)
            {
                Kupovine.Add(new KupovinaDTO(kupovina));
            }

            Zelje = new ObservableCollection<KnjigaDTO>();
            foreach (Knjiga knjiga in posetilac.ListaZelja)
            {
                Zelje.Add(new KnjigaDTO(knjiga));
            }
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!Posetilac.IsValid)
            {
                MessageBox.Show(this, "Izmene nisu sacuvane. Nisu sva polja ispravno popunjena.", "Izmena posetioca");
                return;
            }

            _posetilacController.Update(Posetilac.ToPosetilac());
            DialogResult = true;
        }
    }
}
