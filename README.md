# Predmetni projekat iz predmeta OISISI 2026/2027 - Sajam knjiga

Članovi tima:

* Luka Tomašević RA44/2024
* Aleksandar Djurić RA49/2024

## Podela posla

**Aleksandar Djurić** - model podataka (`SajamKnjiga.Core/Models`), serijalizacija (`Serializer`, `Storage`, `ToCSV`/`FromCSV`), DAO klase, povezivanje entiteta posle ucitavanja, glavni meni (`Program.cs`)

**Luka Tomašević** - solution i projekti (`.sln`, `.csproj`), konzolni unos i ispis (`SajamKnjiga.CLI/Views`), dodavanje, izmena i brisanje svih entiteta u konzoli, README

## Podela posla - druga kontrolna tačka

**Aleksandar Djurić** - Observer i kontroleri u `SajamKnjiga.Core`, autor, knjiga i adresa u grafičkom interfejsu, glavni prozor, `Toolbar` sa pretragom, prikaz, dodavanje, izmena i brisanje autora, prikaz i brisanje knjiga, prečice sa tastature

**Luka Tomašević** - posetilac, kupovina i izdavač u grafičkom interfejsu, meni (`Menu`), statusna traka, prikaz, dodavanje, izmena i brisanje posetilaca, dodavanje i izmena knjiga

## Pokretanje

Potreban je .NET 8 SDK.

```
dotnet build SajamKnjiga.sln
dotnet run --project SajamKnjiga.CLI
```

Grafički interfejs (WPF, samo Windows):

```
dotnet run --project SajamKnjiga.WPF
```

Podaci se cuvaju u folderu `Data` u korenu repozitorijuma, jedan `.csv` fajl po entitetu (vrednosti su odvojene sa `|`). Ako fajl ne postoji, napravi se prazan pri prvom pokretanju.
