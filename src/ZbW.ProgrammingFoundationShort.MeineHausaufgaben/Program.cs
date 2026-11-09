using ZbW.ProgrammingFoundationShort.MeineHausaufgaben.Module03.Aufgabe1_Multiplikationstabelle;
using ZbW.ProgrammingFoundationShort.MeineHausaufgaben.Module03.Aufgabe2_ZahlenRatespiel;
using ZbW.ProgrammingFoundationShort.MeineHausaufgaben.Module03.Aufgabe3_PasswortGenerator;
using ZbW.ProgrammingFoundationShort.MeineHausaufgaben.Module03.Aufgabe4_StatistikSimulator;

namespace ZbW.ProgrammingFoundationShort.MeineHausaufgaben;

internal static class Program
{
  [STAThread]
  private static void Main()
  {
    ApplicationConfiguration.Initialize();

    // Modul 03: Genau eine Application.Run-Zeile aktiv lassen.
    // Application.Run(new MultiplikationstabelleForm());
    // Application.Run(new ZahlenRatespielForm());
    // Application.Run(new PasswortGeneratorForm());
    // Application.Run(new StatistikSimulatorForm());
  }
}
