using System.Text;
using System.Text.RegularExpressions;
using CommandLine;
using SixLabors.ImageSharp;

public class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        var LogoArt = @"

      ██████   █████   █    ██ ▓█████ ▓█████ ▒███████▒ ██▓    ▄████▄   ██▓     ██▓
    ▒██    ▒ ▒██▓  ██▒ ██  ▓██▒▓█   ▀ ▓█   ▀ ▒ ▒ ▒ ▄▀░▓██▒   ▒██▀ ▀█  ▓██▒    ▓██▒
    ░ ▓██▄   ▒██▒  ██░▓██  ▒██░▒███   ▒███   ░ ▒ ▄▀▒░ ▒██▒   ▒▓█    ▄ ▒██░    ▒██▒
      ▒   ██▒░██  █▀ ░▓▓█  ░██░▒▓█  ▄ ▒▓█  ▄   ▄▀▒   ░░██░   ▒▓▓▄ ▄██▒▒██░    ░██░
    ▒██████▒▒░▒███▒█▄ ▒▒█████▓ ░▒████▒░▒████▒▒███████▒░██░   ▒ ▓███▀ ░░██████▒░██░
    ▒ ▒▓▒ ▒ ░░░ ▒▒░ ▒ ░▒▓▒ ▒ ▒ ░░ ▒░ ░░░ ▒░ ░░▒▒ ▓░▒░▒░▓     ░ ░▒ ▒  ░░ ▒░▓  ░░▓  
    ░ ░▒  ░ ░ ░ ▒░  ░ ░░▒░ ░ ░  ░ ░  ░ ░ ░  ░░░▒ ▒ ░ ▒ ▒ ░     ░  ▒   ░ ░ ▒  ░ ▒ ░
    ░  ░  ░     ░   ░  ░░░ ░ ░    ░      ░   ░ ░ ░ ░ ░ ▒ ░   ░          ░ ░    ▒ ░
          ░      ░       ░        ░  ░   ░  ░  ░ ░     ░     ░ ░          ░  ░ ░  
                                             ░               ░                    ";
        Console.WriteLine(LogoArt);
        Console.WriteLine(@"                            juicy image packing warez");
        Console.WriteLine("");
        Console.WriteLine(@"    squeezi-cli, © 2025 VOIDWARE Prohibited, Uriel Ballinas. Licensed under MIT");
        Console.WriteLine(@"                              voidwarex.com/squeezi");
        Console.WriteLine("");
        Parser.Default.ParseArguments<Options>(args)
            .WithParsed(options => Run(options))
            .WithNotParsed(errors => HandleErrors(errors));
    }

    private static void Run(Options options)
    {
        var packer = new ImagePackerService(options.NormalMode);

        if (!string.IsNullOrEmpty(options.DirectoryPath))
        {
            BatchProcess(options, packer);
        }
        else
        {
            SingleProcess(options, packer);
        }
    }

    private static void SingleProcess(Options options, ImagePackerService packer)
    {
        var SingleFileModeArt = @"
╭────────────────────────╮
│    Single File Mode    │
╰────────────────────────╯";
        Console.WriteLine(SingleFileModeArt);
        if (string.IsNullOrEmpty(options.RedChannelFile) || string.IsNullOrEmpty(options.GreenChannelFile) || string.IsNullOrEmpty(options.OutputFileName))
        {
            Console.WriteLine("In single file mode, red, green, blue, alpha and output filename are required.");
            return;
        }
        
        using var packedImage = packer.Pack(options.RedChannelFile, options.GreenChannelFile, options.BlueChannelFile, options.AlphaChannelFile);
        
        var outputFilePath = BuildOutputFilePath(options.OutputFileName, options);
        packedImage.SaveAsTga(outputFilePath);
        Console.WriteLine($"Saved single file output to: {outputFilePath}");
    }

    private static void BatchProcess(Options options, ImagePackerService packer)
    {
        if (string.IsNullOrEmpty(options.DirectoryPath) || string.IsNullOrEmpty(options.RegexPattern))
        {
            Console.WriteLine("In batch mode, directory and regex pattern are required.");
            return;
        }

        var files = Directory.GetFiles(options.DirectoryPath, "*", SearchOption.AllDirectories)
            .Where(f => Regex.IsMatch(Path.GetFileName(f), options.RegexPattern))
            .ToList();
        
        var filesToProcess = new Dictionary<string, (string, string, string, string)>();

        foreach (var file in files)
        {
            var baseName = Regex.Replace(Path.GetFileName(file), options.RegexPattern, string.Empty);
            if (!filesToProcess.ContainsKey(baseName))
            {
                filesToProcess[baseName] = (null, null, null, null);
            }

            if (!string.IsNullOrEmpty(options.RedChannelPattern) && Regex.IsMatch(Path.GetFileName(file), options.RedChannelPattern))
            {
                filesToProcess[baseName] = (file, filesToProcess[baseName].Item2, filesToProcess[baseName].Item3, filesToProcess[baseName].Item4);
            }
            if (!string.IsNullOrEmpty(options.GreenChannelPattern) && Regex.IsMatch(Path.GetFileName(file), options.GreenChannelPattern))
            {
                filesToProcess[baseName] = (filesToProcess[baseName].Item1, file, filesToProcess[baseName].Item3, filesToProcess[baseName].Item4);
            }
            if (!string.IsNullOrEmpty(options.BlueChannelPattern) && Regex.IsMatch(Path.GetFileName(file), options.BlueChannelPattern))
            {
                filesToProcess[baseName] = (filesToProcess[baseName].Item1, filesToProcess[baseName].Item2, file, filesToProcess[baseName].Item4);
            }
            if (!string.IsNullOrEmpty(options.AlphaChannelPattern) && Regex.IsMatch(Path.GetFileName(file), options.AlphaChannelPattern))
            {
                filesToProcess[baseName] = (filesToProcess[baseName].Item1, filesToProcess[baseName].Item2, filesToProcess[baseName].Item3, file);
            }
        }
        
        int sequenceNumber = 1;
        foreach (var (baseName, filesTuple) in filesToProcess)
        {
            using var packedImage = packer.Pack(filesTuple.Item1, filesTuple.Item2, filesTuple.Item3, filesTuple.Item4);
            
            var outputFileName = baseName;
            var outputFilePath = BuildOutputFilePath(outputFileName, options, sequenceNumber++);
            packedImage.SaveAsTga(outputFilePath);
            Console.WriteLine($"Saved batch output for '{baseName}' to: {outputFilePath}");
        }
    }

    private static string BuildOutputFilePath(string baseName, Options options, int? sequence = null)
    {
        var outputFileName = baseName;

        if (!string.IsNullOrEmpty(options.Suffix))
        {
            outputFileName += options.Suffix;
        }

        if (options.TimestampOutput)
        {
            outputFileName += $"_{DateTime.Now:yyyyMMddHHmmss}";
        }

        if (options.SequentialNumber && sequence.HasValue)
        {
            outputFileName += $"_{sequence.Value.ToString($"D{options.LeadingZeros}")}";
        }

        return Path.Combine(Directory.GetCurrentDirectory(), $"{outputFileName}.tga");
    }

    private static void HandleErrors(IEnumerable<Error> errors)
    {
        Console.WriteLine("Command line parsing errors occurred.");
    }
}
