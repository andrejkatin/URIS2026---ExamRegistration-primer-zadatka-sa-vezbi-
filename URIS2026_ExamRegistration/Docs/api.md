# API: ExamRegistration
 
Ovaj fajl je izvor istine za endpointe, DTO objekte i statusne kodove.
 
## Endpointi
 
| Metoda | Ruta | Telo zahteva | Odgovor |
|---|---|---|---|
| GET | /api/exam-registrations | nema | 200: lista ExamRegistrationDTO |
| GET | /api/exam-registrations/{id} | nema | 200: ExamRegistrationDTO, 404 |
| POST | /api/exam-registrations | ExamRegistrationCreateDTO | 201: ExamRegistrationDTO, 400 |
| PUT | /api/exam-registrations/{id} | ExamRegistrationCreateDTO | 200: ExamRegistrationConfirmationDTO, 400, 404 |
| PATCH | /api/exam-registrations/{id}/status | ExamRegistrationStatusDTO | 200: ExamRegistrationConfirmationDTO, 404 |
| DELETE | /api/exam-registrations/{id} | nema | 200: ExamRegistrationConfirmationDTO, 404 |
 
- {id} je Guid. Ruta koristi ograničenje {id:guid}.
- POST vraća 201 preko CreatedAtAction. ExamRegistrationDTO ne sadrži ExamRegistrationId, pa klijent Id nove prijave dobija iz zaglavlja Location.
- POST i PUT vraćaju 400 ako student sa datim StudentId ili predmet sa datim SubjectId ne postoji.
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
 
## Servisi Student i Subject

Adrese servisa su u appsettings.json, sa kosom crtom na kraju: <!-- novo -->

| Ključ | Značenje | <!-- novo -->
|---|---| <!-- novo -->
| Services:Student | osnovna adresa servisa Student | <!-- novo -->
| Services:Subject | osnovna adresa servisa Subject | <!-- novo -->

| Interfejs | Metoda | Poziv | <!-- novo -->
|---|---|---| <!-- novo -->
| IStudentService | `Task<StudentDTO?> GetByIdAsync(Guid studentId)` | GET api/students/{studentId} | <!-- izmenjeno -->
| ISubjectService | `Task<SubjectDTO?> GetByIdAsync(Guid subjectId)` | GET api/subjects/{subjectId} | <!-- izmenjeno -->

- Putanja poziva je relativna, bez kose crte na početku. <!-- novo -->
- Ako servis vrati 404, metoda vraća null. <!-- novo -->
- Ostali neuspešni odgovori i nedostupan servis se ne hvataju. ExamRegistration tada vraća 500. <!-- novo -->
- Prave implementacije su StudentService i SubjectService (HttpClient). <!-- izmenjeno -->
- StudentMockService i SubjectMockService ostaju za rad bez pokrenutih servisa i vraćaju podatke preko Task.FromResult. <!-- novo -->
- Pozivi su asinhroni u kodu (async i await), ali je komunikacija sinhrona: ExamRegistration šalje zahtev i čeka odgovor (request/response). <!-- novo -->