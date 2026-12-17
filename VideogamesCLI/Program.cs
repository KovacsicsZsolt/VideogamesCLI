using System.Globalization;

using VideogamesCLI;

List<Videogame> videogames = [];
const string filePath = "..//..//..//Data//videogames.csv";

using StreamReader sr = new(filePath);
_ = sr.ReadLine();
while ((!sr.EndOfStream))
    {
        var v = sr.ReadLine().Split(',');
    videogames.Add(new()
    {
        Title = v[0],
        Genre = v[1],
        ReleaseDate = DateTime.Parse(v[2]),
        Gamers = int.Parse(v[3]),
        Rating = double.Parse(v[4], CultureInfo.InvariantCulture)
    });
        
    }

var f001 = videogames.Count();
Console.WriteLine($"1. feladat: A listában szereplő játékok száma: {f001} db");

var f002 = videogames.Where(v => v.Rating > 4.5).Count();
Console.WriteLine($"\n2. feladat: 4,5-nél jobb értékelésű játékok száma: {f002} db");

var f003 = videogames.MaxBy(v => v.Gamers);
Console.WriteLine($"\n3. feladat: A legtöbb aktív játékossal rendelkező játék:\n{f003}");

var f004 = videogames.Any(v => v.ReleaseDate < new DateTime (2020, 01, 01));
Console.WriteLine($"\n4. feladat: {(f004 ? "Van" : "Nincs")} 2020. január 1. előtt kiadott játék.");

var f005 = videogames.Average(v => v.Rating);
Console.WriteLine($"\n5.feladat: A játékok értékelésének átlaga: {f005:0.00}"); 

var f006 = videogames.Single(v => v.Title == "Cyber City 2077");
Console.WriteLine($"\n6. feladat: A „Cyber City 2077” adatai:\n{f006}");

var f007 = videogames.Where(v => v.Genre == "RPG").OrderByDescending(v => v.ReleaseDate);
Console.WriteLine($"\n7. feladat: RPG játékok a legújabbtól a legrégebbiig:");
foreach (var v in f007)
{
    Console.WriteLine($"\t- {v.ReleaseDate:yyyy. MM. dd.} {v.Title}");
}

var f008 = videogames.OrderByDescending(v => v.Rating).Take(3);
Console.WriteLine($"\n8. feladat: A három legjobb értékelésű játék:");
foreach (var v in f008)
{
    Console.WriteLine($"\t- {v.Title} ({v.Rating})");
}

var f009 = videogames.Where(v => v.ReleaseDate.Year == 2022).Average(v => v.Gamers);
Console.WriteLine($"\n9. feladat: A 2022-ben vagy később kiadott játékok átlagos aktív játékosszáma: {f009:0.00}");

var f010 = videogames.GroupBy(v => v.Genre).Select(v => new { Genre = v.Key, Count = v.Count() });
Console.WriteLine($"\n10. feladat: Játékok száma műfajonként:");
foreach (var v in f010)
{
    Console.WriteLine($"\t- {v.Genre, -10} {v.Count} db");
}

var f011 = videogames.GroupBy(v => v.Genre).Select(v => new { Genre = v.Key, best = v.MaxBy(v => v.Rating) });
Console.WriteLine($"\n11. feladat: Műfajonként a legjobb értékelésű játék:");
foreach (var v in f011)
{
    Console.WriteLine($"\t- {v.Genre,-10} {v.best.Title} ({v.best.Rating})");
}


Console.ReadKey();

// Határozza meg és írja ki, hány játék szerepel a listában!  p
// Írja ki, hány olyan játék van a listában, amelynek az értékelése 4,5-nél nagyobb!  p
// Írja ki annak a játéknak az adatait, amellyel a legtöbben játszanak!  p
// Határozza meg és írja ki, van-e a listában olyan játék, amelyet 2020.január 1. előtt adtak ki!  p
// Írja ki a listában szereplő játékok értékelésének átlagát két tizedesjegyre kerekítve!  p
// Írja ki a „Cyber City 2077ˮ című játék adatait! A megoldás használja ki, hogy pontosan ilyen című játékból
//egyetlen egy van.
// p
// Írja ki az RPG műfajú játékok kiadási dátumát és címét, a kiadás dátuma szerint csökkenő sorrendben!  p
// Írja ki a három legjobb értékelésű játék címét és értékelését!  p
// Írja ki, mennyi az átlagos aktív játékosszám a 2022-ben vagy azután kiadott játékoknál!  p
// Írja ki műfajonként, hogy az adott műfajban hány játék található!  p
// Írja ki minden műfajból a legjobb értékelésű játék címét és értékelését, a műfaj nevével együtt!