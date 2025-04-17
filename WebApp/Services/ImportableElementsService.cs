

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WebApp.Services
{
    public class ImportableElementsService
    {
        public List<ImportableElement> ExtractImportableElements(string filePath)
        {
            if (!IsValidFilePath(filePath))
            {
                throw new ArgumentException("Invalid file path", nameof(filePath));
            }

            try
            {
                string fileContent = File.ReadAllText(filePath);
                string[] lines = fileContent.Split(new[] { Environment.NewLine }, StringSplitOptions.None);

                List<ImportableElement> importableElements = new List<ImportableElement>();

                foreach (string line in lines)
                {
                    if (line.StartsWith("import") || line.StartsWith("using"))
                    {
                        ImportableElement element = ParseImportableElement(line.Trim());
                        if (element != null)
                        {
                            importableElements.Add(element);
                        }
                    }
                }

                return importableElements;
            }
            catch (Exception ex)
            {
                throw new IOException("Failed to read file content", ex);
            }
        }

        private bool IsValidFilePath(string filePath)
        {
            return !string.IsNullOrWhiteSpace(filePath) && filePath.IndexOfAny(Path.GetInvalidPathChars()) == -1;
        }

        private ImportableElement ParseImportableElement(string line)
        {
            string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                return null;
            }

            string elementType = parts[0].Trim();
            string elementName = parts[1].Trim();

            return new ImportableElement(elementType, elementName);
        }
    }

    public class ImportableElement
    {
        public string ElementType { get; set; }
        public string ElementName { get; set; }

        public ImportableElement(string elementType, string elementName)
        {
            ElementType = elementType;
            ElementName = elementName;
        }
    }
}