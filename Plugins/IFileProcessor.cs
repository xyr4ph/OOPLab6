using System.Collections.Generic;

namespace OOPLab6.Plugins
{
    /// <summary>
    /// Interface for file processing plugins (compression, encryption, transformation).
    /// </summary>
    public interface IFileProcessor
    {
        /// <summary>
        /// Processor name displayed in UI.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// File extension filter for save/load dialogs, e.g. ".zip", ".gz".
        /// </summary>
        string FileExtension { get; }

        /// <summary>
        /// Description shown in settings window.
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Transform data before writing to disk (e.g. compress).
        /// </summary>
        byte[] ProcessBeforeSave(byte[] data, Dictionary<string, object> parameters);

        /// <summary>
        /// Reverse-transform data after reading from disk (e.g. decompress).
        /// </summary>
        byte[] ProcessAfterLoad(byte[] data, Dictionary<string, object> parameters);

        /// <summary>
        /// Returns default parameter set for this processor.
        /// </summary>
        Dictionary<string, object> GetDefaultParameters();

        /// <summary>
        /// Validates and clamps parameter values.
        /// </summary>
        void ValidateParameters(Dictionary<string, object> parameters);
    }
}