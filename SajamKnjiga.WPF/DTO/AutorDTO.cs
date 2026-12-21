using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WPF.DTO
{
    // Po uzoru na VehicleDTO iz CRUDExample (vezbe 5 i 6)
    public class AutorDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private string brojLicneKarte;
        public string BrojLicneKarte
        {
            get
            {
                return brojLicneKarte;
            }
            set
            {
                if (value != brojLicneKarte)
                {
                    brojLicneKarte = value;
                    OnPropertyChanged("BrojLicneKarte");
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

        private string telefon;
        public string Telefon
        {
            get
            {
                return telefon;
            }
            set
            {
                if (value != telefon)
                {
                    telefon = value;
                    OnPropertyChanged("Telefon");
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

        private int godineIskustva;
        public int GodineIskustva
        {
            get
            {
                return godineIskustva;
            }
            set
            {
                if (value != godineIskustva)
                {
                    godineIskustva = value;
                    OnPropertyChanged("GodineIskustva");
                }
            }
        }

        // adresa se u tabeli prikazuje kao jedan tekst
        public string AdresaPrikaz
        {
            get
            {
                return $"{Ulica} {Broj}, {Grad}, {Drzava}";
            }
        }

        // Prilagodjeno iz: ValidationExample, VehicleDTO.cs (vezbe 8)
        public string Error => null;

        private readonly Regex _licnaKartaRegex = new Regex("^[0-9]{6,13}$");
        private readonly Regex _telefonRegex = new Regex("^\\+?[0-9 /-]{6,15}$");
        private readonly Regex _emailRegex = new Regex("^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$");

        public string this[string columnName]
        {
            get
            {
                // znak | razdvaja vrednosti u fajlu, pa ne sme da se nadje u unosu
                if (GetType().GetProperty(columnName).GetValue(this) is string tekst && tekst.Contains('|'))
                    return "Znak | nije dozvoljen";
                if (columnName == "BrojLicneKarte" && string.IsNullOrWhiteSpace(BrojLicneKarte))
                    return "Broj licne karte je obavezan";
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
                if (columnName == "Telefon" && string.IsNullOrWhiteSpace(Telefon))
                    return "Telefon je obavezan";
                if (columnName == "Email" && string.IsNullOrWhiteSpace(Email))
                    return "E-mail je obavezan";

                // provera formata
                if (columnName == "BrojLicneKarte" && !_licnaKartaRegex.IsMatch(BrojLicneKarte))
                    return "Broj licne karte se sastoji samo od cifara";
                if (columnName == "Telefon" && !_telefonRegex.IsMatch(Telefon))
                    return "Telefon nije u dobrom formatu (npr. 0641234567)";
                if (columnName == "Email" && !_emailRegex.IsMatch(Email))
                    return "E-mail nije u dobrom formatu";
                if (columnName == "DatumRodjenja" && DatumRodjenja >= DateTime.Today)
                    return "Datum rodjenja mora biti u proslosti";
                if (columnName == "GodineIskustva" && GodineIskustva < 0)
                    return "Godine iskustva ne mogu biti negativne";
                return null;
            }
        }

        private readonly string[] _validatedProperties = { "BrojLicneKarte", "Ime", "Prezime", "DatumRodjenja", "Ulica", "Broj", "Grad", "Drzava", "Telefon", "Email", "GodineIskustva" };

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

        public AutorDTO()
        {
            datumRodjenja = DateTime.Today.AddYears(-30);
        }

        public AutorDTO(Autor autor)
        {
            brojLicneKarte = autor.BrojLicneKarte;
            ime = autor.Ime;
            prezime = autor.Prezime;
            datumRodjenja = autor.DatumRodjenja;
            ulica = autor.Adresa.Ulica;
            broj = autor.Adresa.Broj;
            grad = autor.Adresa.Grad;
            drzava = autor.Adresa.Drzava;
            telefon = autor.Telefon;
            email = autor.Email;
            godineIskustva = autor.GodineIskustva;
        }

        public Autor ToAutor()
        {
            Autor autor = new Autor();
            autor.BrojLicneKarte = brojLicneKarte;
            autor.Ime = ime;
            autor.Prezime = prezime;
            autor.DatumRodjenja = datumRodjenja;
            autor.Adresa = new Adresa(ulica, broj, grad, drzava);
            autor.Telefon = telefon;
            autor.Email = email;
            autor.GodineIskustva = godineIskustva;
            return autor;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
                // posle svake promene osvezava se i IsValid, da bi dugme Potvrdi znalo da li sme da bude aktivno
                PropertyChanged(this, new PropertyChangedEventArgs("IsValid"));
            }
        }
    }
}
