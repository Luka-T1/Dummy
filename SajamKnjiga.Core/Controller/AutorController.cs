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
        private readonly KnjigaDAO _knjige;
        private readonly IzdavacDAO _izdavaci;

        public AutorController(AutorDAO autori, KnjigaDAO knjige, IzdavacDAO izdavaci)
        {
            _autori = autori;
            _knjige = knjige;
            _izdavaci = izdavaci;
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
            Autor autor = _autori.GetAutorByBrojLicneKarte(brojLicneKarte);
            if (autor == null)
            {
                return null;
            }

            // knjiga mora imati bar jednog autora, pa se ne brise autor koji je jedini autor neke knjige
            foreach (Knjiga knjiga in _knjige.GetAllKnjige())
            {
                if (knjiga.Autori.Count == 1 && knjiga.Autori.Contains(autor))
                {
                    return null;
                }
            }

            // autor se prvo ukloni iz svih knjiga i izdavaca, da u fajlovima ne bi ostale reference na njega
            foreach (Knjiga knjiga in _knjige.GetAllKnjige())
            {
                knjiga.Autori.Remove(autor);
            }
            foreach (Izdavac izdavac in _izdavaci.GetAllIzdavaci())
            {
                izdavac.Autori.Remove(autor);
                if (izdavac.SefIzdavaca == autor)
                {
                    izdavac.SefIzdavaca = null;
                }
            }
            _knjige.Save();
            _izdavaci.Save();

            return _autori.RemoveAutor(brojLicneKarte);
        }

        public void Subscribe(IObserver observer)
        {
            _autori.AutorSubject.Subscribe(observer);
        }
    }
}
