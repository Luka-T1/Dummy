using System;
using System.Collections.Generic;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;

namespace SajamKnjiga.Core.Controller
{
    // Po uzoru na VehiclesController iz MVCExample (vezbe 7)
    public class AutorController
    {
        private readonly AutorDAO _autori;

        public AutorController(AutorDAO autori)
        {
            _autori = autori;
        }

        public List<Autor> GetAllAutori()
        {
            return _autori.GetAllAutori();
        }

        public Autor GetAutor(string brojLicneKarte)
        {
            return _autori.GetAutorByBrojLicneKarte(brojLicneKarte);
        }

        public Autor Add(Autor autor)
        {
            return _autori.AddAutor(autor);
        }

        public Autor Update(Autor autor)
        {
            return _autori.UpdateAutor(autor);
        }

        public Autor Delete(string brojLicneKarte)
        {
            return _autori.RemoveAutor(brojLicneKarte);
        }

        public void Subscribe(IObserver observer)
        {
            _autori.AutorSubject.Subscribe(observer);
        }
    }
}
