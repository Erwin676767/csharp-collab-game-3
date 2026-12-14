namespace Wyprawa.Core;
public class WynikOperacji
{
    public bool UdaloSie { get; }
    public string Komunikat { get; }
    public WynikOperacji(bool udaloSie, string komunikat)
    {
        UdaloSie = udaloSie;
        Komunikat = komunikat;
    }
}