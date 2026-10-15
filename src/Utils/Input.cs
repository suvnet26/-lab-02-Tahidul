namespace Utils;

public static class Input
{
    /// <summary>
    /// Reads a single digit from the console and returns it as an integer.
    /// Only accepts values between 0 and 9.
    /// </summary>
    public static int ReadSingleDigit(string prompt)
    {
        Console.Write(prompt);

        while (true)
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            if (char.IsDigit(keyInfo.KeyChar))
            {
                int value = int.Parse(keyInfo.KeyChar.ToString());
                Console.WriteLine(value);
                return value;
            }
        }
    }

    /// <summary>
    /// Reads a single letter or digit from the console.
    /// </summary>
    public static string ReadSingleLetterOrDigit(string prompt)
    {
        Console.Write(prompt);

        while (true)
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            if (char.IsLetterOrDigit(keyInfo.KeyChar))
            {
                Console.Write(keyInfo.KeyChar);
                Console.WriteLine();
                return keyInfo.KeyChar.ToString();
            }

            if (keyInfo.Key == ConsoleKey.Enter)
            {
                break;
            }
        }

        return string.Empty;
    }

    /// <summary>
    /// Tries to read an integer from the console and ensures it is within the specified range.
    /// </summary>
    public static bool TryReadInt(string prompt, out int value, int min = int.MinValue, int max = int.MaxValue)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (int.TryParse(input, out value) && value >= min && value <= max)
        {
            return true;
        }

        if (min != int.MinValue || max != int.MaxValue)
        {
            Console.WriteLine($"Värdet måste vara mellan {min} och {max}.");
        }
        else
        {
            Console.WriteLine("Ogiltigt heltal. Försök igen.");
        }

        value = default;
        return false;
    }

    /// <summary>
    /// Reads an integer from the console and ensures it is within the specified range.
    /// </summary>
    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            if (TryReadInt(prompt, out int value, min, max))
            {
                return value;
            }
        }
    }

    /// <summary>
    /// Tries to read a boolean value from the console using configurable yes/no input values.
    /// </summary>
    public static bool TryReadBool(string prompt, out bool value, string yes = "j", string no = "n")
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (string.Equals(input, yes, StringComparison.OrdinalIgnoreCase))
        {
            value = true;
            return true;
        }

        if (string.Equals(input, no, StringComparison.OrdinalIgnoreCase))
        {
            value = false;
            return true;
        }

        Console.WriteLine($"Svara med {yes} eller {no}.");
        value = default;
        return false;
    }

    /// <summary>
    /// Reads a boolean value from the console using configurable yes/no input values.
    /// </summary>
    public static bool ReadBool(string prompt, string yes = "j", string no = "n")
    {
        while (true)
        {
            if (TryReadBool(prompt, out bool value, yes, no))
            {
                return value;
            }
        }
    }
}