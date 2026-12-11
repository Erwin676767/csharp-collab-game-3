class WynikOperacji
{
    bool UdaloSie { get; }
    string Komunikat { get; }
    public WynikOperacji(bool udaloSie, string komunikat)
    {
        UdaloSie = udaloSie;
        Komunikat = komunikat;
    }
}