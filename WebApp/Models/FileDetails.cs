

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace WebApp.Models
{
    /// <summary>
    /// Represents the details of a file, including its type, language, and importable elements.
    /// </summary>
    [DataContract]
    public class FileDetails
    {
        /// <summary>
        /// Gets or sets the type of the file.
        /// </summary>
        [DataMember]
        public string FileType { get; set; }

        /// <summary>
        /// Gets or sets the language of the file.
        /// </summary>
        [DataMember]
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets the importable elements of the file.
        /// </summary>
        [DataMember]
        public List<string> ImportableElements { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="FileDetails"/> class.
        /// </summary>
        /// <param name="fileType">The type of the file.</param>
        /// <param name="language">The language of the file.</param>
        /// <param name="importableElements">The importable elements of the file.</param>
        public FileDetails(string fileType, string language, List<string> importableElements)
        {
            FileType = fileType;
            Language = language;
            ImportableElements = importableElements ?? new List<string>();
        }
    }
}