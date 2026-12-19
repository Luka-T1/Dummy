using System;
using System.Collections.Generic;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;

namespace SajamKnjiga.Core.Controller
{
    // Po uzoru na VehiclesController iz MVCExample (vezbe 7)
    public class IzdavacController
    {
        private readonly IzdavacDAO _izdavaci;

        public IzdavacController(IzdavacDAO izdavaci)
        {
            _izdavaci = izdavaci;
        }

        public List<Izdavac> GetAllIzdavaci()
        {
            return _izdavaci.GetAllIzdavaci();
        }

        public Izdavac GetIzdavac(string sifra)
        {
            return _izdavaci.GetIzdavacBySifra(sifra);
        }

        public void Subscribe(IObserver observer)
        {
            _izdavaci.IzdavacSubject.Subscribe(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            _izdavaci.IzdavacSubject.Unsubscribe(observer);
        }
    }
}
