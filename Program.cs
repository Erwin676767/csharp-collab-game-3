using System;

// WSPOLNY KONTRAKT. Wszystkie dane inicjalizujemy przed Start().
const int MAKS_ENERGIA = 10;

Gra gra = new Gra(MAKS_ENERGIA);

string[] pokoje = {
    "Recepcja",
    "Magazyn",
    "Serwerowania",
    "Wyjście"
};

int licznikOdrzuconychProbRuchu = 0;


// SEKCJA 0: GOTOWY SILNIK NAUCZYCIELA. Nie zmieniaj w zadaniu podstawowym.
Start();
while (true)
{
    Console.Write("> ");
    string? wejscie = Console.ReadLine();
    if (wejscie == null)
    {
        Console.WriteLine("Koniec wejscia. Zamykam program.");
        break;
    }

    string polecenie = wejscie.Trim().ToLowerInvariant();
    if (polecenie == "koniec")
    {
        Console.WriteLine("Do zobaczenia!");
        break;
    }
    if (polecenie == "")
    {
        Console.WriteLine("Wpisz polecenie albo pomoc.");
        continue;
    }

    // Rozdzielacz dziala od poczatku, zeby zespoly mogly testowac niezaleznie.
    switch (polecenie)
    {
        case "start": Start(); break;
        case "pomoc": Pomoc(); break;
        case "status": Status(); break;
        case "mapa": Mapa(); break;
        case "opis": Rozejrzyj(); break;
        case "lewo": ObudowaIdz(gra.Idz("lewo")); break;
        case "prawo":  ObudowaIdz(gra.Idz("prawo")); break;
        case "karta": ObudowaAkcja(gra.Akcja("karta")); break;
        case "bezpiecznik": ObudowaAkcja(gra.Akcja("bezpiecznik")); break;
        case "napraw": ObudowaAkcja(gra.Akcja("napraw")); break;
        case "wyjdz": ObudowaAkcja(gra.Akcja("wyjdz")); break;
        case "odkrycia": PokazOdkrycia(); break;
        case "dziennik": WyswietlWpisy(); break;
        case "mozliwe": WyswietlMozliwe(); break;
        default: Console.WriteLine("Nieznane polecenie. Wpisz pomoc."); break;
    }
}

void PokazOdkrycia()
{
    Console.WriteLine("Odkryte pokoje: ");
    for (int i = 0; i < pokoje.Length; i++)
    {
        if (gra.CzyOdwiedzono(i+1)) 
            Console.WriteLine($"{i+1}. {pokoje[i]} ");
        
    }
    
    switch (gra.LiczbaOdwiedzonych)
    {
        case 1: Console.WriteLine("Odwiedzono jeden z czterech pokoi"); break;
        case 2: Console.WriteLine("Odwiedzono dwa z czterech pokoi"); break;
        case 3: Console.WriteLine("Odwiedzono trzy z czterech pokoi"); break;
        case 4: Console.WriteLine("Odwiedzono wszystkie pokoje!"); break;
        default: Console.WriteLine("Błąd"); break;
    }

    Console.Write("Pasek odkryć: ");
    for (int i = 0; i < pokoje.Length; i++)
    {
        if (gra.CzyOdwiedzono(i+1))
            Console.Write("#");
        else
            Console.Write(".");
    }
    Console.WriteLine();
}

void WyswietlWpisy()
{
    Console.WriteLine("Dziennik:");
    for(int i = 0; i<gra.LiczbaWpisow; i++)
    {
        Console.WriteLine($"{gra.LiczbaWpisow-i}. {gra.PobierzWpis(i)}");
    }
}


void Start()
{
    gra.Start();

    

    licznikOdrzuconychProbRuchu = 0;

    Console.WriteLine("UCIECZKA Z SERWEROWNI: PIATEK, 16:59.");
    Console.WriteLine("Administrator napisal: u mnie dziala. Drzwi twierdza inaczej.");
    Console.WriteLine("Masz " + MAKS_ENERGIA + " energii. Wpisz pomoc. Koniec zamyka program.");
    Rozejrzyj();
}

void KomunikatyZakonczTure()
{
    Console.WriteLine("Pozostala energia: " + gra.Energia);

    if (gra.Wygrana)
    {
        Console.WriteLine("WYGRANA! Drzwi otwarte. Weekend uratowany.");
    }
    else if (gra.Energia <= 0)
    {
        Console.WriteLine("PRZEGRANA. Energia sie skonczyla. Wpisz start albo koniec.");
    }
}

