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

        public KnjigaController(KnjigaDAO knjige, PosetilacDAO posetioci, KupovinaDAO kupovine)
        {
            _knjige = knjige;
            _posetioci = posetioci;
            _kupovine = kupovine;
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
