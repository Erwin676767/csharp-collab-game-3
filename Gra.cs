class Gra
{
    public int EnergiaPoczatkowa { get; }
    public int Pokoj { get; private set; }
    public int Energia { get; private set; }
    public bool Karta { get; private set; }
    public bool Bezpiecznik { get; private set; }
    public bool Zasilanie { get; private set; }
    public bool Koniec { get; private set; }
    public bool Wygrana { get; private set; }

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
        string[] pokoje = {
            "Recepcja",
            "Magazyn",
            "Serwerowania",
            "Wyjście"
        };
        if (numer >= 1 && numer <= pokoje.Length)
        return pokoje[numer - 1];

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
}