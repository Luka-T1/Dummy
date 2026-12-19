using System;
using System.Windows;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Utils;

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

        private readonly AutorController _autorController;
        private readonly KnjigaController _knjigaController;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            // isto kao u konzoli: DAO objekti se prave jednom, pa se entiteti povezu
            _posetilacDao = new PosetilacDAO();
            _autorDao = new AutorDAO();
            _knjigaDao = new KnjigaDAO();
            _izdavacDao = new IzdavacDAO();
            _kupovinaDao = new KupovinaDAO();
            Povezivanje.Povezi(_posetilacDao, _autorDao, _knjigaDao, _izdavacDao, _kupovinaDao);

            _autorController = new AutorController(_autorDao);
            _knjigaController = new KnjigaController(_knjigaDao);
            _autorController.Subscribe(this);
            _knjigaController.Subscribe(this);

            // prozor zauzima 3/4 sirine i visine ekrana, centriran je preko WindowStartupLocation
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            Update();
        }

        // poziva se iz DAO sloja svaki put kada se podaci promene (Observer)
        public void Update()
        {
        }
    }
}
