class Gra
{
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