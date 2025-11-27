/*
  Projekt:      GhostInTheJPEG
  Datei:        Programm.cs
  Entwickler:   Sven Rommerskirch
*/

using System;

class Programm
{
    static void Main()
    {
        var stego = new StegoProcessor();
        bool running = true;

        Console.WriteLine("Welcome to GhostInTheJPEG!");

        while (running)
        {
            Console.WriteLine("\nPlease choose an option:");
            Console.WriteLine("1 - Hide a message in an image");
            Console.WriteLine("2 - Extract a message from an image");
            Console.WriteLine("0 - Exit");
            Console.Write("Choice: ");
            
            var input = Console.ReadLine()!;
            switch (input)
            {
                case "1":
                    Console.Write("Path to image: ");
                    var imagePath = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(imagePath) || !System.IO.File.Exists(imagePath))
                    {
                        Console.WriteLine("Image file does not exist. Please try again.");
                        continue;
                    }

                    Console.Write("Message to hide: ");
                    var message = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(message))
                    {
                        Console.WriteLine("Message cannot be empty. Please try again.");
                        continue;
                    }

                    Console.Write("Output image path: ");
                    var outputPath = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(outputPath))
                    {
                        Console.WriteLine("Output path cannot be empty. Please try again.");
                        continue;
                    }

                    // Wenn keine Dateiendung angegeben, nur Ordner
                    var directory = outputPath;
                    if (System.IO.Path.GetDirectoryName(directory) == string.Empty)
                    {
                        directory = System.IO.Path.GetDirectoryName(outputPath)!;
                    }

                    // Standard-Dateiname erzeugen
                    if (string.IsNullOrWhiteSpace(System.IO.Path.GetFileName(outputPath)) || string.IsNullOrWhiteSpace(System.IO.Path.GetExtension(outputPath)))
                    {
                        string baseName = "stego_image";
                        string ext = ".png";
                        int counter = 1;
                        string finalPath;

                        do
                        {
                            finalPath = System.IO.Path.Combine(directory, $"{baseName}_{counter}{ext}");
                            counter++;
                        } 
                        
                        while (System.IO.File.Exists(finalPath));
                        outputPath = finalPath;
                    }



                    stego.HideMessage(imagePath, message, outputPath);
                    Console.WriteLine($"Output will be saved as: {outputPath}");
                    break;

                case "2":
                    Console.Write("Path to image: ");
                    var extractPath = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(extractPath) || !System.IO.File.Exists(extractPath))
                    {
                        Console.WriteLine("Image file does not exist or path is empty. Please try again.");
                        continue;
                    }

                    var hiddenMessage = stego.ExtractMessage(extractPath);
                    Console.WriteLine($"Extracted message: {hiddenMessage}");
                    break;

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again ;)");
                    break;
            }
        }
        Console.WriteLine("Exiting GhostInTheJPEG. Goodbye!");
    }
}




