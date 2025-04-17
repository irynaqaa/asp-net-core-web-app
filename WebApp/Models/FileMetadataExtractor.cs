

```csharp
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;

public class FileMetadataExtractor
{
    private readonly ILogger<FileMetadataExtractor> _logger;

    public FileMetadataExtractor(ILogger<FileMetadataExtractor> logger)
    {
        _logger = logger;
    }

    public FileMetadata ExtractMetadata(string filePath)
    {
        if (string.IsNullOrEmpty(filePath))
        {
            _logger.LogError("File path is null or empty.");
            throw new ArgumentException("File path is null or empty.", nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            _logger.LogError("File does not exist.");
            throw new FileNotFoundException("File does not exist.", filePath);
        }

        FileMetadata metadata = new FileMetadata();

        try
        {
            string fileContent = File.ReadAllText(filePath);

            metadata.FileType = GetFileType(filePath);
            metadata.Language = GetLanguage(fileContent);
            metadata.ImportableElements = GetImportableElements(fileContent);
        }
        catch (IOException ex)
        {
            _logger.LogError(ex, "Error reading file.");
            throw;
        }
        catch (OutOfMemoryException ex)
        {
            _logger.LogError(ex, "File content is too large to fit into memory.");
            throw;
        }

        return metadata;
    }

    private string GetFileType(string filePath)
    {
        string pattern = @"\.(?<extension>\w+)$";
        Match match = Regex.Match(filePath, pattern);
        return match.Success ? match.Groups["extension"].Value : "Unknown";
    }

    private string GetLanguage(string fileContent)
    {
        string[] languages = { "java", "python", "csharp" };
        string[] keywords = { "public class", "def", "using" };

        for (int i = 0; i < languages.Length; i++)
        {
            if (Regex.IsMatch(fileContent, keywords[i]))
            {
                return languages[i];
            }
        }

        return "Unknown";
    }

    private List<string> GetImportableElements(string fileContent)
    {
        string pattern = @"import\s+[\w\.]+";
        MatchCollection matches = Regex.Matches(fileContent, pattern);
        List<string> importableElements = new List<string>();

        foreach (Match match in matches)
        {
            importableElements.Add(match.Value);
        }

        return importableElements;
    }
}

public class FileMetadata
{
    public string FileType { get; set; }
    public string Language { get; set; }
    public List<string> ImportableElements { get; set; }
}
```