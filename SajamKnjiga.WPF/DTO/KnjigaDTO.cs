using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.RegularExpressions;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WPF.DTO
{
    // Po uzoru na VehicleDTO iz CRUDExample (vezbe 5 i 6)
    public class KnjigaDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private string isbn;
        public string ISBN
        {
            get
            {
                return isbn;
            }
            set
            {
                if (value != isbn)
                {
                    isbn = value;
                    OnPropertyChanged("ISBN");
                }
            }
        }

        private string naziv;
        public string Naziv
        {
            get
            {
                return naziv;
            }
            set
            {
                if (value != naziv)
                {
                    naziv = value;
                    OnPropertyChanged("Naziv");
                }
            }
        }

        private string zanr;
        public string Zanr
        {
            get
            {
                return zanr;
            }
            set
            {
                if (value != zanr)
                {
                    zanr = value;
                    OnPropertyChanged("Zanr");
                }
            }
        }

        private int godinaIzdanja;
        public int GodinaIzdanja
        {
            get
            {
                return godinaIzdanja;
            }
            set
            {
                if (value != godinaIzdanja)
                {
                    godinaIzdanja = value;
                    OnPropertyChanged("GodinaIzdanja");
                }
            }
        }

        private double cena;
        public double Cena
        {
            get
            {
                return cena;
            }
            set
            {
                if (value != cena)
                {
                    cena = value;
                    OnPropertyChanged("Cena");
                }
            }
        }

        private int brojStrana;
        public int BrojStrana
        {
            get
            {
                return brojStrana;
            }
            set
            {
                if (value != brojStrana)
                {
                    brojStrana = value;
                    OnPropertyChanged("BrojStrana");
                }
            }
        }

        private string sifraIzdavaca;
        public string SifraIzdavaca
        {
            get
            {
                return sifraIzdavaca;
            }
            set
            {
                if (value != sifraIzdavaca)
                {
                    sifraIzdavaca = value;
                    OnPropertyChanged("SifraIzdavaca");
                }
            }
        }

        // licne karte autora knjige, biraju se u dijalogu iz liste
        public List<string> LicneKarteAutora { get; set; }

        // Prilagodjeno iz: ValidationExample, VehicleDTO.cs (vezbe 8)
        public string Error => null;

        private readonly Regex _isbnRegex = new Regex("^[0-9][0-9-]{8,15}[0-9Xx]$");

        public string this[string columnName]
        {
            get
            {
                // znak | razdvaja vrednosti u fajlu, pa ne sme da se nadje u unosu
                if (GetType().GetProperty(columnName).GetValue(this) is string tekst && tekst.Contains('|'))
                    return "Znak | nije dozvoljen";
                if (columnName == "ISBN" && string.IsNullOrWhiteSpace(ISBN))
                    return "ISBN je obavezan";
                if (columnName == "Naziv" && string.IsNullOrWhiteSpace(Naziv))
                    return "Naziv je obavezan";
                if (columnName == "Zanr" && string.IsNullOrWhiteSpace(Zanr))
                    return "Zanr je obavezan";
                if (columnName == "SifraIzdavaca" && string.IsNullOrWhiteSpace(SifraIzdavaca))
                    return "Izdavac mora biti izabran";

                // provera formata i opsega
                if (columnName == "ISBN" && !_isbnRegex.IsMatch(ISBN))
                    return "ISBN se sastoji od cifara i crtica (npr. 978-86-521-0001-1)";
                if (columnName == "GodinaIzdanja" && (GodinaIzdanja < 1450 || GodinaIzdanja > DateTime.Today.Year))
                    return "Godina izdanja nije ispravna";
                if (columnName == "Cena" && Cena <= 0)
                    return "Cena mora biti veca od nule";
                if (columnName == "BrojStrana" && BrojStrana <= 0)
                    return "Broj strana mora biti veci od nule";
                return null;
            }
        }

        private readonly string[] _validatedProperties = { "ISBN", "Naziv", "Zanr", "GodinaIzdanja", "Cena", "BrojStrana", "SifraIzdavaca" };

        public bool IsValid
        {
            get
            {
                foreach (string property in _validatedProperties)
                {
                    if (this[property] != null)
                        return false;
                }

                return true;
            }
        }

        public KnjigaDTO()
        {
            godinaIzdanja = DateTime.Today.Year;
            LicneKarteAutora = new List<string>();
        }

        public KnjigaDTO(Knjiga knjiga)
        {
            isbn = knjiga.ISBN;
            naziv = knjiga.Naziv;
            zanr = knjiga.Zanr;
            godinaIzdanja = knjiga.GodinaIzdanja;
            cena = knjiga.Cena;
            brojStrana = knjiga.BrojStrana;
            sifraIzdavaca = knjiga.Izdavac == null ? "" : knjiga.Izdavac.Sifra;
            LicneKarteAutora = new List<string>();
            foreach (Autor autor in knjiga.Autori)
            {
                LicneKarteAutora.Add(autor.BrojLicneKarte);
            }
        }

        // kao i kod ucitavanja iz fajla, pravimo objekte samo sa kljucem, kontroler ih poveze sa pravim
        public Knjiga ToKnjiga()
        {
            Knjiga knjiga = new Knjiga();
            knjiga.ISBN = isbn;
            knjiga.Naziv = naziv;
            knjiga.Zanr = zanr;
            knjiga.GodinaIzdanja = godinaIzdanja;
            knjiga.Cena = cena;
            knjiga.BrojStrana = brojStrana;
            if (!string.IsNullOrEmpty(sifraIzdavaca))
            {
                knjiga.Izdavac = new Izdavac();
                knjiga.Izdavac.Sifra = sifraIzdavaca;
            }
            foreach (string lk in LicneKarteAutora)
            {
                Autor autor = new Autor();
                autor.BrojLicneKarte = lk;
                knjiga.Autori.Add(autor);
            }
            return knjiga;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
                PropertyChanged(this, new PropertyChangedEventArgs("IsValid"));
            }
        }
    }
}
