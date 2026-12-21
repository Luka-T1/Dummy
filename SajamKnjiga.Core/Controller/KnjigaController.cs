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
        private readonly PosetilacDAO _posetioci;
        private readonly KupovinaDAO _kupovine;
        private readonly AutorDAO _autori;
        private readonly IzdavacDAO _izdavaci;

        public KnjigaController(KnjigaDAO knjige, PosetilacDAO posetioci, KupovinaDAO kupovine, AutorDAO autori, IzdavacDAO izdavaci)
        {
            _knjige = knjige;
            _posetioci = posetioci;
            _kupovine = kupovine;
            _autori = autori;
            _izdavaci = izdavaci;
        }

        public List<Knjiga> GetAllKnjige()
        {
            return _knjige.GetAllKnjige();
        }

        public Knjiga GetKnjiga(string isbn)
        {
            return _knjige.GetKnjigaByISBN(isbn);
        }

        public Knjiga Add(Knjiga knjiga)
        {
            PoveziSaPostojecim(knjiga);
            if (_knjige.AddKnjiga(knjiga) == null)
            {
                return null;
            }

            // nova knjiga se dodaje i u liste njenih autora i izdavaca
            foreach (Autor autor in knjiga.Autori)
            {
                autor.Knjige.Add(knjiga);
            }
            if (knjiga.Izdavac != null)
            {
                knjiga.Izdavac.Knjige.Add(knjiga);
                foreach (Autor autor in knjiga.Autori)
                {
                    if (!knjiga.Izdavac.Autori.Contains(autor))
                    {
                        knjiga.Izdavac.Autori.Add(autor);
                    }
                }
            }
            return knjiga;
        }

        public Knjiga Update(Knjiga knjiga)
        {
            Knjiga stara = _knjige.GetKnjigaByISBN(knjiga.ISBN);
            if (stara == null)
            {
                return null;
            }

            // prvo se raskinu stare veze, pa se posle izmene naprave nove
            foreach (Autor autor in stara.Autori)
            {
                autor.Knjige.Remove(stara);
            }
            if (stara.Izdavac != null)
            {
                stara.Izdavac.Knjige.Remove(stara);
            }

            PoveziSaPostojecim(knjiga);
            _knjige.UpdateKnjiga(knjiga);

            foreach (Autor autor in stara.Autori)
            {
                autor.Knjige.Add(stara);
            }
            if (stara.Izdavac != null)
            {
                stara.Izdavac.Knjige.Add(stara);
                foreach (Autor autor in stara.Autori)
                {
                    if (!stara.Izdavac.Autori.Contains(autor))
                    {
                        stara.Izdavac.Autori.Add(autor);
                    }
                }
            }
            return stara;
        }

        // knjiga iz dijaloga ima samo sifru izdavaca i licne karte autora, ovde nadjemo prave objekte
        // isto kao PoveziSaPostojecim u KnjigaConsoleView
        private void PoveziSaPostojecim(Knjiga knjiga)
        {
            if (knjiga.Izdavac != null)
            {
                knjiga.Izdavac = _izdavaci.GetIzdavacBySifra(knjiga.Izdavac.Sifra);
            }

            List<Autor> autori = new List<Autor>();
            foreach (Autor a in knjiga.Autori)
            {
                Autor autor = _autori.GetAutorByBrojLicneKarte(a.BrojLicneKarte);
                if (autor != null)
                {
                    autori.Add(autor);
                }
            }
            knjiga.Autori = autori;
        }

        public Knjiga Delete(string isbn)
        {
            Knjiga knjiga = _knjige.GetKnjigaByISBN(isbn);
            if (knjiga == null)
            {
                return null;
            }

            // brisu se kupovine te knjige i knjiga se uklanja sa lista zelja posetilaca
            List<Kupovina> kupovine = _kupovine.GetAllKupovine().FindAll(k => k.Knjiga == knjiga);
            foreach (Kupovina kupovina in kupovine)
            {
                _kupovine.RemoveKupovina(kupovina.Posetilac.BrojClanskeKarte, isbn);
            }
            foreach (Posetilac posetilac in knjiga.PosetiociZelja)
            {
                posetilac.ListaZelja.Remove(knjiga);
            }
            _posetioci.Save();

            // veze u memoriji sa autorima i izdavacem
            foreach (Autor autor in knjiga.Autori)
            {
                autor.Knjige.Remove(knjiga);
            }
            if (knjiga.Izdavac != null)
            {
                knjiga.Izdavac.Knjige.Remove(knjiga);
            }

            return _knjige.RemoveKnjiga(isbn);
        }

        public void Subscribe(IObserver observer)
        {
            _knjige.KnjigaSubject.Subscribe(observer);
        }
    }
}
