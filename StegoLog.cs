/*
  Projekt:      GhostInTheJPEG
  Datei:        StegoLog.cs
  Entwickler:   Sven Rommerskirch
*/

public static class StegoLog
{
    private static void WriteColored(string label, ConsoleColor color, string message)
    {
        Console.ForegroundColor = color;
        Console.Write(label);
        Console.ResetColor();
        Console.WriteLine(message);
    }

    public static void WriteBit(int x, int y, char channel, byte original, int bit, byte modified)
    {
        // Farbe abhängig vom Kanal wählen
        ConsoleColor color = channel switch
        {
            'R' => ConsoleColor.Red,
            'G' => ConsoleColor.Green,
            'B' => ConsoleColor.Blue,
            _   => ConsoleColor.Gray
        };

        // Nur das Label einfärben
        Console.Write("[");
        Console.ForegroundColor = color;
        Console.Write("W");
        Console.ResetColor();
        Console.Write("RITE] ");

        // Fachliche Ausgabe in Standardfarbe
        Console.WriteLine(
            $"Pixel({x},{y}), Channel: {channel} | " +
            $"{FormatByte(original)} -> Bit {bit} -> {FormatByte(modified)}");

        // Nach B-Channel neuen Abschnitt erzeugen
        if (channel == 'B')
            Console.WriteLine();
    }

    public static void ReadBit(int x, int y, char channel, byte value, int bit)
    {
        WriteColored("[READ] ", ConsoleColor.Yellow,
        $"Pixel({x},{y}), Channel: {channel} | {FormatByte(value)} -> Bit {bit}");
    }

    public static void Info(string text)
    {
        WriteColored("[INFO] ", ConsoleColor.Cyan, text);
    }

    private static string FormatByte(byte b)
    {
        return $"0x{b:X2} ({Convert.ToString(b, 2).PadLeft(8,'0')})";
    }
}