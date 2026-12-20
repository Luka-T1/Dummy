using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WPF.DTO
{
    // Po uzoru na VehicleDTO iz CRUDExample (vezbe 5 i 6)
    public class PosetilacDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private string brojClanskeKarte;
        public string BrojClanskeKarte
        {
            get
            {
                return brojClanskeKarte;
            }
            set
            {
                if (value != brojClanskeKarte)
                {
                    brojClanskeKarte = value;
                    OnPropertyChanged("BrojClanskeKarte");
                }
            }
        }

        private string ime;
        public string Ime
        {
            get
            {
                return ime;
            }
            set
            {
                if (value != ime)
                {
                    ime = value;
                    OnPropertyChanged("Ime");
                }
            }
        }

        private string prezime;
        public string Prezime
        {
            get
            {
                return prezime;
            }
            set
            {
                if (value != prezime)
                {
                    prezime = value;
                    OnPropertyChanged("Prezime");
                }
            }
        }

        private DateTime datumRodjenja;
        public DateTime DatumRodjenja
        {
            get
            {
                return datumRodjenja;
            }
            set
            {
                if (value != datumRodjenja)
                {
                    datumRodjenja = value;
                    OnPropertyChanged("DatumRodjenja");
                }
            }
        }

        private string ulica;
        public string Ulica
        {
            get
            {
                return ulica;
            }
            set
            {
                if (value != ulica)
                {
                    ulica = value;
                    OnPropertyChanged("Ulica");
                }
            }
        }

        private string broj;
        public string Broj
        {
            get
            {
                return broj;
            }
            set
            {
                if (value != broj)
                {
                    broj = value;
                    OnPropertyChanged("Broj");
                }
            }
        }

        private string grad;
        public string Grad
        {
            get
            {
                return grad;
            }
            set
            {
                if (value != grad)
                {
                    grad = value;
                    OnPropertyChanged("Grad");
                }
            }
        }

        private string drzava;
        public string Drzava
        {
            get
            {
                return drzava;
            }
            set
            {
                if (value != drzava)
                {
                    drzava = value;
                    OnPropertyChanged("Drzava");
                }
            }
        }

        private string kontaktTelefon;
        public string KontaktTelefon
        {
            get
            {
                return kontaktTelefon;
            }
            set
            {
                if (value != kontaktTelefon)
                {
                    kontaktTelefon = value;
                    OnPropertyChanged("KontaktTelefon");
                }
            }
        }

        private string email;
        public string Email
        {
            get
            {
                return email;
            }
            set
            {
                if (value != email)
                {
                    email = value;
                    OnPropertyChanged("Email");
                }
            }
        }

        private int trenutnaGodinaClanstva;
        public int TrenutnaGodinaClanstva
        {
            get
            {
                return trenutnaGodinaClanstva;
            }
            set
            {
                if (value != trenutnaGodinaClanstva)
                {
                    trenutnaGodinaClanstva = value;
                    OnPropertyChanged("TrenutnaGodinaClanstva");
                }
            }
        }

        private Status status;
        public Status Status
        {
            get
            {
                return status;
            }
            set
            {
                if (value != status)
                {
                    status = value;
                    OnPropertyChanged("Status");
                }
            }
        }

        public double ProsecnaOcenaRecenzija { get; set; }

        // adresa se u tabeli prikazuje kao jedan tekst
        public string AdresaPrikaz
        {
            get
            {
                return $"{Ulica} {Broj}, {Grad}, {Drzava}";
            }
        }

        public string StatusPrikaz
        {
            get
            {
                return Status == Status.V ? "VIP" : "Redovan";
            }
        }

        // Prilagodjeno iz: ValidationExample, VehicleDTO.cs (vezbe 8)
        public string Error => null;

        private readonly Regex _clanskaKartaRegex = new Regex("^SK-[0-9]+-[0-9]{4}$");
        private readonly Regex _telefonRegex = new Regex("^\\+?[0-9 /-]{6,15}$");
        private readonly Regex _emailRegex = new Regex("^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$");

        public string this[string columnName]
        {
            get
            {
                // znak | razdvaja vrednosti u fajlu, pa ne sme da se nadje u unosu
                if (GetType().GetProperty(columnName).GetValue(this) is string tekst && tekst.Contains('|'))
                    return "Znak | nije dozvoljen";
                if (columnName == "BrojClanskeKarte" && string.IsNullOrWhiteSpace(BrojClanskeKarte))
                    return "Broj clanske karte je obavezan";
                if (columnName == "Ime" && string.IsNullOrWhiteSpace(Ime))
                    return "Ime je obavezno";
                if (columnName == "Prezime" && string.IsNullOrWhiteSpace(Prezime))
                    return "Prezime je obavezno";
                if (columnName == "Ulica" && string.IsNullOrWhiteSpace(Ulica))
                    return "Ulica je obavezna";
                if (columnName == "Broj" && string.IsNullOrWhiteSpace(Broj))
                    return "Broj je obavezan";
                if (columnName == "Grad" && string.IsNullOrWhiteSpace(Grad))
                    return "Grad je obavezan";
                if (columnName == "Drzava" && string.IsNullOrWhiteSpace(Drzava))
                    return "Drzava je obavezna";
                if (columnName == "KontaktTelefon" && string.IsNullOrWhiteSpace(KontaktTelefon))
                    return "Kontakt telefon je obavezan";
                if (columnName == "Email" && string.IsNullOrWhiteSpace(Email))
                    return "E-mail je obavezan";

                // provera formata
                if (columnName == "BrojClanskeKarte" && !_clanskaKartaRegex.IsMatch(BrojClanskeKarte))
                    return "Format clanske karte je SK-broj-godina (npr. SK-1-2023)";
                if (columnName == "KontaktTelefon" && !_telefonRegex.IsMatch(KontaktTelefon))
                    return "Telefon nije u dobrom formatu (npr. 0641234567)";
                if (columnName == "Email" && !_emailRegex.IsMatch(Email))
                    return "E-mail nije u dobrom formatu";
                if (columnName == "DatumRodjenja" && DatumRodjenja >= DateTime.Today)
                    return "Datum rodjenja mora biti u proslosti";
                if (columnName == "TrenutnaGodinaClanstva" && TrenutnaGodinaClanstva < 1)
                    return "Godina clanstva mora biti najmanje 1";
                return null;
            }
        }

        private readonly string[] _validatedProperties = { "BrojClanskeKarte", "Ime", "Prezime", "DatumRodjenja", "Ulica", "Broj", "Grad", "Drzava", "KontaktTelefon", "Email", "TrenutnaGodinaClanstva" };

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

        public PosetilacDTO()
        {
            datumRodjenja = DateTime.Today.AddYears(-20);
            trenutnaGodinaClanstva = 1;
            status = Status.R;
        }

        public PosetilacDTO(Posetilac posetilac)
        {
            brojClanskeKarte = posetilac.BrojClanskeKarte;
            ime = posetilac.Ime;
            prezime = posetilac.Prezime;
            datumRodjenja = posetilac.DatumRodjenja;
            ulica = posetilac.Adresa.Ulica;
            broj = posetilac.Adresa.Broj;
            grad = posetilac.Adresa.Grad;
            drzava = posetilac.Adresa.Drzava;
            kontaktTelefon = posetilac.KontaktTelefon;
            email = posetilac.Email;
            trenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva;
            status = posetilac.Status;
            ProsecnaOcenaRecenzija = posetilac.ProsecnaOcenaRecenzija;
        }

        public Posetilac ToPosetilac()
        {
            Posetilac posetilac = new Posetilac();
            posetilac.BrojClanskeKarte = brojClanskeKarte;
            posetilac.Ime = ime;
            posetilac.Prezime = prezime;
            posetilac.DatumRodjenja = datumRodjenja;
            posetilac.Adresa = new Adresa(ulica, broj, grad, drzava);
            posetilac.KontaktTelefon = kontaktTelefon;
            posetilac.Email = email;
            posetilac.TrenutnaGodinaClanstva = trenutnaGodinaClanstva;
            posetilac.Status = status;
            posetilac.ProsecnaOcenaRecenzija = ProsecnaOcenaRecenzija;
            return posetilac;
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
