using System;
using System.Collections.Generic;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;

namespace SajamKnjiga.Core.Controller
{
    // Po uzoru na VehiclesController iz MVCExample (vezbe 7)
    public class KnjigaController
    {
        private readonly KnjigaDAO _knjige;

        public KnjigaController(KnjigaDAO knjige)
        {
            _knjige = knjige;
        }

        public List<Knjiga> GetAllKnjige()
        {
            return _knjige.GetAllKnjige();
        }

        public Knjiga GetKnjiga(string isbn)
        {
            return _knjige.GetKnjigaByISBN(isbn);
        }

        public Knjiga Delete(string isbn)
        {
            return _knjige.RemoveKnjiga(isbn);
        }

        public void Subscribe(IObserver observer)
        {
            _knjige.KnjigaSubject.Subscribe(observer);
        }
    }
}
