using DocuStat.Model;

namespace DocuStat;

internal class Program
{
    static int Main(string[] args)
    {
        string path;
        
        // beolvasas
        do
        {
            Console.WriteLine("Please enter a valid text file path:");
            path = Console.ReadLine();
        } while (System.IO.Path.GetExtension(path) != ".txt");

        System.IO.File.Exists(path);

        DocuStat.Model.DocumentStatistics stat = new Model.DocumentStatistics(path);

        try
        {
            stat.Load();
        }
        catch (System.IO.IOException ex)
        {
            Console.WriteLine("File not found");
            Console.WriteLine(ex.Message);

            return -1;
        }
        // beolvasas VEGE
        
        // parameterek
        Console.WriteLine();
        Console.WriteLine("Parameters for counting: ");

        int minLength = ReadPositive("Minimum word length: ");
        int minOccurence = ReadPositive("Minimum word occurence: ");
        
        Console.WriteLine();
        Console.WriteLine("Ignored words (separated by commas: ");

        var ignoredWords = new List<string>();
        bool success = false;

        // ignrolt szavak kiszurese
        do
        {
            try
            {
                string line = Console.ReadLine() ?? string.Empty; // ha nullt kap, akkor a masikat valasztja
                ignoredWords = line.Split(',').Select(s => s.Trim().ToLower()).ToList();
                success = true;
            }
            catch (Exception)
            {
                Console.WriteLine("Incorrect format, try again");
            }
            
        } while (!success);
        
        // vegso lista es kiiras
        var pairs = stat.DistinctWordCount.Where(x => x.Key.Length > minLength)
                                                                            .Where(x => x.Value > minOccurence)
                                                                            .Where(x => !ignoredWords.Contains(x.Key))
                                                                            .OrderByDescending(x => x.Value);

        // statisztikak kiirasa
        Console.WriteLine();
        Console.WriteLine($"Character count: {stat.CharacterCount}");
        Console.WriteLine($"Non-whitespace character count: {stat.NonWhiteSpaceCharacterCount}");
        Console.WriteLine();
        
        foreach (var pair in pairs)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }
        
        return 0;
    }

    // safe read method
    static int ReadPositive(string message)
    {
        int number;
        bool success;

        do
        {
            Console.WriteLine(message);
            success = int.TryParse(Console.ReadLine(), out number) & number > 0;
        } while (!success);
        
        return number;
    }
}