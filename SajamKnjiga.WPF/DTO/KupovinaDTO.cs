using System;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WPF.DTO
{
    // kupovine se za sada samo prikazuju u dijalogu za izmenu posetioca
    public class KupovinaDTO
    {
        public string ISBN { get; set; }
        public string NazivKnjige { get; set; }
        public DateTime DatumKupovine { get; set; }
        public int Ocena { get; set; }
        public string Komentar { get; set; }

        public KupovinaDTO(Kupovina kupovina)
        {
            ISBN = kupovina.Knjiga.ISBN;
            NazivKnjige = kupovina.Knjiga.Naziv;
            DatumKupovine = kupovina.DatumKupovine;
            Ocena = kupovina.Ocena;
            Komentar = kupovina.Komentar;
        }
    }
}
