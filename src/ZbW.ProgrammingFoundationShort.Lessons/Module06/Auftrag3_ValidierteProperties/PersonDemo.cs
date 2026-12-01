namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag3_ValidierteProperties;

// ============================================================
// AUFTRAG 3 – ValidierteProperties (⭐⭐⭐ Erweitert | ~30 Min.)
// ============================================================

public static class PersonDemo
{
  public static void Start()
  {
    // TODO 1: Person-Objekt erstellen: var p = new Person("Anna", 25, "anna@mail.ch");
    Person p = new Person("Anna", 25, "anna@mail.ch");

    // TODO 2: Console.WriteLine(p);
    Console.WriteLine(p); // Verwendet automatisch die überschriebene ToString-Methode.

    // TODO 3: Ungültige Werte testen (try-catch)
    //         new Person("", 200, "keine-email") -> Exception abfangen und ausgeben
    // throw meldet einen Fehler; catch fängt ihn ab, damit die Demo weiterläuft.
    try
    {
      Person ungueltig = new Person("", 200, "keine-email");
    }
    catch (ArgumentException ex)
    {
      Console.WriteLine($"Ungültige Person: {ex.Message}");
    }

    // Der erste Fehler beendet den Konstruktor. Deshalb Alter und E-Mail separat testen.
    try
    {
      p.Age = 200;
    }
    catch (ArgumentOutOfRangeException ex)
    {
      Console.WriteLine($"Ungültiges Alter: {ex.Message}");
    }
    try
    {
      p.Email = "keine-email";
    }
    catch (ArgumentException ex)
    {
      Console.WriteLine($"Ungültige E-Mail: {ex.Message}");
    }
    Console.WriteLine($"Nach den abgewiesenen Änderungen: {p}");


    // Bonus/Ausblick: Wann wären Equals() und GetHashCode() sinnvoll?
    // Beispielsweise zum fachlichen Vergleichen von Personen oder für HashSet/Dictionary.
    // Welche Eigenschaften eine Person eindeutig bestimmen, müsste vorher festgelegt werden.
  }
}
