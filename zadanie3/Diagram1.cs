
public class Zwierze
{
    public double Masa { get; set; }
    public int Wiek { get; set; }

    public void Patrz() { Console.WriteLine("Zwierzę patrzy."); }
    public void Oddychaj() { Console.WriteLine("Zwierzę oddycha."); }
}

public class Ryba : Zwierze
{
    public int Pletwy { get; set; }
    public void Plyn() { Console.WriteLine("Ryba płynie."); }
}

public class Ssak : Zwierze
{
    public void Biegnij() { Console.WriteLine("Ssak biegnie."); }
}

public class Ptak : Zwierze
{
    public void Lec() { Console.WriteLine("Ptak leci."); }
}

public class Pies : Ssak
{
    public string Rasa { get; set; }
    public string KolorSiersci { get; set; }

    public void Szczekaj() { Console.WriteLine("Pies szczekaxd."); }
    public void DajLape() { Console.WriteLine("Pies podaje łape."); }
    public void Aportuj() { Console.WriteLine("Pies aportuje."); }
}