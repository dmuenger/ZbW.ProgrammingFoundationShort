namespace ZbW.ProgrammingFoundationShort.Lessons.Module05.Auftrag2_WoerterbuchApp;

// ============================================================
// AUFTRAG 2 – WoerterbuchApp (⭐⭐ Mittel | ~30 Min.)
//
// Übersetzungs-App mit Dictionary<string,string>.
//
// Anforderungen:
//   - 5 Wörter vorausfüllen (Deutsch → Englisch)
//   - TxtSuche + CmdNachschlagen: TryGetValue für Übersetzung
//   - TxtKeyNeu + TxtValueNeu + CmdHinzufuegen: ContainsKey-Prüfung
//   - LstEintraege: alle Einträge anzeigen
// ============================================================

public partial class WoerterbuchAppForm : Form
{
  // TODO 1: private Dictionary<string, string> _woerterbuch = new();
  // Schlüssel = deutsches Wort, Wert = englische Übersetzung.
  private Dictionary<string, string> _woerterbuch = new();

  public WoerterbuchAppForm()
  {
    InitializeComponent();
    // TODO 2: 5 Wörter vorab einfügen (z.B. Hund → Dog, Katze → Cat...)
    _woerterbuch.Add("Hund", "Dog");
    _woerterbuch.Add("Katze", "Cat");
    _woerterbuch.Add("Haus", "House");
    _woerterbuch.Add("Buch", "Book");
    _woerterbuch.Add("Wasser", "Water");
    // TODO 3: AktualisiereListBox() aufrufen
    AktualisiereListBox();
  }

  private void CmdNachschlagen_Click(object sender, EventArgs e)
  {
    // TODO 4: TryGetValue für TxtSuche.Text
    //         Gefunden: LblErgebnis anzeigen
    //         Nicht gefunden: "Kein Eintrag für..."
    string suche = TxtSuche.Text.Trim();
    // Wie bei TryParse: bool meldet Erfolg, out liefert das Ergebnis.
    // Hier wird ein Wort gesucht, keine Zahl umgewandelt. Gross-/Kleinschreibung zählt.
    bool gefunden = _woerterbuch.TryGetValue(suche, out string uebersetzung);
    if (gefunden)
    {
      LblErgebnis.Text = $"{suche} → {uebersetzung}";
    }
    else
    {
      LblErgebnis.Text = $"Kein Eintrag für: {suche}";
    }
  }

  private void CmdHinzufuegen_Click(object sender, EventArgs e)
  {
    // TODO 5: Leere Felder prüfen
    string key = TxtKeyNeu.Text.Trim();
    string value = TxtValueNeu.Text.Trim();
    if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(value))
    {
      MessageBox.Show("Bitte das deutsche und das englische Wort eingeben.");
      return;
    }

    // TODO 6: ContainsKey-Prüfung → Überschreiben bestätigen
    if (_woerterbuch.ContainsKey(key))
    {
      DialogResult antwort = MessageBox.Show(
        $"Für {key} gibt es bereits eine Übersetzung. Überschreiben?",
        "Eintrag vorhanden", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
      if (antwort != DialogResult.Yes)
      {
        return;
      }
    }

    // TODO 7: _woerterbuch[key] = value;
    // Neuer Schlüssel: hinzufügen. Bestehender Schlüssel: Wert ersetzen.
    _woerterbuch[key] = value;

    // TODO 8: AktualisiereListBox()
    AktualisiereListBox();
    TxtKeyNeu.Clear();
    TxtValueNeu.Clear();
    TxtKeyNeu.Focus();
  }

  private void AktualisiereListBox()
  {
    // TODO 9: LstEintraege befüllen aus _woerterbuch
    LstEintraege.Items.Clear();
    // foreach nimmt nacheinander jedes Paar aus dem Wörterbuch.
    foreach (KeyValuePair<string, string> eintrag in _woerterbuch)
    {
      LstEintraege.Items.Add($"{eintrag.Key} → {eintrag.Value}");
    }
  }
}
