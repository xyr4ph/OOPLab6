using System.IO;
using System.Reflection;

namespace OOPLab6.Plugins
{
    /// <summary>
    /// Loads plugins from a designated directory at runtime.
    /// Supports both native IPlugin and foreign IForeignPlugin via the Adapter pattern.
    /// </summary>
    public class PluginLoader
    {
        /// <summary>
        /// Scans the given directory for DLLs and instantiates all compatible plugin implementations.
        /// </summary>
        public static List<IPlugin> LoadFromDirectory(string path)
        {
            var plugins = new List<IPlugin>();
            if (!Directory.Exists(path))
                return plugins;

            AppDomain.CurrentDomain.AssemblyResolve += (sender, args) =>
            {
                var alreadyLoaded = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.FullName == args.Name);
                if (alreadyLoaded != null) return alreadyLoaded;

                var simpleName = new AssemblyName(args.Name).Name;
                var candidate = Directory.GetFiles(path, simpleName + ".dll").FirstOrDefault();
                return candidate != null ? Assembly.LoadFrom(candidate) : null;
            };

            foreach (var dllPath in Directory.GetFiles(path, "*.dll"))
            {
                try
                {
                    var asm = Assembly.LoadFrom(dllPath);

                    // Native plugins
                    var pluginTypes = asm.GetTypes()
                        .Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
                    foreach (var type in pluginTypes)
                        if (Activator.CreateInstance(type) is IPlugin plugin)
                            plugins.Add(plugin);

                    // Foreign plugins — wrap with Adapter
                    var foreignTypes = asm.GetTypes()
                        .Where(t => typeof(IForeignPlugin).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
                    foreach (var type in foreignTypes)
                        if (Activator.CreateInstance(type) is IForeignPlugin foreign)
                            plugins.Add(new ForeignPluginAdapter(foreign));
                }
                catch { }
            }

            return plugins;
        }
    }
}