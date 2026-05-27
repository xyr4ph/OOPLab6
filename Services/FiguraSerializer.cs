using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using OOPLab6.Models;

namespace OOPLab6.Services
{
    /// <summary>
    /// Handles XML serialization and deserialization of figure lists using DataContractSerializer.
    /// </summary>
    public class FiguraSerializer
    {
        private readonly DataContractSerializer _serializer;

        public FiguraSerializer()
        {
            // Automatically discover all concrete Figura types from loaded assemblies.
            var knownTypes = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t => typeof(Figura).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface)
                .ToList();

            _serializer = new DataContractSerializer(typeof(List<Figura>), knownTypes);
        }

        /// <summary>
        /// Serializes the figure list to a UTF-8 XML byte array.
        /// </summary>
        public byte[] Serialize(IEnumerable<Figura> figures)
        {
            using var stream = new MemoryStream();
            _serializer.WriteObject(stream, figures.ToList());
            return stream.ToArray();
        }

        /// <summary>
        /// Deserializes a UTF-8 XML byte array back to a figure list.
        /// </summary>
        public List<Figura>? Deserialize(byte[] data)
        {
            using var stream = new MemoryStream(data);
            return _serializer.ReadObject(stream) as List<Figura>;
        }
    }
}