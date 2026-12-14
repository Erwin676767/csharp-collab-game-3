namespace Wyprawa.Core;
public class Gra 
{
    public int EnergiaPoczatkowa { get; }
    public int Pokoj { get; private set; }
    public int Energia { get; private set; }
    public bool Karta { get; private set; }
    public bool Bezpiecznik { get; private set; }
    public bool Zasilanie { get; private set; }
    public bool Koniec { get; private set; }
    public bool Wygrana { get; private set; }
    public readonly string[] Pokoje =
    {
        "Recepcja",
        "Magazyn",
        "Serwerowania",
        "Wyjście"
    };
    public int LiczbaOdwiedzonych 
    {
        get
        {
            return _dziennik.LiczbaOdwiedzonych;
        } 
    
    }

    public int LiczbaWpisow     
    {
        get
        {
            return _dziennik.LiczbaWpisow;
        } 
    
    }

    private DziennikWyprawy _dziennik = new DziennikWyprawy();

    public bool CzyOdwiedzono(int numer)
    {
        return _dziennik.CzyOdwiedzono(numer);
    }

    public Gra(int energiaPoczatkowa = 10)
    {
        this.EnergiaPoczatkowa = energiaPoczatkowa;
    }
    public void Start()
    {
        this.Pokoj = 1;
        this.Energia = this.EnergiaPoczatkowa;
        this.Karta = false;
        this.Bezpiecznik = false;
        this.Zasilanie = false;
        this.Koniec = false;
        this.Wygrana = false;

        _dziennik.Reset();
    }
    public string NazwaPokoju(int numer)
    {
        if (numer >= 1 && numer <= this.Pokoje.Length)
        return this.Pokoje[numer - 1];

    return "Nieznane pomieszczenie";
    }
    public bool CzyMoznaIsc(string? kierunek)
    {
        if (this.Koniec) return false;

        if (kierunek != "prawo" && kierunek != "lewo")
        {
            return false;
        }

        if(kierunek == "lewo" && this.Pokoj < 2 || kierunek == "prawo" && this.Pokoj > 3) 
        {
            return false;
        }
        return true;
    }
    public WynikOperacji Idz(string? kierunek)
    {
        if (this.Koniec) return new WynikOperacji(false, "Gra jest skończona");
    
        int nastepnyPokoj = this.Pokoj;
        if(kierunek == "lewo") nastepnyPokoj--;
        else if(kierunek == "prawo") nastepnyPokoj++;
        else
        {
            return new WynikOperacji(false, "Zły kierunek!");
        }
        if (!CzyMoznaIsc(kierunek)) return new WynikOperacji(false, $"Jestes na granicy! Nie możesz isc w {kierunek}");

        this.Pokoj = nastepnyPokoj;
        this._dziennik.Odwiedz(this.Pokoj);
        this._dziennik.DodajWpis( $"Ruch w {kierunek} do pomieszczenia {NazwaPokoju(nastepnyPokoj)}");
        ZakonczTure();

        return new WynikOperacji(true, $"Ruch w {kierunek} do pomieszczenia {NazwaPokoju(nastepnyPokoj)}");
    }   
    private void ZakonczTure()
    {
        Energia = Energia - 1;

        if (Wygrana)
        {
            Koniec = true;
            
        }
        else if (Energia <= 0)
        {
            Koniec = true;
        }
    }
    public WynikOperacji Akcja(string? co)
    {
        
        if (Koniec)
        {
            return new WynikOperacji(false, "Gra zostala zakończona.");
        }

        if (co == "karta")
        {
            if (Pokoj != 1 || Karta)
            {
                return new WynikOperacji(false, "Tutaj nie ma karty do zebrania.");
            }

            Karta = true;

            _dziennik.DodajWpis("Zabranie karty");
            ZakonczTure();

            return new WynikOperacji(true, "Zabierasz karte.");
        }

        if (co == "bezpiecznik")
        {
            if (Pokoj != 2 || Bezpiecznik || Zasilanie)
            {
                return new WynikOperacji(false, "Tutaj nie ma bezpiecznika do zebrania.");
            }

            Bezpiecznik = true;

            _dziennik.DodajWpis("Zabranie bezpiecznika");
            ZakonczTure();

            return new WynikOperacji(true, "Zabierasz bezpiecznik.");
        }

        if (co == "napraw")
        {
            if (Pokoj != 3)
            {
                return new WynikOperacji(false, "Nie możesz naprawić zasilania w tym pokoju.");
            }
            else if (Zasilanie)
            {
                return new WynikOperacji(false, "Zasilanie jest włączone.");
            }
            else if (!Bezpiecznik)
            {
                return new WynikOperacji(false, "Nie masz bezpiecznika.");
            }

            Bezpiecznik = false;
            Zasilanie = true;

            _dziennik.DodajWpis("Naprawa zasilania");

            ZakonczTure();

            return new WynikOperacji(true, "Naprawiasz zasilanie!");
        }

        if (co == "wyjdz")
        {
            if (Pokoj != 4)
            {
                return new WynikOperacji(false, "Nie możesz wyjść z tego pokoju.");
            }
            else if (!Karta)
            {
                return new WynikOperacji(false, "Nie masz karty, nie możesz wyjść.");
            }
            else if (!Zasilanie)
            {
                return new WynikOperacji(false, "Zasilanie jest wyłączone, nie możesz wyjść.");
            }

            _dziennik.DodajWpis("Wyjście i wygrana");
            Wygrana = true;
            Koniec = true;
            
            ZakonczTure();
            return new WynikOperacji(true, "Wygrana");
        }
        return new WynikOperacji(false, "Błąd");
    }

    public bool CzyMoznaWykonac(string? co)
    {
        if (Koniec)
        {
            return false;
        }
        if (co == "karta")
        {
            return !(Pokoj != 1 || Karta);
        }
        if (co == "bezpiecznik")
        {
            return !(Pokoj != 2 || Bezpiecznik || Zasilanie);
        }
        if (co == "napraw")
        {
            return !(Pokoj != 3 || Zasilanie || !Bezpiecznik);
            
        }
        if (co == "wyjdz")
        {
            return !(Pokoj != 4 || !Karta || !Zasilanie);
        }
        return false;
    }
    public string PobierzWpis(int indeks)
    {
        return _dziennik.PobierzWpis(indeks);
    }
}