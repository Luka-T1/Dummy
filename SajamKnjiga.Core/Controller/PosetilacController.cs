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

        public PosetilacController(PosetilacDAO posetioci)
        {
            _posetioci = posetioci;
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
            return _posetioci.RemovePosetilac(brojClanskeKarte);
        }

        public void Subscribe(IObserver observer)
        {
            _posetioci.PosetilacSubject.Subscribe(observer);
        }
    }
}
