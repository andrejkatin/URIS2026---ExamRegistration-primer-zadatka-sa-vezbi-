# API: ExamRegistration
 
Ovaj fajl je izvor istine za endpointe, DTO objekte i statusne kodove.
 
## Endpointi
 
| Metoda | Ruta | Telo zahteva | Odgovor |
|---|---|---|---|
| GET | /api/exam-registrations | nema | 200: lista ExamRegistrationDTO |
| GET | /api/exam-registrations/{id} | nema | 200: ExamRegistrationDTO, 404 |
| POST | /api/exam-registrations | ExamRegistrationCreateDTO | 201: ExamRegistrationDTO, 400 |
| PUT | /api/exam-registrations/{id} | ExamRegistrationCreateDTO | 200: ExamRegistrationConfirmationDTO, 400, 404 |
| PATCH | /api/exam-registrations/{id}/status | ExamRegistrationStatusDTO | 200: ExamRegistrationConfirmationDTO, 400, 404 | <!-- izmenjeno -->
| DELETE | /api/exam-registrations/{id} | nema | 200: ExamRegistrationConfirmationDTO, 404 |
 
- {id} je Guid. Ruta koristi ograničenje {id:guid}.
- POST vraća 201 preko CreatedAtAction. ExamRegistrationDTO ne sadrži ExamRegistrationId, pa klijent Id nove prijave dobija iz zaglavlja Location.
- POST i PUT vraćaju 400 ako student sa datim StudentId ili predmet sa datim SubjectId ne postoji.
- POST, PUT i PATCH vraćaju 400 ako ulaz ne prođe pravila iz sekcije Validacija. <!-- novo -->
- Svaki odgovor 400 je u formatu Problem Details (application/problem+json). <!-- novo -->
## DTO objekti za zahteve i odgovore
 
**ExamRegistrationCreateDTO** (telo za POST i PUT)
 
| Polje | Tip |
|---|---|
| RegistrationDate | DateTime |
| StudentId | Guid |
| SubjectId | Guid |
| Status | ExamRegistrationStatusDTO |
 
Nema ExamRegistrationId. Id postavlja backend pri POST, a kod PUT dolazi iz rute.
StudentId i SubjectId se čuvaju u modelu. U ExamRegistrationDTO se vraćaju Student i Subject,
popunjeni iz odgovora servisa Student i Subject po tim Id.
 
**ExamRegistrationConfirmationDTO** (odgovor za PUT, PATCH i DELETE)
 
| Polje | Tip |
|---|---|
| RegistrationDate | DateTime |
| Student | StudentDTO |
| Subject | SubjectDTO |
 
Potvrda sadrži podatke o prijavi na koju se zahtev odnosi: za PUT i PATCH stanje posle izmene, a za DELETE
stanje obrisane prijave. Student i Subject se popunjavaju pozivom servisa Student i Subject, po StudentId
i SubjectId iz modela, kao i u ExamRegistrationDTO.
 
## Validacija <!-- novo -->
 
**ExamRegistrationCreateDTO** (POST i PUT) <!-- novo -->
 
| Polje | Pravilo | <!-- novo -->
|---|---| <!-- novo -->
| RegistrationDate | obavezno; ne sme biti u budućnosti | <!-- novo -->
| StudentId | obavezno; ne sme biti prazan Guid (00000000-0000-0000-0000-000000000000) | <!-- novo -->
| SubjectId | obavezno; ne sme biti prazan Guid | <!-- novo -->
| Status | obavezno; Status.Status prema pravilu za ExamRegistrationStatusDTO | <!-- novo -->
 
**ExamRegistrationStatusDTO** (PATCH i deo tela za POST i PUT) <!-- novo -->
 
| Polje | Pravilo | <!-- novo -->
|---|---| <!-- novo -->
| Status | obavezno; nije prazan tekst; najviše 50 znakova | <!-- novo -->
 
- Greške formata (nedostaje polje, pogrešan tip, pravilo iz tabele) vraćaju 400 sa ValidationProblemDetails, gde je za svako polje naveden razlog. <!-- novo -->
- Nepostojeći student ili predmet vraća 400 sa ProblemDetails i objašnjenjem u polju detail. <!-- novo -->
- Id u ruti koji nije Guid ne prolazi ograničenje {id:guid}, pa je odgovor 404. <!-- novo -->
 
## Dokumentacija <!-- novo -->
 
- OpenAPI dokument: /openapi/v1.json (samo u razvojnom okruženju). <!-- novo -->
- Swagger UI: /swagger (samo u razvojnom okruženju). <!-- novo -->
- Opisi endpointa i odgovora dolaze iz XML komentara na akcijama kontrolera. <!-- novo -->
 
## Servisi Student i Subject
 
Adrese servisa su u appsettings.json, sa kosom crtom na kraju:
 
| Ključ | Značenje |
|---|---|
| Services:Student:BaseUrl | osnovna adresa servisa Student | <!-- izmenjeno -->
| Services:Subject:BaseUrl | osnovna adresa servisa Subject | <!-- izmenjeno -->
 
| Interfejs | Metoda | Poziv |
|---|---|---|
| IStudentService | `Task<StudentDTO?> GetById(Guid studentId)` | GET api/students/{studentId} | <!-- izmenjeno -->
| ISubjectService | `Task<SubjectDTO?> GetById(Guid subjectId)` | GET api/subjects/{subjectId} | <!-- izmenjeno -->
 
- Putanja poziva je relativna, bez kose crte na početku.
- Ako servis vrati 404, metoda vraća null.
- Ostali neuspešni odgovori i nedostupan servis se ne hvataju. ExamRegistration tada vraća 500.
- Prave implementacije su StudentService i SubjectService (HttpClient).
- StudentMockService i SubjectMockService ostaju za rad bez pokrenutih servisa i vraćaju podatke preko Task.FromResult.
- Pozivi su asinhroni u kodu (async i await), ali je komunikacija sinhrona: ExamRegistration šalje zahtev i čeka odgovor (request/response).