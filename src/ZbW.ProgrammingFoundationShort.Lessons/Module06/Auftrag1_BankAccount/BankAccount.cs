namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag1_BankAccount;

// ============================================================
// HILFSKLASSE: BankAccount
// ============================================================

public class BankAccount
{
  // TODO: Owner (string), Balance (decimal, private setter)
  // TODO: Konstruktor(string owner, decimal initialBalance = 0)
  // TODO: void Deposit(decimal amount) – Betrag > 0 prüfen
  // TODO: bool Withdraw(decimal amount) – false wenn nicht genug Guthaben
  // TODO: override ToString(): $"[{Owner}] Saldo: {Balance:F2} CHF"

  public string Owner { get; private set; } = "";
  public decimal Balance { get; private set; }
  // get erlaubt Lesen von aussen. private set erlaubt Änderungen nur in dieser Klasse.

  public BankAccount(string owner, decimal initialBalance = 0)
  {
    // TODO: Owner und Balance setzen (initialBalance >= 0 prüfen)
    // Der Konstruktor wird bei new BankAccount(...) ausgeführt.
    if (string.IsNullOrWhiteSpace(owner))
    {
      throw new ArgumentException("Kontoinhaber darf nicht leer sein.");
    }
    if (initialBalance < 0)
    {
      throw new ArgumentOutOfRangeException(nameof(initialBalance), "Startguthaben darf nicht negativ sein.");
    }
    Owner = owner.Trim();
    Balance = initialBalance;
  }

  public void Deposit(decimal amount)
  {
    // TODO: Betrag > 0 prüfen, Balance erhöhen
    if (amount <= 0)
    {
      throw new ArgumentException("Einzahlbetrag muss positiv sein.");
    }
    Balance += amount;
  }

  public bool Withdraw(decimal amount)
  {
    // TODO: Betrag > 0 und <= Balance prüfen, Balance reduzieren, true/false zurückgeben
    if (amount <= 0)
    {
      throw new ArgumentException("Abhebebetrag muss positiv sein.");
    }
    if (amount > Balance)
    {
      // Früh aussteigen: Das Guthaben bleibt unverändert.
      return false;
    }
    Balance -= amount;
    return true;
  }

  public override string ToString()
  {
    // TODO: $"[{Owner}] Saldo: {Balance:F2} CHF"
    // F2 zeigt den Geldbetrag mit zwei Nachkommastellen an.
    return $"[{Owner}] Saldo: {Balance:F2} CHF";
  }
}