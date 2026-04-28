public class Pojazd
{
    public string Kolor { get; set; }
    public int LiczbaKol { get; set; }
    public string Marka { get; set; }
    private bool _czyJedzie;

    public bool CzyJedzie() => _czyJedzie;

    public bool Jedz()
    {
        _czyJedzie = true;
        return _czyJedzie;
    }
    public bool Zatrzymaj()
    {
        _czyJedzie = false;
        return _czyJedzie;
    }
}
public class Samochód : Pojazd
{
    public string Nadwozie { get; set; }
}
public class Autobus : Pojazd
{
    public bool LimitKierowcy { get; set; }
    public int LiczbaKasownikow { get; set; }

    public bool CzyLimitOk()
    {
        Console.WriteLine("Sprawdzanie limitu pasażerów...");
        return true;
    }
}