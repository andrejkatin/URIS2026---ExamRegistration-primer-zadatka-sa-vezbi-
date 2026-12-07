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
- Endpointi, DTO objekti za zahteve i odgovore i statusni kodovi opisani su u Docs/api.md. <!-- novo -->
- Ako se slika i Docs/model.md razlikuju, važi Docs/model.md.
- Nazive klasa, polja i metoda koristi tačno onako kako su napisani u Docs/. <!-- izmenjeno -->

## Granice servisa
- Ovaj projekat je samo servis ExamRegistration.
- Student i Subject su drugi servisi i ne postoje u ovom projektu.
- Ne referenciraj klase iz tih servisa. Agregat ih identifikuje preko StudentId i SubjectId.
- StudentDTO i SubjectDTO predstavljaju podatke koje ovaj servis očekuje u odgovorima drugih servisa.

## Struktura projekta
- Controllers/: HTTP ulaz, bez logike
- DTOs/: objekti za razmenu preko API-ja
- Services/: poslovna logika i servisi za Student i Subject <!-- izmenjeno -->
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
- Pored njih postoje samo ExamRegistrationCreateDTO i ExamRegistrationConfirmationDTO, sa poljima iz Docs/api.md. <!-- novo -->
- DTO polja i tipovi prate Docs/model.md i Docs/api.md. Ne dodaj polja koja nisu navedena. <!-- izmenjeno -->
- DTO ne referencira klase iz Models/.

## Pravila za slojeve <!-- novo -->
- Svaki sloj zavisi samo od interfejsa sloja ispod sebe. Zavisnosti se dobijaju kroz konstruktor. <!-- novo -->
- Controllers/: prima zahtev, poziva IExamRegistrationService i vraća statusni kod iz Docs/api.md. Ne sadrži logiku i ne poziva repozitorijum direktno. <!-- novo -->
- Services/: ExamRegistrationService proverava da student i predmet postoje, mapira DTO i model i poziva repozitorijum. <!-- novo -->
- Student i predmet se dohvataju samo po StudentId i SubjectId, preko IStudentService i ISubjectService. Nikad ih ne traži po IndexNumber ni SubjectCode. <!-- novo -->
- Student (StudentDTO) i Subject (SubjectDTO) u odgovorima se popunjavaju pozivom tih servisa, po StudentId i SubjectId iz modela. <!-- novo -->
- ExamRegistrationId se postavlja u ExamRegistrationService pri kreiranju, metodom Guid.NewGuid(). <!-- novo -->
- Repositories/: radi samo sa klasama iz Models/. Ne zna za DTO. <!-- novo -->
- Podaci se za sada čuvaju u in-memory listi. Repozitorijum se registruje kao Singleton. <!-- novo -->
- Za Student i Subject za sada postoje samo mock implementacije (StudentMockService, SubjectMockService) sa in-memory listom. Ne koristi HttpClient. <!-- novo -->
- Sve metode repozitorijuma, servisa i kontrolera su sinhrone: ne vraćaju Task, nemaju sufiks Async i ne koriste async, await ni Task.Run. <!-- novo -->
- Ne menjaj interfejse koje je napisao čovek. Ako interfejs nije dovoljan, pitaj. <!-- novo -->

## Postupak za novu funkcionalnost <!-- izmenjeno -->
1. Pročitaj Docs/model.md i Docs/api.md. <!-- izmenjeno -->
2. Ispiši plan sa tačnim spiskom fajlova i sačekaj potvrdu.
3. Implementiraj samo slojeve navedene u zadatku. <!-- izmenjeno -->
4. Proveri da nema polja van modela, da kontroler ne sadrži logiku i da se projekat builduje. <!-- izmenjeno -->
5. Navedi spisak fajlova koje si kreirao ili izmenio. <!-- izmenjeno -->

## Zabrane
- Ne pokreći git commit ni git push.
- Ne dodaj Entity Framework, bazu podataka ni HttpClient na ovim vežbama. <!-- izmenjeno -->
- Ne menjaj .sln ni .csproj bez izričitog zahteva. 
 