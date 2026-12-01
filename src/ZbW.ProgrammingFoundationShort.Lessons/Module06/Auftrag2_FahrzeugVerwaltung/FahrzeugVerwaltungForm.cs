namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag2_FahrzeugVerwaltung;

// ============================================================
// AUFTRAG 2 – FahrzeugVerwaltung (⭐⭐ Mittel | ~30 Min.)
//
// Verwaltet Fahrzeuge mit einer Klasse Vehicle.
//
// Anforderungen:
//   - Vehicle.cs: Klasse mit Make/Model/Year/Price/Age/Description
//   - TxtMake/Model/Year/Price + CmdHinzufuegen
//   - LstFahrzeuge: alle Fahrzeuge anzeigen
//   - CmdGuenstigstes: günstigstes Fahrzeug in LblErgebnis anzeigen
// ============================================================

public partial class FahrzeugVerwaltungForm : Form
{
  // TODO 1: private List<Vehicle> _fahrzeuge = new();
  // Die Liste speichert ganze Fahrzeug-Objekte, nicht nur deren Beschreibung.
  private List<Vehicle> _fahrzeuge = new List<Vehicle>();

  public FahrzeugVerwaltungForm()
  {
    InitializeComponent();
  }

  private void CmdHinzufuegen_Click(object sender, EventArgs e)
  {
    // TODO 2: Vehicle-Objekt mit Konstruktor aus Eingabefeldern erstellen
    string make = TxtMake.Text.Trim();
    string model = TxtModel.Text.Trim();
    if (string.IsNullOrWhiteSpace(make) || string.IsNullOrWhiteSpace(model))
    {
      MessageBox.Show("Bitte Marke und Modell eingeben.");
      return;
    }
    if (!int.TryParse(TxtYear.Text, out int year) || year < 1886 || year > DateTime.Now.Year)
    {
      MessageBox.Show($"Bitte ein Baujahr zwischen 1886 und {DateTime.Now.Year} eingeben.");
      return;
    }
    if (!decimal.TryParse(TxtPrice.Text, out decimal price) || price < 0)
    {
      MessageBox.Show("Bitte einen gültigen Preis ab 0 CHF eingeben.");
      return;
    }

    // new ruft den Konstruktor auf und erstellt ein Fahrzeug mit diesen vier Angaben.
    Vehicle fahrzeug = new Vehicle(make, model, year, price);

    // TODO 3: Zur Liste hinzufügen, ListBox aktualisieren
    _fahrzeuge.Add(fahrzeug);
    LstFahrzeuge.Items.Clear();
    foreach (Vehicle eintrag in _fahrzeuge)
    {
      LstFahrzeuge.Items.Add(eintrag.Description());
    }
    LblErgebnis.Text = "";
    TxtMake.Clear();
    TxtModel.Clear();
    TxtYear.Clear();
    TxtPrice.Clear();
    TxtMake.Focus();
  }

  private void CmdGuenstigstes_Click(object sender, EventArgs e)
  {
    // TODO 4: Prüfen ob Liste leer
    if (_fahrzeuge.Count == 0)
    {
      LblErgebnis.Text = "Noch keine Fahrzeuge vorhanden.";
      return;
    }

    // TODO 5: Günstigstes Fahrzeug per Schleife finden
    // Zunächst gilt das erste Fahrzeug als günstigstes. Dann vergleichen wir alle Preise.
    Vehicle guenstigstes = _fahrzeuge[0];
    foreach (Vehicle fahrzeug in _fahrzeuge)
    {
      if (fahrzeug.Price < guenstigstes.Price)
      {
        guenstigstes = fahrzeug;
      }
    }

    // TODO 6: LblErgebnis.Text = günstigstes.Description()
    LblErgebnis.Text = guenstigstes.Description();
  }
}
