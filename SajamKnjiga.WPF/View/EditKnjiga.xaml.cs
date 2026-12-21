using System;
using System.Collections.ObjectModel;
using System.Windows;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.Models;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View
{
    /// <summary>
    /// Interaction logic for EditKnjiga.xaml
    /// </summary>
    public partial class EditKnjiga : Window
    {
        public KnjigaDTO Knjiga { get; set; }
        public ObservableCollection<IzdavacDTO> Izdavaci { get; set; }
        public ObservableCollection<AutorDTO> Autori { get; set; }

        private readonly KnjigaController _knjigaController;

        public EditKnjiga(KnjigaController knjigaController, AutorController autorController, IzdavacController izdavacController, Knjiga knjiga)
        {
            InitializeComponent();
            DataContext = this;
            _knjigaController = knjigaController;

            // forma radi nad kopijom, pa se izmene ne vide u tabeli dok se ne potvrde
            Knjiga = new KnjigaDTO(knjiga);

            Izdavaci = new ObservableCollection<IzdavacDTO>();
            foreach (Izdavac izdavac in izdavacController.GetAllIzdavaci())
            {
                Izdavaci.Add(new IzdavacDTO(izdavac));
            }

            Autori = new ObservableCollection<AutorDTO>();
            foreach (Autor autor in autorController.GetAllAutori())
            {
                Autori.Add(new AutorDTO(autor));
            }

            Loaded += Window_Loaded;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // autori knjige su odmah oznaceni u listi
            foreach (AutorDTO autor in Autori)
            {
                if (Knjiga.LicneKarteAutora.Contains(autor.BrojLicneKarte))
                {
                    AutoriListBox.SelectedItems.Add(autor);
                }
            }
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!Knjiga.IsValid)
            {
                MessageBox.Show(this, "Izmene nisu sacuvane. Nisu sva polja ispravno popunjena.", "Izmena knjige");
                return;
            }

            if (AutoriListBox.SelectedItems.Count == 0)
            {
                MessageBox.Show(this, "Izaberite bar jednog autora knjige.", "Izmena knjige");
                return;
            }

            Knjiga.LicneKarteAutora.Clear();
            foreach (AutorDTO autor in AutoriListBox.SelectedItems)
            {
                Knjiga.LicneKarteAutora.Add(autor.BrojLicneKarte);
            }

            _knjigaController.Update(Knjiga.ToKnjiga());
            DialogResult = true;
        }
    }
}
