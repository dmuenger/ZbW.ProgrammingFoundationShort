namespace ZbW.ProgrammingFoundationShort.Lessons.Module01.Auftrag1_Taschenrechner;

public static class Taschenrechner
{
  public static void Start()
  {
    Console.WriteLine("Mein Taschenrechner");

    while (true)
    {
      Console.WriteLine();
      Console.Write("Erste Zahl (oder 'ende' zum Beenden): ");
      string input = (Console.ReadLine() ?? "ende").Trim();

      if (input.ToLower() == "ende")
      {
        break;
      }

      bool firstInputValid = double.TryParse(input, out double number1);

      if (firstInputValid == false)
      {
        Console.WriteLine("Die erste Eingabe ist keine gültige Zahl.");
        continue;
      }

      Console.Write("Gib die zweite Zahl ein: ");
      bool secondInputValid = double.TryParse(Console.ReadLine(), out double number2);

      if (secondInputValid == false)
      {
        Console.WriteLine("Die zweite Eingabe ist keine gültige Zahl.");
        continue;
      }

      Console.Write("Wähle ein Rechenzeichen (+, -, *, /): ");
      string operation = (Console.ReadLine() ?? "").Trim();

      double result;

      if (operation == "+")
      {
        result = number1 + number2;
      }
      else if (operation == "-")
      {
        result = number1 - number2;
      }
      else if (operation == "*")
      {
        result = number1 * number2;
      }
      else if (operation == "/")
      {
        if (number2 == 0)
        {
          Console.WriteLine("Durch null kann nicht geteilt werden.");
          continue;
        }

        result = number1 / number2;
      }
      else
      {
        Console.WriteLine("Dieses Rechenzeichen ist nicht gültig.");
        continue;
      }

      Console.WriteLine($"{number1} {operation} {number2} = {result:F2}");
    }

    Console.WriteLine("Taschenrechner beendet.");
  }
}
