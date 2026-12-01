# Model: ExamRegistration (Prijava ispita)

Ovaj fajl je izvor istine za model. Slika Docs/model.png je samo ilustracija.
Nazivi klasa i polja su na engleskom i koriste se tačno onako kako su napisani.

## Agregati

Model ima tri agregata, svaki u svom servisu:

| Agregat | Servis | Koren | Status |
|---|---|---|---|
| ExamRegistration | ExamRegistration (ovaj projekat) | ExamRegistration | Implementira se |
| Student | Student | Student | Već postoji, van ovog projekta |
| Subject | Subject | Subject | Već postoji, van ovog projekta |

U ovom projektu se implementira samo agregat ExamRegistration.
Agregati Student i Subject opisani su samo da bi se razumele reference.

## Agregat ExamRegistration

### ExamRegistration (koren)

| Polje | Tip |
|---|---|
| ExamRegistrationId | Guid |
| RegistrationDate | DateTime |
| StudentId | Guid |
| SubjectId | Guid |
| Status | ExamRegistrationStatusVO |

### Vrednosni objekti

**ExamRegistrationStatusVO**

| Polje | Tip |
|---|---|
| Status | string |

## Veze

- ExamRegistration referencira studenta preko StudentId, a predmet preko SubjectId.
- ExamRegistration sadrži tačno jedan ExamRegistrationStatusVO.
- Svako polje modela čiji naziv se završava sa Id ima tip Guid.

## DTO objekti

DTO-i za odgovore servisa Student i Subject nemaju svoja ID polja.

**StudentDTO**

| Polje | Tip |
|---|---|
| IndexNumber | string |

**SubjectDTO**

| Polje | Tip |
|---|---|
| SubjectCode | string |

**ExamRegistrationStatusDTO**

| Polje | Tip |
|---|---|
| Status | string |

**ExamRegistrationDTO**

| Polje | Tip |
|---|---|
| RegistrationDate | DateTime |
| Student | StudentDTO |
| Subject | SubjectDTO |
| Status | ExamRegistrationStatusDTO |

## Pravila konzistentnosti

- StudentDTO i SubjectDTO opisuju podatke koji se očekuju kao odgovori servisa Student i Subject.
- StudentDTO ne sadrži StudentId, SubjectDTO ne sadrži SubjectId, a ExamRegistrationDTO ne sadrži ExamRegistrationId.
- StudentId i SubjectId se koriste za slanje zahteva odgovarajućim servisima.
