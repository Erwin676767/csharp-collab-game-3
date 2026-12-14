| ID | Przygotowanie i działanie | Oczekiwany wynik |
|---|---|---|
| T4.1 | `start`; trzy razy `mozliwe`, potem `status`, `odkrycia`, `dziennik` | Dostępne: `prawo`, `karta`; energia 10, pokój 1, odkrycia 1, dziennik pusty. |
| T4.2 | `start`, `lewo`, `napraw`, `karta`, `karta`, `mozliwe` | Dwie pierwsze odmowy; karta zabrana raz. Energia 9, jeden wpis. Dostępne tylko `prawo`. |
| T4.3 | `start`, `karta`, `prawo`, `bezpiecznik`, `prawo`, `mozliwe` | Energia 6; dostępne `lewo`, `prawo`, `napraw`. Odczyt nie wykonuje naprawy. |
| T4.4 | `start`, `karta`, `prawo`, `bezpiecznik`, `prawo`, `napraw`, `prawo`, `wyjdz` | Wygrana, energia 3, odkrycia 4. Trzy wpisy: naprawa, ruch do 4, wyjście. |
| T4.5 | Po T4.4: `prawo`, `karta`, `mozliwe`, `dziennik` | Brak dostępnych czynności; dane i historia bez zmian. |
| T4.6 | `start`; pięć razy para `prawo`, `lewo`; potem `karta` | Porażka, energia 0, pokój 1; ostatnia akcja odrzucona. Energia nie staje się ujemna. |
| T4.7 | `start`, `prawo`, `start` | Ten sam obiekt: pokój 1, energia 10, brak przedmiotów i zasilania, odkrycia 1, wpisy 0. |
| T4.8 | Bez wpisywania poleceń: dwa `new Gra()`; na pierwszym `Idz("prawo")` | Pierwszy: pokój 2, energia 9. Drugi: pokój 1, energia 10, odkrycia 1, wpisy 0. |
| T4.9 | Nowa gra: `Idz(null)`, `Idz("gora")`, `Akcja("")`, `Akcja("?")`; pytania z tymi samymi argumentami | Wyniki odmowne; pytania `false`; cały stan bez zmian. |
| T4.10 | Projekt prób: `new Gra(7)` i droga z T4.4 | Wygrana z energią 0. Brak równoczesnej porażki; wpis o wyjściu istnieje. |
| T4.11 | Konsola: polecenie ` PRAWO `; potem koniec wejścia | Normalizacja pozwala na ruch; brak wejścia zamyka pętlę. Nie wywołuj `Trim()` na `null`. |
| T4.12 | Pełne próby C3 i wasze wcześniejsze `TESTY.md`; build Core | Zachowane odkrycia, historia, przedmioty i koszty. Core buduje się niezależnie od konsoli. |

Wszystko przeszło bez T4.12.