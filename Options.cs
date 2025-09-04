using CommandLine;

public class Options
{
    // Single file mode options
    [Option('r', "red", HelpText = "Path to the greyscale PNG for the Red channel. Required for single file mode.", SetName = "single")]
    public string RedChannelFile { get; set; }

    [Option('g', "green", HelpText = "Path to the greyscale PNG for the Green channel. Required for single file mode.", SetName = "single")]
    public string GreenChannelFile { get; set; }

    [Option('b', "blue", HelpText = "Path to the greyscale PNG for the Blue channel. Optional for single file mode.", SetName = "single")]
    public string BlueChannelFile { get; set; }

    [Option('a', "alpha", HelpText = "Path to the greyscale PNG for the Alpha channel. Optional for single file mode.", SetName = "single")]
    public string AlphaChannelFile { get; set; }

    [Option('o', "output", HelpText = "Output filename (without extension).", SetName = "single")]
    public string OutputFileName { get; set; }
    
    // Batch mode options
    [Option('d', "directory", HelpText = "Root directory for batch processing. Required for batch mode.", SetName = "batch")]
    public string DirectoryPath { get; set; }

    [Option('p', "pattern", HelpText = "Regex search pattern for files. Required for batch mode.", SetName = "batch")]
    public string RegexPattern { get; set; }

    // Common options
    [Option("normal", HelpText = "Normal map mode. The R and G channels are packed with the Normal Map texture. B and A use their respective textures.", Default = false)]
    public bool NormalMode { get; set; }

    [Option("red-pattern", HelpText = "Regex pattern for the Red channel in batch mode.")]
    public string RedChannelPattern { get; set; }

    [Option("green-pattern", HelpText = "Regex pattern for the Green channel in batch mode.")]
    public string GreenChannelPattern { get; set; }

    [Option("blue-pattern", HelpText = "Regex pattern for the Blue channel in batch mode.")]
    public string BlueChannelPattern { get; set; }

    [Option("alpha-pattern", HelpText = "Regex pattern for the Alpha channel in batch mode.")]
    public string AlphaChannelPattern { get; set; }

    [Option("suffix", HelpText = "Appends a suffix to the output filename.")]
    public string Suffix { get; set; }

    [Option("timestamp", HelpText = "Appends a timestamp to the output filename.", Default = false)]
    public bool TimestampOutput { get; set; }

    [Option("sequence", HelpText = "Appends a sequential number to the output filename.", Default = false)]
    public bool SequentialNumber { get; set; }

    [Option("zeros", HelpText = "Number of leading zeros for the sequential number.", Default = 4)]
    public int LeadingZeros { get; set; }
}
