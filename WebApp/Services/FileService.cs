

using System;
using System.IO;
using System.Text.RegularExpressions;

namespace WebApp.Services
{
    public class FileService
    {
        private readonly IFileReader _fileReader;
        private readonly ILanguageExtractor _languageExtractor;

        public FileService(IFileReader fileReader, ILanguageExtractor languageExtractor)
        {
            _fileReader = fileReader;
            _languageExtractor = languageExtractor;
        }

        public string GetFileLanguage(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentException("File path cannot be null or empty", nameof(filePath));
            }

            try
            {
                string fileContent = _fileReader.ReadFileContent(filePath);
                return _languageExtractor.ExtractLanguage(fileContent);
            }
            catch (FileNotFoundException ex)
            {
                throw new FileNotFoundException($"File not found: {filePath}", ex);
            }
        }
    }

    public interface IFileReader
    {
        string ReadFileContent(string filePath);
    }

    public class FileReader : IFileReader
    {
        public string ReadFileContent(string filePath)
        {
            return File.ReadAllText(filePath);
        }
    }

    public interface ILanguageExtractor
    {
        string ExtractLanguage(string fileContent);
    }

    public class LanguageExtractor : ILanguageExtractor
    {
        public string ExtractLanguage(string fileContent)
        {
            Match match = Regex.Match(fileContent, @"language:\s*(\w+)", RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value : null;
        }
    }
}