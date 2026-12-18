using MyApp;

int zmienna = 10;
var result = Porownanie.Sprawdz(zmienna);

Console.WriteLine(result ? "Zmienna jest większa niż 5." : "Zmienna jest mniejsza lub równa 5.");
return result ? 1 : 0;