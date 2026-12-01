namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag3_ValidierteProperties;

// ============================================================
// HILFSKLASSE: Person mit validierenden Properties
// ============================================================

public class Person
{
  private string _name = "";
  private int _age;
  private string _email = "";

  // TODO: Name-Property mit Validierung (nicht leer)
  public string Name
  {
    get => _name;
    set
    {
      // TODO: if empty -> throw ArgumentException
      // value ist der neue Wert, zum Beispiel bei person.Name = "Anna".
      if (string.IsNullOrWhiteSpace(value))
      {
        throw new ArgumentException("Name darf nicht leer sein.");
      }
      _name = value.Trim();
    }
  }

  // TODO: Age-Property mit Validierung (0-120)
  public int Age
  {
    get => _age;
    set
    {
      // TODO: if < 0 || > 120 -> throw ArgumentOutOfRangeException
      if (value < 0 || value > 120)
      {
        throw new ArgumentOutOfRangeException(nameof(value), "Alter muss zwischen 0 und 120 liegen.");
      }
      _age = value;
    }
  }

  // TODO: Email-Property mit Validierung (enthält @)
  public string Email
  {
    get => _email;
    set
    {
      // TODO: if !Contains("@") -> throw ArgumentException
      // Einfache Prüfung gemäss Aufgabe, keine vollständige E-Mail-Validierung.
      if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
      {
        throw new ArgumentException("E-Mail muss ein @-Zeichen enthalten.");
      }
      _email = value;
    }
  }

  // TODO: Konstruktor mit name, age und email ergänzen.
  public Person(string name, int age, string email)
  {
    // Über die Properties zuweisen: So gelten deren Prüfungen schon beim Erstellen.
    Name = name;
    Age = age;
    Email = email;
  }

  public override string ToString()
  {
    return $"{Name}, {Age} Jahre, {Email}";
  }
}
