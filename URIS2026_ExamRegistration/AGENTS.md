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
- Sa servisima Student i Subject komuniciraš samo preko njihovog HTTP API-ja, opisanog u Docs/api.md.
 
## Struktura projekta
- Controllers/: HTTP ulaz, bez logike
- DTOs/: objekti za razmenu preko API-ja
- Services/: poslovna logika i servisi za Student i Subject
- Repositories/: pristup podacima
- Data/: DbContext i konfiguracija mapiranja za EF Core <!-- novo -->
- Migrations/: migracije koje generiše EF Core alat. Ne menjaj ih ručno. <!-- novo -->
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
- Podaci se čuvaju u bazi preko EF Core (ExamRegistrationContext). Repozitorijum i ExamRegistrationService se registruju kao Scoped, jer DbContext živi koliko jedan zahtev. <!-- izmenjeno -->
- StudentService i SubjectService pozivaju servise Student i Subject preko HttpClient koji dobijaju kroz konstruktor (typed client). Ne pravi new HttpClient.
- Adrese servisa Student i Subject čitaju se iz appsettings.json (Services:Student:BaseUrl i Services:Subject:BaseUrl). Ne upisuj URL u kod. <!-- izmenjeno -->
- Odgovor 404 od servisa Student ili Subject znači da podatak ne postoji, pa metoda vraća null. Ostale greške se ne hvataju i ne skrivaju.
- StudentMockService i SubjectMockService ostaju u projektu za rad bez pokrenutih servisa. Ne briši ih.
- Metode IExamRegistrationRepository, IStudentService, ISubjectService i IExamRegistrationService i akcije kontrolera su asinhrone: vraćaju Task i koriste await. Nazivi metoda nemaju sufiks Async. <!-- izmenjeno -->
- Mock implementacije nemaju ulaz i izlaz, pa vraćaju rezultat preko Task.FromResult.
- Repozitorijum koristi asinhrone EF Core metode (ToListAsync, FirstOrDefaultAsync, SaveChangesAsync). <!-- izmenjeno -->
- Ne koristi .Result, .Wait() ni Task.Run.
- Ne menjaj interfejse koje je napisao čovek. Ako interfejs nije dovoljan, pitaj.
 
## Pravila za bazu <!-- novo -->
- Konekcioni string se čita iz appsettings.json (ConnectionStrings:ExamRegistrationDb). Ne upisuj ga u kod. <!-- novo -->
- Svaki servis ima svoju bazu. Ne pristupaj bazama servisa Student i Subject. StudentId i SubjectId su obične Guid kolone, bez stranog ključa. <!-- novo -->
- ExamRegistrationStatusVO se čuva u tabeli ExamRegistration kao ComplexProperty, bez sopstvene tabele i bez Id. <!-- novo -->
- Mapiranje se konfiguriše u Data/ (IEntityTypeConfiguration), a ne atributima u Models/. <!-- novo -->
- Početni podaci se unose preko UseSeeding i UseAsyncSeeding, sa fiksnim Guid vrednostima koje postoje u servisima Student i Subject. <!-- novo -->
- Šema baze se menja samo migracijama. Ne koristi EnsureCreated. <!-- novo -->
 
## Pravila za validaciju <!-- novo -->
- Pravila validacije ulaza su u Docs/api.md, sekcija Validacija. <!-- novo -->
- Validacija formata je u DTO objektima (DataAnnotations atributi i IValidatableObject). Provera da student i predmet postoje ostaje u ExamRegistrationService. <!-- novo -->
- Kontroler ne proverava ModelState ručno. To radi [ApiController] i vraća 400. <!-- novo -->
- Svaka greška 400 vraća se u formatu Problem Details (ValidationProblemDetails ili ProblemDetails), sa objašnjenjem u polju detail ili errors. Ne vraćaj običan tekst ni sopstveni format greške. <!-- novo -->
 
## Pravila za dokumentaciju API-ja <!-- novo -->
- OpenAPI dokument generiše AddOpenApi na /openapi/v1.json, a Swagger UI ga samo prikazuje. Ne dodaj drugi generator dokumentacije. <!-- novo -->
- Svaka akcija kontrolera ima XML komentar (summary, param i response za svaki statusni kod) i [ProducesResponseType] za svaki statusni kod iz Docs/api.md. <!-- novo -->
- Dokumentacija mora da se poklapa sa Docs/api.md. Ako se razlikuju, prijavi razliku umesto da je sam razrešiš. <!-- novo -->
 
## Postupak za novu funkcionalnost
1. Pročitaj Docs/model.md i Docs/api.md.
2. Ispiši plan sa tačnim spiskom fajlova i sačekaj potvrdu.
3. Implementiraj samo slojeve navedene u zadatku.
4. Proveri da nema polja van modela, da kontroler ne sadrži logiku i da se projekat builduje.
5. Navedi spisak fajlova koje si kreirao ili izmenio.
 
## Zabrane
- Ne pokreći git commit ni git push.
- NuGet pakete dodaje čovek. Ne dodaj nijedan paket koji nije već u .csproj (npr. FluentValidation, AutoMapper, Swashbuckle.AspNetCore). <!-- izmenjeno -->
- Ne menjaj .sln ni .csproj bez izričitog zahteva. 
 