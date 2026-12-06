using Pracownia;
using System.Text.Json;

Pracownik pracownik_1 = new("Waldemar", "Dobrogoszcz", 64, "Laureat z Fizyki");

Console.WriteLine("Pracownik 1");
Console.WriteLine($"Imie: {pracownik_1.Imie}");
Console.WriteLine($"Nazwisko: {pracownik_1.Nazwisko}");
Console.WriteLine($"Wiek: {pracownik_1.Wiek}");
Console.WriteLine($"Osiagniecie: {pracownik_1.Osiagniecie}");

string json1 = JsonSerializer.Serialize(pracownik_1);
File.WriteAllText("pracownik_1.json", json1);

string czytanie = File.ReadAllText("pracownik_1.json");
Console.WriteLine(czytanie);



