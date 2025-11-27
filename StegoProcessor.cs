/*
  Projekt:      GhostInTheJPEG
  Datei:        StegoProcessor.cs
  Entwickler:   Sven Rommerskirch
*/

using System;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

public class StegoProcessor
{
    /// <summary>
    /// Versteckt eine Nachricht in einem Bild, in dem das LSB (Least Significant Bit) der Pixel modifiziert wird.
    /// </summary>
    /// <param name="imagePath">Pfad zum Eingabebild.</param>
    /// <param name="message">Die zu versteckende Nachricht.</param>
    /// <param name="outputPath">Pfad zum Ausgabebild.</param>
    
    public void HideMessage(string imagePath, string message, string outputPath)
    {
        using var image = Image.Load<Rgba32>(imagePath);

        // Nachricht in Bits umwandeln
        var messageBytes = System.Text.Encoding.UTF8.GetBytes(message + "\0");
        int bitIndex = 0;
        int totalBits = messageBytes.Length * 8;

        StegoLog.Info($"Verstecke Nachricht mit {messageBytes.Length} Bytes ({totalBits} Bits).");

        image.ProcessPixelRows(accessor =>
        {
            for (int y = 0; y < accessor.Height; y++)
            {
                Span<Rgba32> row = accessor.GetRowSpan(y);
                for (int x = 0; x < row.Length; x++)
                {
                    if (bitIndex >= totalBits)
                        break;

                    ref Rgba32 pixel = ref row[x];

                    // Rot-Kanal
                    int bitR = GetBit(messageBytes, bitIndex);
                    pixel.R = SetLSBWithLog(pixel.R, bitR, x, y, 'R');
                    bitIndex++;

                    // Grün-Kanal
                    if (bitIndex < totalBits)
                    {
                        int bitG = GetBit(messageBytes, bitIndex);
                        pixel.G = SetLSBWithLog(pixel.G, bitG, x, y, 'G');
                        bitIndex++;
                    }

                    // Blau-Kanal
                    if (bitIndex < totalBits)
                    {
                        int bitB = GetBit(messageBytes, bitIndex);
                        pixel.B = SetLSBWithLog(pixel.B, bitB, x, y, 'B');
                        bitIndex++;
                    }
                }

                if (bitIndex >= totalBits)
                    break;
            }
        });

        image.Save(outputPath);
        StegoLog.Info($"Speichere Bild unter: {outputPath}");
    }

    /// <summary>
    /// Extrahiert eine versteckte Nachricht aus einem Bild
    /// </summary>
    /// <param name="imagePath">Pfad zum Bild</param>
    /// <returns>Die extrahierte Nachricht</returns>
    
    public string ExtractMessage(string imagePath)
    {
        using var image = Image.Load<Rgba32>(imagePath);

        var messageBytes = new List<byte>();
        byte currentByte = 0;
        int bitCount = 0;
        bool stop = false;

        image.ProcessPixelRows(accessor =>
        {
            for (int y = 0; y < accessor.Height && !stop; y++)
            {
                Span<Rgba32> row = accessor.GetRowSpan(y);
                for (int x = 0; x < row.Length && !stop; x++)
                {
                    ref Rgba32 pixel = ref row[x];

                    currentByte = (byte)((currentByte << 1) | GetLSB(pixel.R));
                    bitCount = CheckAddByte(currentByte, bitCount, messageBytes, ref stop);
                    if (stop) break;

                    currentByte = (byte)((currentByte << 1) | GetLSB(pixel.G));
                    bitCount = CheckAddByte(currentByte, bitCount, messageBytes, ref stop);
                    if (stop) break;

                    currentByte = (byte)((currentByte << 1) | GetLSB(pixel.B));
                    bitCount = CheckAddByte(currentByte, bitCount, messageBytes, ref stop);
                }
            }
        });

        return System.Text.Encoding.UTF8.GetString(messageBytes.ToArray());
    }

    private int CheckAddByte(byte currentByte, int bitCount, List<byte> messageBytes, ref bool stop)
    {
        bitCount++;
        if (bitCount == 8)
        {
            messageBytes.Add(currentByte);
            if (currentByte == 0)
            {
                stop = true; // Null-Terminator erreicht
            }
            currentByte = 0;
            bitCount = 0;
        }
        return bitCount;
    }

    /// <summary>
    /// i-te Bit aus einem Byte-Array
    /// </summary>
    private int GetBit(byte[] data, int bitIndex)
    {
        int byteIndex = bitIndex / 8;
        int offset = 7 - (bitIndex % 8);
        return (data[byteIndex] >> offset) & 1;
    }

    /// <summary>
    /// Liest LSB eines Bytes
    /// </summary>
    private byte SetLSB(byte value, int bit)
    {
        return (byte)((value & 0xFE) | (bit & 1));
    }

    /// <summary>
    /// Holt LSB eines Bytes
    /// </summary>
    private int GetLSB(byte value)
    {
        return value & 1;
    }

    private byte SetLSBWithLog(byte value, int bit, int x, int y, char channel)
    {
        byte original = value;
        byte modified = (byte)((value & 0xFE) | (bit & 1));

        StegoLog.WriteBit(x, y, channel, original, bit, modified);
        return modified;
    }
}