namespace ZbW.ProgrammingFoundationShort.Lessons.Module05.Auftrag3_FilmarchivAuswertung;

// ============================================================
// AUFTRAG 3 – FilmarchivAuswertung (⭐⭐⭐ Erweitert | ~30 Min.)
//
// Wertet ein Filmarchiv mit Dictionary, foreach und if aus.
// LINQ ist nur Bonus und wird hier nicht vorausgesetzt.
//
// Anforderungen:
//   - Dictionary<string, int>: Film → Erscheinungsjahr
//   - Alle Filme mit foreach ausgeben
//   - Filme ab 2000 mit foreach + if ausgeben
//   - Frühstes/spätestes Jahr und Anzahl Filme nach 2010 zählen
//   - Bonus: Dieselben Auswertungen mit LINQ lösen
// ============================================================

public static class FilmarchivAuswertung
{
  public static void Start()
  {
    // TODO 1: Dictionary mit 8 Filmen anlegen
    //         "The Shawshank Redemption" → 1994, "The Dark Knight" → 2008, ...
    Dictionary<string, int> filme = new()
    {
      { "The Shawshank Redemption", 1994 },
      { "The Dark Knight", 2008 },
      { "The Matrix", 1999 },
      { "Gladiator", 2000 },
      { "Inception", 2010 },
      { "Interstellar", 2014 },
      { "Parasite", 2019 },
      { "Dune", 2021 }
    };

    // TODO 2: Mit foreach und if auswerten:
    //         - Alle Filme ausgeben
    //         - Alle Filme ab 2000 ausgeben
    //         - Frühstes Erscheinungsjahr bestimmen
    //         - Spätestes Erscheinungsjahr bestimmen
    //         - Anzahl Filme nach 2010 zählen
    Console.WriteLine("Alle Filme:");
    foreach (KeyValuePair<string, int> film in filme)
    {
      // Key ist der Titel, Value ist das Erscheinungsjahr.
      Console.WriteLine($"{film.Key} ({film.Value})");
    }

    // Startwerte: Jedes echte Filmjahr ist kleiner als MaxValue und grösser als MinValue.
    int fruehstesJahr = int.MaxValue;
    int spaetestesJahr = int.MinValue;
    int anzahlNach2010 = 0;

    Console.WriteLine("\nFilme ab 2000:");
    foreach (KeyValuePair<string, int> film in filme)
    {
      int jahr = film.Value;
      if (jahr >= 2000)
      {
        Console.WriteLine($"{film.Key} ({jahr})");
      }

      // Einzelne if-Abfragen: Ein Film kann mehrere Bedingungen erfüllen.
      if (jahr < fruehstesJahr)
      {
        fruehstesJahr = jahr;
      }
      if (jahr > spaetestesJahr)
      {
        spaetestesJahr = jahr;
      }
      if (jahr > 2010)
      {
        anzahlNach2010++;
      }
    }

    // TODO 3: Ergebnisse ausgeben
    Console.WriteLine($"\nAnzahl Filme: {filme.Count}");
    // Bei der festen Liste sind acht Filme vorhanden; die Prüfung hilft beim Experimentieren.
    if (filme.Count > 0)
    {
      Console.WriteLine($"Frühstes Erscheinungsjahr: {fruehstesJahr}");
      Console.WriteLine($"Spätestes Erscheinungsjahr: {spaetestesJahr}");
    }
    else
    {
      Console.WriteLine("Keine Filme vorhanden.");
    }
    Console.WriteLine($"Anzahl Filme nach 2010: {anzahlNach2010}");

    // BONUS: Dieselben Auswertungen zusätzlich mit LINQ formulieren.
    // Optional für später: Zuerst die obigen foreach-Schleifen verstehen.
  }
}