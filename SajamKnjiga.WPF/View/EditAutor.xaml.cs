using System;
using System.Windows;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.Models;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View
{
    /// <summary>
    /// Interaction logic for EditAutor.xaml
    /// </summary>
    public partial class EditAutor : Window
    {
        public AutorDTO Autor { get; set; }

        private readonly AutorController _autorController;

        public EditAutor(AutorController autorController, Autor autor)
        {
            InitializeComponent();
            DataContext = this;
            _autorController = autorController;

            // forma radi nad kopijom, pa se izmene ne vide u tabeli dok se ne potvrde
            Autor = new AutorDTO(autor);
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!Autor.IsValid)
            {
                MessageBox.Show(this, "Izmene nisu sacuvane. Nisu sva polja ispravno popunjena.", "Izmena autora");
                return;
            }

            _autorController.Update(Autor.ToAutor());
            DialogResult = true;
        }
    }
}
