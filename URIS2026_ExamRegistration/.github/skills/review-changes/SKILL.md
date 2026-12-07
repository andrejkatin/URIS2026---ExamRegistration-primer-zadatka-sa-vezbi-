---
name: review-changes
description: Pregleda poslednje izmene u kodu i upoređuje ih sa AGENTS.md i fajlovima u Docs/. Koristi kada korisnik traži pregled, proveru ili review urađenog posla. Ne menja kod.
---

# Pregled izmena

## Šta pregledaš
- Ako možeš, pokreni `git diff` i `git status`. Ako ne možeš, pitaj koje fajlove da pregledaš.
- Pregledaš samo izmenjene i nove fajlove.

## Šta proveravaš
1. Model: da li klase i polja odgovaraju Docs/model.md. Nema polja koja nisu u modelu.
2. API: da li rute, DTO objekti i statusni kodovi odgovaraju Docs/api.md.
3. Slojevi: da li svaki sloj zavisi samo od interfejsa i da li je logika tamo gde AGENTS.md kaže.
4. Zabrane: da li je prekršeno nešto iz sekcije Zabrane u AGENTS.md.
5. Build: da li se projekat builduje.

## Pravila
- Ne menjaj nijedan fajl. Samo prijavi.
- Za svaki nalaz navedi fajl, liniju i pravilo iz AGENTS.md ili Docs/ koje je prekršeno.
- Ako pravilo u Docs/ nije jasno ili mu nešto protivreči, prijavi i to.
- Ne prijavljuj stil i ukus, samo odstupanja od napisanih pravila.

## Izlaz
Tabela sa kolonama: Fajl, Linija, Problem, Pravilo. Na kraju jedna rečenica: da li je izmena spremna za commit.