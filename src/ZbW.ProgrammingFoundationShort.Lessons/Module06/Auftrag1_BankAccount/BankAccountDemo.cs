namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag1_BankAccount;

// ============================================================
// AUFTRAG 1 – BankAccount (⭐ Einfach | ~15 Min.)
//
// Erstelle eine BankAccount-Klasse und teste sie.
//
// Anforderungen:
//   - BankAccount.cs: Owner, Balance, Deposit, Withdraw, ToString
//   - Konstruktor mit optionalem initialBalance = 0
//   - 2 Objekte erstellen, Methoden aufrufen
//   - Kontostand nach Transaktionen anzeigen
// ============================================================

public static class BankAccountDemo
{
  public static void Start()
  {
    // TODO 1: Zwei BankAccount-Objekte erstellen
    //         var konto1 = new BankAccount("Anna", 1000m);
    //         var konto2 = new BankAccount("Bob");
    // Zwei Objekte derselben Klasse haben getrennte Kontostände.
    // Das m kennzeichnet einen decimal-Wert (hier für Geldbeträge).
    BankAccount konto1 = new BankAccount("Anna", 1000m);
    BankAccount konto2 = new BankAccount("Bob");
    Console.WriteLine("Start:");
    Console.WriteLine(konto1);
    Console.WriteLine(konto2);

    // TODO 2: Transaktionen durchführen
    //         konto1.Deposit(200m);
    //         bool erfolg = konto1.Withdraw(1500m); // soll false zurückgeben
    konto1.Deposit(200m);
    Console.WriteLine($"Nach Einzahlung: {konto1}");
    bool erfolg = konto1.Withdraw(1500m);
    Console.WriteLine($"1500 CHF abheben erfolgreich: {erfolg}");
    Console.WriteLine(konto1);
    erfolg = konto1.Withdraw(300m);
    Console.WriteLine($"300 CHF abheben erfolgreich: {erfolg}");
    Console.WriteLine(konto1);
    konto2.Deposit(50m);

    // TODO 3: ToString() aufrufen und ausgeben
    // ToString liefert den lesbaren Text zum jeweiligen Objekt.
    Console.WriteLine(konto1.ToString());
    Console.WriteLine(konto2.ToString());
  }
}