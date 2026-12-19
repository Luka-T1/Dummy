using System;
using System.Collections.ObjectModel;
using System.Windows;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View
{
    /// <summary>
    /// Interaction logic for IzdavaciWindow.xaml
    /// </summary>
    public partial class IzdavaciWindow : Window, IObserver
    {
        public ObservableCollection<IzdavacDTO> Izdavaci { get; set; }

        private readonly IzdavacController _izdavacController;

        public IzdavaciWindow(IzdavacController izdavacController)
        {
            InitializeComponent();
            DataContext = this;
            Izdavaci = new ObservableCollection<IzdavacDTO>();
            _izdavacController = izdavacController;
            _izdavacController.Subscribe(this);
            Update();

            // zatvoren prozor vise ne treba da prima obavestenja
            Closed += (sender, e) => _izdavacController.Unsubscribe(this);
        }

        public void Update()
        {
            Izdavaci.Clear();
            foreach (Izdavac izdavac in _izdavacController.GetAllIzdavaci())
            {
                Izdavaci.Add(new IzdavacDTO(izdavac));
            }
        }
    }
}
