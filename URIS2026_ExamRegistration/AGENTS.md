# Projekat: ExamRegistration (Prijava ispita)
 
## Kontekst
Edukativni mikroservis za vežbe. ASP.NET Core Web API, slojevita arhitektura.
Kod i nazivi su na engleskom, komentari i objašnjenja na srpskom.
 
## Pravila saradnje
- Pre pisanja koda ispiši kratak plan i sačekaj potvrdu.
- Radi samo ono što je traženo.
- Ako ti nešto nedostaje, pitaj umesto da pogađaš.
- Navedi pretpostavke koje si napravio.

## Izvor istine
- Model je opisan u Docs/model.md. Slika Docs/model.png je samo ulaz.
- Ako se slika i Docs/model.md razlikuju, važi Docs/model.md.
- Nazive klasa i polja koristi tačno onako kako su napisani u Docs/model.md.

## Granice servisa
- Ovaj projekat je samo servis ExamRegistration.
- Student i Subject su drugi servisi i ne postoje u ovom projektu.
- Ne referenciraj klase iz tih servisa. Agregat ih identifikuje preko StudentId i SubjectId.
- StudentDTO i SubjectDTO predstavljaju podatke koje ovaj servis očekuje u odgovorima drugih servisa.

## Struktura projekta
- Controllers/: HTTP ulaz, bez logike
- DTOs/: objekti za razmenu preko API-ja
- Services/: poslovna logika
- Repositories/: pristup podacima
- Models/: koren agregata i vrednosni objekti
- Docs/: model i dokumentacija

## Pravila za model
- ExamRegistration je koren agregata i ima ExamRegistrationId.
- Svako polje modela čiji naziv se završava sa Id mora biti tipa Guid, bez obzira na tip u dokumentaciji modela.
- ExamRegistrationStatusVO je vrednosni objekat: `public record`, nepromenljiv.
- Vrednosni objekat nema Id i nema nijedno polje koje nije u Docs/model.md.
- Agregat se menja samo preko korena.
- Polja i tipovi su isti kao u Docs/model.md. Datum je DateTime.
- Svaka klasa je u svom fajlu u Models/. Sufiks VO koristi se samo u Models/.

## Pravila za DTO
- DTO klase su samo u DTOs/ i imaju sufiks DTO. Sufiks VO se u DTOs/ nikad ne koristi.
- Imena su tačno ova:
  - ExamRegistration -> ExamRegistrationDTO
	- Student response -> StudentDTO
  - Subject response -> SubjectDTO
  - ExamRegistrationStatusVO -> ExamRegistrationStatusDTO
- StudentDTO sadrži IndexNumber, a SubjectDTO sadrži SubjectCode. Nijedan od njih ne sadrži svoj Id.
- ExamRegistrationDTO sadrži RegistrationDate, Student (StudentDTO), Subject (SubjectDTO) i Status (ExamRegistrationStatusDTO).
- ExamRegistrationDTO ne sadrži ExamRegistrationId.
- DTO polja i tipovi prate Docs/model.md. Ne dodaj polja koja nisu navedena.
- DTO ne referencira klase iz Models/.

## Postupak za kreiranje modela i DTO objekata
1. Pročitaj Docs/model.md.
2. Ispiši plan sa tačnim spiskom fajlova i sačekaj potvrdu.
3. Kreiraj ExamRegistration i ExamRegistrationStatusVO u Models/ prema modelu.
4. Kreiraj DTO klase u DTOs/ prema pravilima za DTO.
5. Proveri da u DTOs/ nema sufiksa VO, da nijedna klasa nema polje koje nije u modelu i da se projekat builduje.

## Zabrane
- Ne pokreći git commit ni git push.
- Ne piši poslovnu logiku, kontrolere, repozitorijume ni bazu na ovim vežbama.
- Ne menjaj .sln ni .csproj bez izričitog zahteva. 