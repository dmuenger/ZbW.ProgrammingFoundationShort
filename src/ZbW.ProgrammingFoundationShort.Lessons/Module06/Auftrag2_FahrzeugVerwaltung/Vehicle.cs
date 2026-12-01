namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag2_FahrzeugVerwaltung;

// ============================================================
// KLASSE Vehicle – von dir zu schreiben
//
//   - Properties Make, Model (string), Year (int), Price (decimal)
//   - Konstruktor, der alle vier Properties setzt
//   - Property Age (nur get): DateTime.Now.Year - Year
//   - Methode string Description(): z. B. "2020 VW Golf – 18500.00 CHF (Alter: 6 Jahre)"
// ============================================================

public class Vehicle
{
  // TODO 1: Properties Make, Model, Year, Price
  // Properties sind Eigenschaften eines einzelnen Fahrzeug-Objekts.
  public string Make { get; set; }
  public string Model { get; set; }
  public int Year { get; set; }
  public decimal Price { get; set; }

  // TODO 2: Konstruktor Vehicle(string make, string model, int year, decimal price)
  public Vehicle(string make, string model, int year, decimal price)
  {
    Make = make;
    Model = model;
    Year = year;
    Price = price;
  }

  // TODO 3: Property Age
  // Nur get: Das Alter wird beim Lesen berechnet, nicht separat gespeichert.
  public int Age
  {
    get { return DateTime.Now.Year - Year; }
  }

  // TODO 4: Methode Description()
  public string Description()
  {
    return $"{Year} {Make} {Model} – {Price:F2} CHF (Alter: {Age} Jahre)";
  }
}
