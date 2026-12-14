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
- Endpointi, DTO objekti za zahteve i odgovore i statusni kodovi opisani su u Docs/api.md.
- Ako se slika i Docs/model.md razlikuju, važi Docs/model.md.
- Nazive klasa, polja i metoda koristi tačno onako kako su napisani u Docs/.
 
## Granice servisa
- Ovaj projekat je samo servis ExamRegistration.
- Student i Subject su drugi servisi i ne postoje u ovom projektu.
- Ne referenciraj klase iz tih servisa. Agregat ih identifikuje preko StudentId i SubjectId.
- StudentDTO i SubjectDTO predstavljaju podatke koje ovaj servis očekuje u odgovorima drugih servisa.
- Sa servisima Student i Subject komuniciraš samo preko njihovog HTTP API-ja, opisanog u Docs/api.md. <!-- novo -->
 
## Struktura projekta
- Controllers/: HTTP ulaz, bez logike
- DTOs/: objekti za razmenu preko API-ja
- Services/: poslovna logika i servisi za Student i Subject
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
- Pored njih postoje samo ExamRegistrationCreateDTO i ExamRegistrationConfirmationDTO, sa poljima iz Docs/api.md.
- DTO polja i tipovi prate Docs/model.md i Docs/api.md. Ne dodaj polja koja nisu navedena.
- DTO ne referencira klase iz Models/.
 
## Pravila za slojeve
- Svaki sloj zavisi samo od interfejsa sloja ispod sebe. Zavisnosti se dobijaju kroz konstruktor.
- Controllers/: prima zahtev, poziva IExamRegistrationService i vraća statusni kod iz Docs/api.md. Ne sadrži logiku i ne poziva repozitorijum direktno.
- Services/: ExamRegistrationService proverava da student i predmet postoje, mapira DTO i model i poziva repozitorijum.
- Student i predmet se dohvataju samo po StudentId i SubjectId, preko IStudentService i ISubjectService. Nikad ih ne traži po IndexNumber ni SubjectCode.
- Student (StudentDTO) i Subject (SubjectDTO) u odgovorima se popunjavaju pozivom tih servisa, po StudentId i SubjectId iz modela.
- ExamRegistrationId se postavlja u ExamRegistrationService pri kreiranju, metodom Guid.NewGuid().
- Repositories/: radi samo sa klasama iz Models/. Ne zna za DTO.
- Podaci se za sada čuvaju u in-memory listi. Repozitorijum se registruje kao Singleton.
- StudentService i SubjectService pozivaju servise Student i Subject preko HttpClient koji dobijaju kroz konstruktor (typed client). Ne pravi new HttpClient. <!-- novo -->
- Adrese servisa Student i Subject čitaju se iz appsettings.json (Services:Student i Services:Subject). Ne upisuj URL u kod. <!-- novo -->
- Odgovor 404 od servisa Student ili Subject znači da podatak ne postoji, pa metoda vraća null. Ostale greške se ne hvataju i ne skrivaju. <!-- novo -->
- StudentMockService i SubjectMockService ostaju u projektu za rad bez pokrenutih servisa. Ne briši ih. <!-- novo -->
- Metode IStudentService, ISubjectService i IExamRegistrationService i akcije kontrolera su asinhrone: vraćaju Task, imaju sufiks Async i koriste await. <!-- izmenjeno -->
- Mock implementacije nemaju ulaz i izlaz, pa vraćaju rezultat preko Task.FromResult. <!-- novo -->
- Repozitorijum ostaje sinhron dok podaci ne dolaze iz baze. <!-- novo -->
- Ne koristi .Result, .Wait() ni Task.Run. <!-- novo -->
- Ne menjaj interfejse koje je napisao čovek. Ako interfejs nije dovoljan, pitaj.
 
## Postupak za novu funkcionalnost
1. Pročitaj Docs/model.md i Docs/api.md.
2. Ispiši plan sa tačnim spiskom fajlova i sačekaj potvrdu.
3. Implementiraj samo slojeve navedene u zadatku.
4. Proveri da nema polja van modela, da kontroler ne sadrži logiku i da se projekat builduje.
5. Navedi spisak fajlova koje si kreirao ili izmenio.
 
## Zabrane
- Ne pokreći git commit ni git push.
- Ne dodaj Entity Framework ni bazu podataka na ovim vežbama. <!-- izmenjeno -->
- Ne menjaj .sln ni .csproj bez izričitog zahteva. 
 