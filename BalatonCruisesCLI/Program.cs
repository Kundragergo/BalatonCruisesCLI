using System;
using System.Collections.Generic;
using System.IO;

List<Cruise> Cruises = new List<Cruise>();

const string FilePath = "..\\..\\..\\data\\cruises.csv";
using StreamReader sr = new(FilePath);
_ = sr.ReadLine();
while (!sr.EndOfStream)
{
    var reszek = sr.ReadLine().Split(';');
    Cruises.Add(new()
    {
        Datum = DateOnly.Parse(reszek[0]),
        Jarat = reszek[1],
        Kikoto = reszek[2],
        Tav_km = double.Parse(reszek[3].Replace('.', ',')),
        Ido_perc = int.Parse(reszek[4]),
        Utasok = int.Parse(reszek[5]),
        Kapitany = reszek[6]
    });
}
sr.Close();

foreach (var item in Cruises)
{
    Console.WriteLine(item);
}

var Jaratok = Cruises.GroupBy(c => c.Jarat);
Console.WriteLine($"1. Járatok száma: {Jaratok.Count()}");

var OsszesUtas = Cruises.Sum(c => c.Utasok);
Console.WriteLine($"2. Összes utas: {OsszesUtas}");

var LegtobbUtas = Cruises.MaxBy(c => c.Utasok);
Console.WriteLine($"3. Legtöbb utas: \n {LegtobbUtas}");


var AtlagHossz = Cruises.Average(c => c.Tav_km);
Console.WriteLine($"4. Átlagos hossz: {Math.Round(AtlagHossz, 2)} km");

var Volte = Cruises.Any(c => c.Ido_perc > 180);
Console.WriteLine($"5. {(Volte ? "Igen" : "Nem")} volt olyan járat, ami 180 percnél tovább tartott");

Console.WriteLine($"6. Legalább 30 km hosszú járatok:");
var Legalabb = Cruises.Where(x => x.Tav_km >= 30).OrderByDescending(c => c.Tav_km);
foreach (var l in Legalabb)
{
    Console.WriteLine($"\t{l.Jarat} : {l.Tav_km} km");
}

Console.WriteLine($"7. Kikötőnként a járatok száma:");
var JaratSzam = Cruises.GroupBy(c => c.Kikoto);
foreach (var j in JaratSzam)
{
    Console.WriteLine($"\t{j.Key} : {j.Count()} járat");
}

Console.WriteLine($"8. Kikötőnként az utasok száma:");
var UtasokSzama = Cruises.GroupBy(c => c.Kikoto);
foreach (var u in UtasokSzama)
{
    Console.WriteLine($"\t{u.Key} : {u.Sum(c => c.Utasok)} utas");
}

Console.WriteLine("9. Kapitányonként leghosszabb járat:");
var KapitanyHossz = Cruises.GroupBy(x => x.Kapitany).OrderBy(x => x.Key);
foreach (var csak in KapitanyHossz)
{
    var legjobb = csak.MaxBy(x => x.Tav_km);
    Console.WriteLine($"\t{legjobb.Kapitany} : {legjobb.Tav_km:0.0} km");
}

