using OOPLab6.Factories;
using OOPLab6.Renderers;

namespace OOPLab6.Plugins
{
    /// <summary>
    /// Main plugin interface. Supports shape factories, renderers and file processors.
    /// </summary>
    public interface IPlugin
    {
        string Name { get; }

        IEnumerable<IFiguraFactory> Factories { get; }

        IEnumerable<(Type FiguraType, IFiguraRenderer Renderer)> Renderers { get; }

        /// <summary>
        /// Optional file processors provided by this plugin (compression, encryption, etc.).
        /// </summary>
        IEnumerable<IFileProcessor> FileProcessors { get; }
    }
}