namespace ZbW.ProgrammingFoundationShort.Lessons.Module05.Auftrag1_Einkaufsliste;

partial class EinkaufslisteForm
{
  private System.ComponentModel.IContainer components = null;

  protected override void Dispose(bool disposing)
  {
    if (disposing && (components != null))
      components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    LblArtikel = new Label();
    TxtArtikel = new TextBox();
    CmdHinzufuegen = new Button();
    CmdEntfernen = new Button();
    CmdAlleLoeschen = new Button();
    LstArtikel = new ListBox();
    LblAnzahl = new Label();
    SuspendLayout();
    // 
    // LblArtikel
    // 
    LblArtikel.AutoSize = true;
    LblArtikel.Location = new Point(14, 27);
    LblArtikel.Name = "LblArtikel";
    LblArtikel.Size = new Size(55, 20);
    LblArtikel.TabIndex = 0;
    LblArtikel.Text = "Artikel:";
    // 
    // TxtArtikel
    // 
    TxtArtikel.Location = new Point(80, 23);
    TxtArtikel.Margin = new Padding(3, 4, 3, 4);
    TxtArtikel.Name = "TxtArtikel";
    TxtArtikel.Size = new Size(205, 27);
    TxtArtikel.TabIndex = 1;
    // 
    // CmdHinzufuegen
    // 
    CmdHinzufuegen.Location = new Point(297, 21);
    CmdHinzufuegen.Margin = new Padding(3, 4, 3, 4);
    CmdHinzufuegen.Name = "CmdHinzufuegen";
    CmdHinzufuegen.Size = new Size(114, 33);
    CmdHinzufuegen.TabIndex = 2;
    CmdHinzufuegen.Text = "Hinzufügen";
    CmdHinzufuegen.Click += CmdHinzufuegen_Click;
    // 
    // CmdEntfernen
    // 
    CmdEntfernen.Location = new Point(80, 67);
    CmdEntfernen.Margin = new Padding(3, 4, 3, 4);
    CmdEntfernen.Name = "CmdEntfernen";
    CmdEntfernen.Size = new Size(114, 33);
    CmdEntfernen.TabIndex = 3;
    CmdEntfernen.Text = "Entfernen";
    CmdEntfernen.Click += CmdEntfernen_Click;
    // 
    // CmdAlleLoeschen
    // 
    CmdAlleLoeschen.Location = new Point(206, 67);
    CmdAlleLoeschen.Margin = new Padding(3, 4, 3, 4);
    CmdAlleLoeschen.Name = "CmdAlleLoeschen";
    CmdAlleLoeschen.Size = new Size(114, 33);
    CmdAlleLoeschen.TabIndex = 4;
    CmdAlleLoeschen.Text = "Alle löschen";
    CmdAlleLoeschen.Click += CmdAlleLoeschen_Click;
    // 
    // LstArtikel
    // 
    LstArtikel.Location = new Point(14, 113);
    LstArtikel.Margin = new Padding(3, 4, 3, 4);
    LstArtikel.Name = "LstArtikel";
    LstArtikel.Size = new Size(399, 204);
    LstArtikel.TabIndex = 5;
    // 
    // LblAnzahl
    // 
    LblAnzahl.AutoSize = true;
    LblAnzahl.Location = new Point(14, 344);
    LblAnzahl.Name = "LblAnzahl";
    LblAnzahl.Size = new Size(67, 20);
    LblAnzahl.TabIndex = 6;
    LblAnzahl.Text = "Artikel: 0";
    // 
    // EinkaufslisteForm
    // 
    AutoScaleDimensions = new SizeF(8F, 20F);
    AutoScaleMode = AutoScaleMode.Font;
    ClientSize = new Size(434, 387);
    Controls.Add(LblArtikel);
    Controls.Add(TxtArtikel);
    Controls.Add(CmdHinzufuegen);
    Controls.Add(CmdEntfernen);
    Controls.Add(CmdAlleLoeschen);
    Controls.Add(LstArtikel);
    Controls.Add(LblAnzahl);
    Margin = new Padding(3, 4, 3, 4);
    Name = "EinkaufslisteForm";
    Text = "Einkaufsliste – Auftrag 1";
    ResumeLayout(false);
    PerformLayout();
  }

  private Label LblArtikel;
  private TextBox TxtArtikel;
  private Button CmdHinzufuegen;
  private Button CmdEntfernen;
  private Button CmdAlleLoeschen;
  private ListBox LstArtikel;
  private Label LblAnzahl;
}
