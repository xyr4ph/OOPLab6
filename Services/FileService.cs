using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OOPLab6.Models;
using OOPLab6.Plugins;

namespace OOPLab6.Services
{
    /// <summary>
    /// High-level service for saving and loading figure lists using a selected file processor.
    /// </summary>
    public class FileService
    {
        private readonly FiguraSerializer _serializer = new();
        private readonly List<IFileProcessor> _processors;

        public FileService(IEnumerable<IFileProcessor> processors)
        {
            _processors = processors.ToList();
        }

        public IReadOnlyList<IFileProcessor> Processors => _processors;

        /// <summary>
        /// Saves figures to the specified file using the given processor.
        /// </summary>
        public void Save(string filePath, IEnumerable<Figura> figures, IFileProcessor processor, Dictionary<string, object> parameters)
        {
            byte[] xmlData = _serializer.Serialize(figures);
            byte[] processedData = processor.ProcessBeforeSave(xmlData, parameters);
            File.WriteAllBytes(filePath, processedData);
        }

        /// <summary>
        /// Loads figures from the specified file using the given processor.
        /// </summary>
        public List<Figura> Load(string filePath, IFileProcessor processor, Dictionary<string, object> parameters)
        {
            byte[] rawData = File.ReadAllBytes(filePath);
            byte[] xmlData = processor.ProcessAfterLoad(rawData, parameters);
            return _serializer.Deserialize(xmlData);
        }
    }
}