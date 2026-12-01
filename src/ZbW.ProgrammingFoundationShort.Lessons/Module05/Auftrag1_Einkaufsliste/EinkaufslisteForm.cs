namespace ZbW.ProgrammingFoundationShort.Lessons.Module05.Auftrag1_Einkaufsliste;

// ============================================================
// AUFTRAG 1 – Einkaufsliste (⭐ Einfach | ~15 Min.)
//
// Verwaltet eine Einkaufsliste mit List<string>.
//
// Anforderungen:
//   - TxtArtikel: Artikel eingeben
//   - CmdHinzufuegen: Zur Liste hinzufügen
//   - CmdEntfernen: Ausgewählten Artikel entfernen
//   - CmdAlleLoeschen: Alle löschen
//   - LblAnzahl: Anzahl anzeigen
// ============================================================

public partial class EinkaufslisteForm : Form
{
  // TODO 1: private List<string> _artikel = new();
  // Feld der Klasse: Die Liste bleibt zwischen den Button-Klicks erhalten.
  private List<string> _artikel = new();

  public EinkaufslisteForm()
  {
    InitializeComponent();
  }

  private void CmdHinzufuegen_Click(object sender, EventArgs e)
  {
    // TODO 2: Leere Eingabe prüfen
    if (string.IsNullOrWhiteSpace(TxtArtikel.Text))
    {
      MessageBox.Show("Bitte einen Artikel eingeben.");
      return;
    }

    // TODO 3: _artikel.Add(TxtArtikel.Text.Trim())
    // Trim entfernt Leerzeichen am Anfang und Ende. Add speichert den Artikel.
    _artikel.Add(TxtArtikel.Text.Trim());

    // TODO 4: ListBox aktualisieren, LblAnzahl setzen
    AktualisiereListBox();

    // TODO 5: TxtArtikel leeren und fokussieren
    TxtArtikel.Clear();
    TxtArtikel.Focus();
  }

  private void CmdEntfernen_Click(object sender, EventArgs e)
  {
    // TODO 6: SelectedIndex prüfen (>= 0)
    // -1 bedeutet: nichts ausgewählt. Index 0 ist der erste Artikel.
    if (LstArtikel.SelectedIndex < 0)
    {
      return;
    }

    // TODO 7: _artikel.RemoveAt(LstArtikel.SelectedIndex)  – Index statt Text (Duplikate!)
    _artikel.RemoveAt(LstArtikel.SelectedIndex);

    // TODO 8: ListBox aktualisieren
    AktualisiereListBox();
  }

  private void CmdAlleLoeschen_Click(object sender, EventArgs e)
  {
    // TODO 9: _artikel.Clear(), ListBox leeren, LblAnzahl = "0"
    _artikel.Clear();
    AktualisiereListBox();
  }

  private void AktualisiereListBox()
  {
    // TODO 10: LstArtikel.Items.Clear();
    //          foreach (string a in _artikel) LstArtikel.Items.Add(a);
    //          LblAnzahl.Text = $"Artikel: {_artikel.Count}";
    // Die Liste enthält die Daten; die ListBox zeigt sie nur an.
    LstArtikel.Items.Clear();
    foreach (string artikel in _artikel)
    {
      LstArtikel.Items.Add(artikel);
    }
    LblAnzahl.Text = $"Artikel: {_artikel.Count}";
  }
}
