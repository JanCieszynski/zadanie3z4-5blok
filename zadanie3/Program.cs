
Console.WriteLine("=== TEST DIAGRAMU 1 ===");
Pies mojPies = new Pies
{
    Rasa = "Corgi",
    Wiek = 3,
    Masa = 12.5,
    KolorSiersci = "Rudy"
};
mojPies.Oddychaj(); 
mojPies.Biegnij(); 
mojPies.Szczekaj(); 

Console.WriteLine("\n=== TEST DIAGRAMU 2 ===");
Cat mojKot = new Cat { Name = "Bibiska" };
Console.Write($"{mojKot.Name} mówi: ");
mojKot.MakeSound();

Console.WriteLine("\n=== TEST DIAGRAMU 3 ===");
Samochód mojeAuto = new Samochód
{
    Marka = "Audi",
    Kolor = "Czarny",
    Nadwozie = "Sedan"
};
mojeAuto.Jedz(); 
Console.WriteLine($"Czy auto jedzie? {mojeAuto.CzyJedzie()}");
Autobus bus = new Autobus { Marka = "Solaris", LiczbaKasownikow = 3 };
bus.Zatrzymaj();
Console.WriteLine($"Czy autobus jedzie? {bus.CzyJedzie()}");
Console.WriteLine($"Czy limit pasażerów ok? {bus.CzyLimitOk()}");
