
## Kontrakt — wspólne nazwy i zachowanie

Tabela opisuje umowę. To nie jest kod do wklejenia. Getter z opisem trzeba napisać.

| Składowa klasy `Gra` | Umowa |
|---|---|
| `Gra(int energiaPoczatkowa = 10)` | Tworzy stan początkowy. Parametr pominięty oznacza 10; wartość mniejsza od 1 jest zastępowana przez 10. |
| `int EnergiaPoczatkowa { get; }` | Zapamiętany limit tej gry. `Start()` używa tego samego limitu. |
| `int Pokoj { get; private set; }`, `int Energia { get; private set; }` | Odczyt dla konsoli; zmiana tylko w grze. |
| `bool Karta`, `bool Bezpiecznik`, `bool Zasilanie`, `bool Koniec`, `bool Wygrana` | Publiczny odczyt, bez publicznego zapisu. Początkowo `false`. |
| `void Start()` | Ustawia początek i wywołuje `Reset()` istniejącego dziennika. |
| `WynikOperacji Idz(string? kierunek)` | Przyjmuje `lewo` lub `prawo`. Udany ruch zmienia pokój, odkrycia, historię i energię. |
| `WynikOperacji Akcja(string? co)` | Przyjmuje `karta`, `bezpiecznik`, `napraw`, `wyjdz`. |
| `bool CzyMoznaIsc(string? kierunek)` | Sprawdza te same warunki co ruch. Niczego nie wykonuje. |
| `bool CzyMoznaWykonac(string? co)` | Sprawdza te same warunki co akcja. Niczego nie wykonuje. |
| `int LiczbaOdwiedzonych { get; }`, `int LiczbaWpisow { get; }` | Odczytuje wynik z prywatnego dziennika. Nie prowadzi drugich liczników. |
| `bool CzyOdwiedzono(int numer)` | Przekazuje pytanie do dziennika. |
| `string PobierzWpis(int indeks)` | Odczyt dziennika; błędny indeks daje pusty napis. |
| `string NazwaPokoju(int numer)` | Odczyt nazwy; dla numeru poza 1–4 zwraca `Nieznany pokój`. |

`WynikOperacji` jest prostą publiczną klasą. Ma właściwości `bool UdaloSie { get; }` i `string Komunikat { get; }`.
Konstruktor `WynikOperacji(bool udaloSie, string komunikat)` ustawia te dwie wartości.

**Założenie wykonawcze pakietu:** parametr energii służy do krótkich prób granic, np. `new Gra(7)`.
Zwykły program tworzy `new Gra()`. Nie dodawajcie komendy ustawiającej energię.
`= 10` to wartość domyślna argumentu. Pozwala wywołać konstruktor bez podania liczby.