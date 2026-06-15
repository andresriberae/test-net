namespace FarmacorpPOS.Console.Helpers;

public static class InputHelper
{
    public static string ReadRequiredString(string message)
    {
        while (true)
        {
            System.Console.Write(message);

            var value = System.Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();

            System.Console.WriteLine("Valor requerido.");
        }
    }

    public static decimal ReadDecimal(string message)
    {
        while (true)
        {
            System.Console.Write(message);

            if (decimal.TryParse(
                System.Console.ReadLine(),
                out decimal value))
            {
                return value;
            }

            System.Console.WriteLine("Valor inválido.");
        }
    }

    public static int ReadInt(string message)
    {
        while (true)
        {
            System.Console.Write(message);

            if (int.TryParse(
                System.Console.ReadLine(),
                out int value))
            {
                return value;
            }

            System.Console.WriteLine("Valor inválido.");
        }
    }
}