// Status jest gotowy: sluzy do testow, zanim autor mapy skonczy swoja sekcje.
void Status()
{
    Console.WriteLine("Pokoj: " + gra.Pokoj);
    Console.WriteLine("Energia: " + gra.Energia + "/" + MAKS_ENERGIA + " " + OcenaEnergii(gra.Energia));
    Console.WriteLine("Pasek Energii: " + PasekEnergii());
    Console.WriteLine("Karta: " + gra.Karta);
    Console.WriteLine("Bezpiecznik: " + gra.Bezpiecznik);
    Console.WriteLine("Zasilanie: " + gra.Zasilanie);
    Console.WriteLine("Koniec: " + gra.Koniec);
    Console.WriteLine("Wygrana: " + gra.Wygrana);
    Console.WriteLine("Liczba odrzuconych prób ruchu: " + licznikOdrzuconychProbRuchu);
    if (gra.Energia >= MinimalnyKosztWygranej() && !gra.Koniec)
    {
        Console.WriteLine("Minimalny koszt: "+ MinimalnyKosztWygranej() + "; energia: " + gra.Energia + " wystarcza.");
    }
    else if (gra.Energia < MinimalnyKosztWygranej() && !gra.Koniec)
    {
        Console.WriteLine("Minimalny koszt: "+ MinimalnyKosztWygranej() + "; energia: " + gra.Energia + " nie wystarcza.");
    }
}

int MinimalnyKosztWygranej()
{
    int koszt = 0;
    int pokojSymulacja = gra.Pokoj;

    if (!gra.Karta)
    {
        koszt += 1 + Odleglosc(pokojSymulacja,1);
        pokojSymulacja = 1;
    }
    if (!gra.Bezpiecznik && !gra.Zasilanie)
    {
        //bezpiecznik
        koszt += 1 + Odleglosc(pokojSymulacja,2);
        pokojSymulacja = 2;
        //zasilanie
        koszt += 1 + Odleglosc(pokojSymulacja,3);
        pokojSymulacja = 3;
    }
    if (gra.Bezpiecznik)
    {
        koszt += 1 + Odleglosc(pokojSymulacja,3);
        pokojSymulacja = 3;
    }
    if (gra.Wygrana)
    {
        return 0;
    }
    return koszt + Odleglosc(pokojSymulacja,4) + 1;
}
int Odleglosc(int pokojPoczatkowy, int pokojDocelowy)
{ 
    if (pokojPoczatkowy > pokojDocelowy)
    {
        return pokojPoczatkowy - pokojDocelowy;
    }
    else if (pokojDocelowy > pokojPoczatkowy)
    {
        return pokojDocelowy - pokojPoczatkowy;
    }
    return 0;
}
// SEKCJA A: INFORMACJE I MAPA. Wlasciciel: osoba A.
string NazwaPokoju(int numer)
{
    if (numer >= 1 && numer <= pokoje.Length)
        return pokoje[numer - 1];

    return "Nieznane pomieszczenie";
}

void Pomoc()
{
    Console.WriteLine("\nPomoc:");
    Console.WriteLine("\tpomoc          Wyświetla polecenia i zasady rozgrywki");
    Console.WriteLine("\tstatus         Wyświetla dane rozgrywki");
    Console.WriteLine("\tmapa           Wyświetla pokoje i znacznik pozycji");
    Console.WriteLine("\topis           Rozejrzenie się w aktualnym pokoju");
    Console.WriteLine("\tlewo           Cofnięcie się do poprzedniego pokoju (E)");
    Console.WriteLine("\tprawo          Pójście do następnego pokoju (E)");
    Console.WriteLine("\tkarta          Próba zabrania karty (E)");
    Console.WriteLine("\tbezpiecznik    Próba zabrania bezpiecznika (E)");
    Console.WriteLine("\tnapraw         Próba naprawy zasilania (E)");
    Console.WriteLine("\twyjdz          Próba otwarcia drzwi (E)");
    Console.WriteLine("\tstart          Rozpoczęcie nowej rozgrywki");
    Console.WriteLine("\tkoniec         Zamknięcie programu\n");

    Console.WriteLine("\tTylko udany ruch i akcja które są oznaczone jako (E)\n\tspowoduje zabranie energi\n");
}

