namespace ZbW.ProgrammingFoundationShort.Lessons.Module03.Auftrag1_Zahlenraten;

// ============================================================
// AUFTRAG 1 – Zahlenraten (⭐ Einfach | ~15 Min.)
//
// Das Programm generiert eine Zufallszahl und der Benutzer
// versucht sie zu erraten.
//
// Anforderungen:
//   - Random-Zahl zwischen 1 und 100 generieren
//   - while-Schleife bis geraten
//   - Hinweise: "Zu klein" / "Zu gross"
//   - Versuchszähler und Glückwunsch am Ende
// ============================================================

public static class Zahlenraten
{
  public static void Start()
  {
    // TODO 1: Random-Objekt erstellen, Zufallszahl 1-100 generieren
    //         var random = new Random();
    //         int geheimzahl = random.Next(1, 101);
    var random = new Random();
    int geheimzahl = random.Next(1, 101);

    // TODO 2: Variablen für Versuchszähler und geraten-Flag
    int versuche = 0;
    bool geraten = false;

    // TODO 3: while-Schleife (!geraten)
    //         - Eingabe lesen
    //         - int.TryParse prüfen
    //         - Hinweis ausgeben (zu klein / zu gross / richtig)
    //         - Versuchszähler erhöhen
    while (!geraten)
    {
      Console.Write("Dein Tipp (1-100): ");
      string eingabe = Console.ReadLine();
      // Ein beendeter Eingabestrom soll keine Endlosschleife verursachen.
      if (eingabe == null)
      {
        return;
      }

      if (!int.TryParse(eingabe, out int tipp) || tipp < 1 || tipp > 100)
      {
        Console.WriteLine("Bitte eine ganze Zahl zwischen 1 und 100 eingeben.");
        continue; // Zur nächsten Eingabe; ungültige Eingaben zählen nicht.
      }

      versuche++;
      if (tipp < geheimzahl)
      {
        Console.WriteLine("Zu klein!");
      }
      else if (tipp > geheimzahl)
      {
        Console.WriteLine("Zu gross!");
      }
      else
      {
        geraten = true;
      }
    }

    // TODO 4: Glückwunsch mit Anzahl Versuche ausgeben
    Console.WriteLine($"Richtig! Glückwunsch, du hast {versuche} Versuche gebraucht.");
  }
}
