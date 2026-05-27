using System.Collections.Generic;

namespace OOPLab6.Plugins
{
    /// <summary>
    /// Simulated foreign plugin interface. Mimics a third-party API with incompatible method names and types.
    /// </summary>
    public interface IForeignPlugin
    {
        /// <summary>
        /// Returns the plugin display name.
        /// </summary>
        string GetPluginName();

        /// <summary>
        /// Returns a list of foreign shape factories as opaque objects.
        /// </summary>
        List<object> GetShapeProviders();

        /// <summary>
        /// Returns a dictionary mapping shape type names to foreign renderer objects.
        /// </summary>
        Dictionary<string, object> GetRenderMappings();
    }
}