void Mapa()
{
    Console.WriteLine("");
    for (int numer = 1; numer <= 4; numer++) 
    {
        string odkryte = gra.Dziennik.CzyOdwiedzono(numer) ? "odkryty" : "nieodkryty";
        if (numer == gra.Pokoj)
            Console.WriteLine($"{numer}. {NazwaPokoju(numer)} ({odkryte})  <-- jestes tutaj");
        else
            Console.WriteLine($"{numer}. {NazwaPokoju(numer)} ({odkryte})");

    }
    Console.WriteLine("");
}

void Rozejrzyj()
{

    Console.WriteLine("\nJestes w: " + NazwaPokoju(gra.Pokoj));

    if (gra.Pokoj == 1 && !gra.Karta)
        Console.WriteLine("\tKarta jest na biurku");
    else if (gra.Pokoj == 1)
        Console.WriteLine("\tKarta została już podniesiona");
    else if (gra.Pokoj == 2 && !gra.Bezpiecznik && !gra.Zasilanie)
        Console.WriteLine("\tBezpiecznik jest na półce");
    else if (gra.Pokoj == 2)
        Console.WriteLine("\tBezpiecznik został już podniesiony");
    else if (gra.Pokoj == 3 && !gra.Zasilanie)
        Console.WriteLine("\tZasilanie nie zostało podłączone");
    else if (gra.Pokoj == 3)
        Console.WriteLine("\tZasilanie zostało podłączone");
    else if (gra.Pokoj == 4 && gra.Zasilanie && gra.Karta)
        Console.WriteLine("\tMasz kartę i zasilanie");
    else if (gra.Pokoj == 4 && gra.Karta)
        Console.WriteLine("\tMasz kartę ale nie masz zasilania");
    else if (gra.Pokoj == 4 && gra.Zasilanie)
        Console.WriteLine("\tNie masz karty ale masz zasilanie");
    else if (gra.Pokoj == 4)
        Console.WriteLine("\tNie masz ani karty, ani zasilania");
    else
        Console.WriteLine("\tnie wiem");
    Console.WriteLine("");
}

// SEKCJA B: RUCH. Wlasciciel: osoba B.
void ObudowaIdz(WynikOperacji wynik)
{
    Console.WriteLine(wynik.Komunikat);
    Rozejrzyj();
    gra.ZakonczTure();
    KomunikatyZakonczTure();
}

// SEKCJA C: PRZEDMIOTY I WYGRANA. Wlasciciel: osoba C.
// Dodanie wpisow w liniach: 335, 348, 370, 391
void ObudowaAkcja(WynikOperacji wynik)
{
    Console.WriteLine(wynik.Komunikat);
    gra.ZakonczTure();
    KomunikatyZakonczTure();
}

string PasekEnergii()
{
    string tekst = "";
    for(int i = 0; i < MAKS_ENERGIA; i++)
    {
        if (i < gra.Energia)
            tekst += "#";
        else 
            tekst += ".";
    }
    return tekst;
}

string OcenaEnergii(int wartosc)
{
    if(wartosc<0 || wartosc>MAKS_ENERGIA)
        return "Nieprawidłowa wartość";
    else if(wartosc == 0)
        return "Brak energii";
    else if(wartosc<=3)
        return "Niski zapas";
    else if(wartosc<=6)
        return "Uważaj na zbędne ruchy";
    else 
        return "Duży zapas";
}
void WyswietlMozliwe()
{
    
    Console.WriteLine("mozliwe czynnosci:");
    
    if (gra.CzyMoznaIsc("prawo"))
    {
        Console.WriteLine("mozna isc w prawo");
    }
    if (gra.CzyMoznaIsc("lewo"))
    {
        Console.WriteLine("mozna isc w lewo");
    }
    if (gra.CzyMoznaWykonac("karta"))
    {
        Console.WriteLine("mozna wziac karte");
    }
    if (gra.CzyMoznaWykonac("bezpiecznik"))
    {
        Console.WriteLine("mozna wziac bezpiecznik");
    }
    if (gra.CzyMoznaWykonac("napraw"))
    {
        Console.WriteLine("mozna naprawic");
    }
    if (gra.CzyMoznaWykonac("wyjdz"))
    {
        Console.WriteLine("mozna wyjsc");
    }
}