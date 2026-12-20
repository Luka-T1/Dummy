using System;
using System.Collections.Generic;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;

namespace SajamKnjiga.Core.Controller
{
    // Po uzoru na VehiclesController iz MVCExample (vezbe 7)
    public class PosetilacController
    {
        private readonly PosetilacDAO _posetioci;
        private readonly KupovinaDAO _kupovine;

        public PosetilacController(PosetilacDAO posetioci, KupovinaDAO kupovine)
        {
            _posetioci = posetioci;
            _kupovine = kupovine;
        }

        public List<Posetilac> GetAllPosetioci()
        {
            return _posetioci.GetAllPosetioci();
        }

        public Posetilac GetPosetilac(string brojClanskeKarte)
        {
            return _posetioci.GetPosetilacByBrojClanskeKarte(brojClanskeKarte);
        }

        public Posetilac Add(Posetilac posetilac)
        {
            return _posetioci.AddPosetilac(posetilac);
        }

        public Posetilac Update(Posetilac posetilac)
        {
            return _posetioci.UpdatePosetilac(posetilac);
        }

        public Posetilac Delete(string brojClanskeKarte)
        {
            Posetilac posetilac = _posetioci.GetPosetilacByBrojClanskeKarte(brojClanskeKarte);
            if (posetilac == null)
            {
                return null;
            }

            // kupovine obrisanog posetioca vise nemaju smisla, pa se brisu i one
            List<Kupovina> kupovine = new List<Kupovina>(posetilac.ListaKupovina);
            foreach (Kupovina kupovina in kupovine)
            {
                _kupovine.RemoveKupovina(brojClanskeKarte, kupovina.Knjiga.ISBN);
            }

            // posetilac se uklanja i sa lista zelja knjiga
            foreach (Knjiga knjiga in posetilac.ListaZelja)
            {
                knjiga.PosetiociZelja.Remove(posetilac);
            }

            return _posetioci.RemovePosetilac(brojClanskeKarte);
        }

        public void Subscribe(IObserver observer)
        {
            _posetioci.PosetilacSubject.Subscribe(observer);
        }
    }
}
