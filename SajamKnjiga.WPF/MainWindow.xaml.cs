using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Utils;
using SajamKnjiga.WPF.DTO;
using SajamKnjiga.WPF.View;

namespace SajamKnjiga.WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IObserver
    {
        private readonly PosetilacDAO _posetilacDao;
        private readonly AutorDAO _autorDao;
        private readonly KnjigaDAO _knjigaDao;
        private readonly IzdavacDAO _izdavacDao;
        private readonly KupovinaDAO _kupovinaDao;

        public ObservableCollection<PosetilacDTO> Posetioci { get; set; }
        public PosetilacDTO SelectedPosetilac { get; set; }
        public ObservableCollection<AutorDTO> Autori { get; set; }
        public AutorDTO SelectedAutor { get; set; }
        public ObservableCollection<KnjigaDTO> Knjige { get; set; }
        public KnjigaDTO SelectedKnjiga { get; set; }

        private readonly PosetilacController _posetilacController;
        private readonly AutorController _autorController;
        private readonly KnjigaController _knjigaController;
        private readonly IzdavacController _izdavacController;

        // poslednja pretraga za svaki tab
        private readonly Dictionary<int, string> _pretrage = new Dictionary<int, string>();

        // tajmer osvezava datum i vreme u status baru svake sekunde
        private readonly DispatcherTimer _tajmer;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            Posetioci = new ObservableCollection<PosetilacDTO>();
            Autori = new ObservableCollection<AutorDTO>();
            Knjige = new ObservableCollection<KnjigaDTO>();

            // isto kao u konzoli: DAO objekti se prave jednom, pa se entiteti povezu
            _posetilacDao = new PosetilacDAO();
            _autorDao = new AutorDAO();
            _knjigaDao = new KnjigaDAO();
            _izdavacDao = new IzdavacDAO();
            _kupovinaDao = new KupovinaDAO();
            Povezivanje.Povezi(_posetilacDao, _autorDao, _knjigaDao, _izdavacDao, _kupovinaDao);

            _posetilacController = new PosetilacController(_posetilacDao, _kupovinaDao);
            _autorController = new AutorController(_autorDao, _knjigaDao, _izdavacDao);
            _knjigaController = new KnjigaController(_knjigaDao, _posetilacDao, _kupovinaDao, _autorDao, _izdavacDao);
            _izdavacController = new IzdavacController(_izdavacDao);
            _posetilacController.Subscribe(this);
            _autorController.Subscribe(this);
            _knjigaController.Subscribe(this);

            // prozor zauzima 3/4 sirine i visine ekrana, centriran je preko WindowStartupLocation
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            Update();

            _tajmer = new DispatcherTimer();
            _tajmer.Interval = TimeSpan.FromSeconds(1);
            _tajmer.Tick += Tajmer_Tick;
            _tajmer.Start();
            OsveziDatumIVreme();
        }

        // tajmer se zaustavlja kada se glavni prozor zatvori
        private void Window_Closed(object sender, EventArgs e)
        {
            _tajmer.Stop();
        }

        private void Tajmer_Tick(object sender, EventArgs e)
        {
            OsveziDatumIVreme();
        }

        private void OsveziDatumIVreme()
        {
            DatumTextBlock.Text = DateTime.Now.ToString("dd.MM.yyyy.");
            VremeTextBlock.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        // poziva se iz DAO sloja svaki put kada se podaci promene (Observer)
        public void Update()
        {
            Posetioci.Clear();
            foreach (Posetilac posetilac in _posetilacController.GetAllPosetioci())
            {
                Posetioci.Add(new PosetilacDTO(posetilac));
            }

            Autori.Clear();
            foreach (Autor autor in _autorController.GetAllAutori())
            {
                Autori.Add(new AutorDTO(autor));
            }

            Knjige.Clear();
            foreach (Knjiga knjiga in _knjigaController.GetAllKnjige())
            {
                Knjige.Add(new KnjigaDTO(knjiga));
            }
        }

        // File > New, Edit > Edit i Edit > Delete rade nad tabom koji je trenutno otvoren
        // 0 - Posetioci, 1 - Autori, 2 - Knjige
        private void New_Click(object sender, RoutedEventArgs e)
        {
            switch (MainTabControl.SelectedIndex)
            {
                case 0:
                    DodajPosetioca();
                    break;
                case 1:
                    DodajAutora();
                    break;
                case 2:
                    DodajKnjigu();
                    break;
                default:
                    break;
            }
        }

        // posle dodavanja novi red je oznacen i vidljiv u tabeli
        private void OznaciNoviRed(DataGrid tabela, object red)
        {
            // ako ga pretraga sakriva, pretraga se ponistava
            if (!tabela.Items.Contains(red))
            {
                PretragaTextBox.Text = "";
                Search_Click(this, new RoutedEventArgs());
            }
            tabela.SelectedItem = red;
            tabela.ScrollIntoView(red);
        }

        private void DodajPosetioca()
        {
            AddPosetilac addPosetilac = new AddPosetilac(_posetilacController);
            addPosetilac.Owner = this;
            if (addPosetilac.ShowDialog() == true)
            {
                OznaciNoviRed(PosetiociDataGrid, Posetioci.First(o => o.BrojClanskeKarte == addPosetilac.Posetilac.BrojClanskeKarte));
            }
        }

        private void DodajAutora()
        {
            AddAutor addAutor = new AddAutor(_autorController);
            addAutor.Owner = this;
            if (addAutor.ShowDialog() == true)
            {
                OznaciNoviRed(AutoriDataGrid, Autori.First(o => o.BrojLicneKarte == addAutor.Autor.BrojLicneKarte));
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            switch (MainTabControl.SelectedIndex)
            {
                case 0:
                    IzmeniPosetioca();
                    break;
                case 1:
                    IzmeniAutora();
                    break;
                case 2:
                    IzmeniKnjigu();
                    break;
                default:
                    break;
            }
        }

        private void DodajKnjigu()
        {
            // knjiga mora imati izdavaca i bar jednog autora
            if (_autorController.GetAllAutori().Count == 0 || _izdavacController.GetAllIzdavaci().Count == 0)
            {
                MessageBox.Show(this, "Za dodavanje knjige potrebni su bar jedan autor i jedan izdavac.", "Dodavanje knjige");
                return;
            }

            AddKnjiga addKnjiga = new AddKnjiga(_knjigaController, _autorController, _izdavacController);
            addKnjiga.Owner = this;
            if (addKnjiga.ShowDialog() == true)
            {
                OznaciNoviRed(KnjigeDataGrid, Knjige.First(o => o.ISBN == addKnjiga.Knjiga.ISBN));
            }
        }

        private void IzmeniPosetioca()
        {
            if (SelectedPosetilac == null)
            {
                MessageBox.Show(this, "Oznacite posetioca u tabeli.", "Izmena posetioca");
                return;
            }

            Posetilac posetilac = _posetilacController.GetPosetilac(SelectedPosetilac.BrojClanskeKarte);
            EditPosetilac editPosetilac = new EditPosetilac(_posetilacController, posetilac);
            editPosetilac.Owner = this;
            editPosetilac.ShowDialog();
        }

        private void IzmeniAutora()
        {
            if (SelectedAutor == null)
            {
                MessageBox.Show(this, "Oznacite autora u tabeli.", "Izmena autora");
                return;
            }

            Autor autor = _autorController.GetAutor(SelectedAutor.BrojLicneKarte);
            EditAutor editAutor = new EditAutor(_autorController, autor);
            editAutor.Owner = this;
            editAutor.ShowDialog();
        }

        private void IzmeniKnjigu()
        {
            if (SelectedKnjiga == null)
            {
                MessageBox.Show(this, "Oznacite knjigu u tabeli.", "Izmena knjige");
                return;
            }

            Knjiga knjiga = _knjigaController.GetKnjiga(SelectedKnjiga.ISBN);
            EditKnjiga editKnjiga = new EditKnjiga(_knjigaController, _autorController, _izdavacController, knjiga);
            editKnjiga.Owner = this;
            editKnjiga.ShowDialog();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            switch (MainTabControl.SelectedIndex)
            {
                case 0:
                    ObrisiPosetioca();
                    break;
                case 1:
                    ObrisiAutora();
                    break;
                case 2:
                    ObrisiKnjigu();
                    break;
                default:
                    break;
            }
        }

        private void ObrisiPosetioca()
        {
            if (SelectedPosetilac == null)
            {
                MessageBox.Show(this, "Oznacite posetioca u tabeli.", "Brisanje posetioca");
                return;
            }

            MessageBoxResult odgovor = MessageBox.Show(this,
                $"Da li ste sigurni da zelite da obrisete posetioca {SelectedPosetilac.Ime} {SelectedPosetilac.Prezime}?",
                "Brisanje posetioca", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (odgovor == MessageBoxResult.Yes)
            {
                _posetilacController.Delete(SelectedPosetilac.BrojClanskeKarte);
            }
        }

        private void ObrisiAutora()
        {
            if (SelectedAutor == null)
            {
                MessageBox.Show(this, "Oznacite autora u tabeli.", "Brisanje autora");
                return;
            }

            MessageBoxResult odgovor = MessageBox.Show(this,
                $"Da li ste sigurni da zelite da obrisete autora {SelectedAutor.Ime} {SelectedAutor.Prezime}?",
                "Brisanje autora", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (odgovor == MessageBoxResult.Yes)
            {
                if (_autorController.Delete(SelectedAutor.BrojLicneKarte) == null)
                {
                    MessageBox.Show(this, "Autor ne moze biti obrisan jer je jedini autor neke knjige.", "Brisanje autora");
                }
            }
        }

        // pretraga ne menja podatke, samo filtrira prikaz tabele na otvorenom tabu
        // reci u upitu su razdvojene zarezima:
        // posetioci - "prezime", "prezime, ime" ili "broj karte, ime, prezime"
        // autori - "prezime" ili "prezime, ime", knjige - deo naziva ili ISBN-a
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string tekst = PretragaTextBox.Text.Trim();
            string[] reci = tekst.Split(',', StringSplitOptions.TrimEntries);

            switch (MainTabControl.SelectedIndex)
            {
                case 0:
                    if (tekst != "" && !IspravanUpit(reci, 3))
                    {
                        return;
                    }
                    PostaviFilter(Posetioci, o => tekst == "" || OdgovaraPosetilac((PosetilacDTO)o, reci));
                    break;
                case 1:
                    if (tekst != "" && !IspravanUpit(reci, 2))
                    {
                        return;
                    }
                    PostaviFilter(Autori, o => tekst == "" || OdgovaraImenu(((AutorDTO)o).Prezime, ((AutorDTO)o).Ime, reci));
                    break;
                case 2:
                    PostaviFilter(Knjige, o => tekst == "" || SadrziTekst(((KnjigaDTO)o).ISBN, tekst)
                        || SadrziTekst(((KnjigaDTO)o).Naziv, tekst));
                    break;
            }
            _pretrage[MainTabControl.SelectedIndex] = tekst;
        }

        // svaki tab pamti svoju pretragu, pa se pri promeni taba prikazuje njen tekst
        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // isti dogadjaj stize i kada se oznaci red u tabeli
            if (e.Source != MainTabControl)
            {
                return;
            }

            _pretrage.TryGetValue(MainTabControl.SelectedIndex, out string tekst);
            PretragaTextBox.Text = tekst ?? "";
        }

        private bool IspravanUpit(string[] reci, int najviseReci)
        {
            if (reci.Length > najviseReci || Array.Exists(reci, rec => rec == ""))
            {
                MessageBox.Show(this, $"Unesite najvise {najviseReci} reci razdvojene zarezima.", "Pretraga");
                return false;
            }
            return true;
        }

        private bool OdgovaraPosetilac(PosetilacDTO posetilac, string[] reci)
        {
            if (reci.Length == 3)
            {
                return SadrziTekst(posetilac.BrojClanskeKarte, reci[0])
                    && SadrziTekst(posetilac.Ime, reci[1]) && SadrziTekst(posetilac.Prezime, reci[2]);
            }
            return OdgovaraImenu(posetilac.Prezime, posetilac.Ime, reci);
        }

        // prva rec se trazi u prezimenu, a druga (ako je uneta) u imenu
        private bool OdgovaraImenu(string prezime, string ime, string[] reci)
        {
            return SadrziTekst(prezime, reci[0]) && (reci.Length == 1 || SadrziTekst(ime, reci[1]));
        }

        // precice sa tastature za najcesce akcije
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.Modifiers != ModifierKeys.Control)
            {
                return;
            }

            switch (e.Key)
            {
                case Key.N:
                    New_Click(sender, e);
                    break;
                case Key.E:
                    Edit_Click(sender, e);
                    break;
                case Key.D:
                    Delete_Click(sender, e);
                    break;
                case Key.S:
                    Save_Click(sender, e);
                    break;
                case Key.F:
                    PretragaTextBox.Focus();
                    PretragaTextBox.SelectAll();
                    break;
                default:
                    return;
            }
            e.Handled = true;
        }

        // dupli klik na red tabele otvara dijalog za izmenu tog reda
        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // dupli klik na zaglavlje kolone ne otvara izmenu
            if (ItemsControl.ContainerFromElement((DataGrid)sender, (DependencyObject)e.OriginalSource) is DataGridRow)
            {
                Edit_Click(sender, e);
            }
        }

        // Enter u polju za pretragu radi isto sto i dugme za pretragu, a Escape ponistava pretragu
        private void PretragaTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Search_Click(sender, e);
            }
            else if (e.Key == Key.Escape)
            {
                // Escape brise tekst pretrage i vraca sve redove u tabelu
                PretragaTextBox.Text = "";
                Search_Click(sender, e);
            }
        }

        private void PostaviFilter(object kolekcija, Predicate<object> filter)
        {
            ICollectionView prikaz = CollectionViewSource.GetDefaultView(kolekcija);
            prikaz.Filter = filter;
        }

        // pretraga ne razlikuje velika i mala slova
        private bool SadrziTekst(string vrednost, string tekst)
        {
            return vrednost != null && vrednost.Contains(tekst, StringComparison.OrdinalIgnoreCase);
        }

        private void ObrisiKnjigu()
        {
            if (SelectedKnjiga == null)
            {
                MessageBox.Show(this, "Oznacite knjigu u tabeli.", "Brisanje knjige");
                return;
            }

            MessageBoxResult odgovor = MessageBox.Show(this,
                $"Da li ste sigurni da zelite da obrisete knjigu {SelectedKnjiga.Naziv}?",
                "Brisanje knjige", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (odgovor == MessageBoxResult.Yes)
            {
                _knjigaController.Delete(SelectedKnjiga.ISBN);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _posetilacDao.Save();
                _autorDao.Save();
                _knjigaDao.Save();
                _izdavacDao.Save();
                _kupovinaDao.Save();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // datoteka je zakljucana ili nema dozvole za upis
                MessageBox.Show(this, "Podaci nisu sacuvani.\n" + ex.Message, "Save", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            MessageBox.Show(this, "Podaci su sacuvani.", "Save", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OpenPosetioci_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 0;
        }

        private void OpenKnjige_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 2;
        }

        private void OpenAutori_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 1;
        }

        private void OpenIzdavaci_Click(object sender, RoutedEventArgs e)
        {
            IzdavaciWindow izdavaciWindow = new IzdavaciWindow(_izdavacController);
            izdavaciWindow.Owner = this;
            izdavaciWindow.ShowDialog();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            AboutWindow aboutWindow = new AboutWindow();
            aboutWindow.Owner = this;
            aboutWindow.ShowDialog();
        }
    }
}
