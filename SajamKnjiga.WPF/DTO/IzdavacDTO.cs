using System;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WPF.DTO
{
    // izdavaci se za sada samo prikazuju, zato DTO nema validaciju ni obavestavanje o promenama
    public class IzdavacDTO
    {
        public string Sifra { get; set; }
        public string Naziv { get; set; }
        public string Sef { get; set; }
        public int BrojAutora { get; set; }
        public int BrojKnjiga { get; set; }

        public IzdavacDTO(Izdavac izdavac)
        {
            Sifra = izdavac.Sifra;
            Naziv = izdavac.Naziv;
            Sef = izdavac.SefIzdavaca == null ? "-" : $"{izdavac.SefIzdavaca.Ime} {izdavac.SefIzdavaca.Prezime}";
            BrojAutora = izdavac.Autori.Count;
            BrojKnjiga = izdavac.Knjige.Count;
        }
    }
}
