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
 
Pravi pozivi ka servisima Student i Subject nisu deo ovih vežbi. Za sada:
 
- IStudentService ima metodu `StudentDTO? GetById(Guid studentId)`.
- ISubjectService ima metodu `SubjectDTO? GetById(Guid subjectId)`.
- Implementacije StudentMockService i SubjectMockService vraćaju podatke iz in-memory liste, po Id.
- Metoda vraća null ako student ili predmet ne postoji.
- Kasnije se mock implementacija menja pravom (HttpClient).
- Sve metode su za sada sinhrone.
 