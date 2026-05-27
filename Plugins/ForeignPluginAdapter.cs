using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using OOPLab6.Factories;
using OOPLab6.Models;
using OOPLab6.Renderers;

namespace OOPLab6.Plugins
{
    /// <summary>
    /// Adapter that converts a foreign plugin (IForeignPlugin) into the native IPlugin interface.
    /// Translates incompatible method names, return types and object structures.
    /// </summary>
    public class ForeignPluginAdapter : IPlugin
    {
        private readonly IForeignPlugin _foreign;

        public ForeignPluginAdapter(IForeignPlugin foreign)
        {
            _foreign = foreign ?? throw new ArgumentNullException(nameof(foreign));
        }

        public string Name => _foreign.GetPluginName();

        public IEnumerable<IFiguraFactory> Factories
        {
            get
            {
                var providers = _foreign.GetShapeProviders();
                foreach (var provider in providers)
                {
                    if (provider != null)
                        yield return new ForeignFactoryAdapter(provider);
                }
            }
        }

        public IEnumerable<(Type FiguraType, IFiguraRenderer Renderer)> Renderers
        {
            get
            {
                var mappings = _foreign.GetRenderMappings();
                foreach (var kvp in mappings)
                {
                    var figType = ResolveType(kvp.Key);
                    if (figType != null && kvp.Value != null)
                        yield return (figType, new ForeignRendererAdapter(kvp.Value));
                }
            }
        }

        public IEnumerable<IFileProcessor> FileProcessors => Enumerable.Empty<IFileProcessor>();

        /// <summary>
        /// Attempts to resolve a figure type from its full or short name across all loaded assemblies.
        /// </summary>
        private static Type? ResolveType(string name)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                var t = asm.GetType(name, throwOnError: false);
                if (t != null) return t;
            }
            return Type.GetType(name, throwOnError: false);
        }
    }

    /// <summary>
    /// Adapts a foreign shape factory object to the native IFiguraFactory interface via reflection.
    /// </summary>
    public class ForeignFactoryAdapter : IFiguraFactory
    {
        private readonly object _foreignFactory;
        private readonly MethodInfo? _createMethod;

        public ForeignFactoryAdapter(object foreignFactory)
        {
            _foreignFactory = foreignFactory;
            _createMethod = foreignFactory.GetType().GetMethod("Create")
                ?? foreignFactory.GetType().GetMethod("Build")
                ?? foreignFactory.GetType().GetMethods().FirstOrDefault(m => m.ReturnType.IsAssignableTo(typeof(Figura)));
        }

        public string Nazvanie
        {
            get
            {
                var prop = _foreignFactory.GetType().GetProperty("Name")
                    ?? _foreignFactory.GetType().GetProperty("Nazvanie");
                return prop?.GetValue(_foreignFactory)?.ToString() ?? "Foreign Shape";
            }
        }

        public string Ikona
        {
            get
            {
                var prop = _foreignFactory.GetType().GetProperty("Icon")
                    ?? _foreignFactory.GetType().GetProperty("Ikona");
                return prop?.GetValue(_foreignFactory)?.ToString() ?? "?";
            }
        }

        public Figura Sozdat(Point p1, Point p2, Brush tsvet, Brush zalivka, double tolshchina)
        {
            if (_createMethod == null)
                throw new InvalidOperationException("No suitable creation method found on foreign factory.");

            var parameters = _createMethod.GetParameters();
            object?[] args;

            if (parameters.Length == 5)
            {
                args = new object[] { p1, p2, tsvet, zalivka, tolshchina };
            }
            else if (parameters.Length == 2)
            {
                args = new object[] { p1, p2 };
            }
            else
            {
                args = new object[parameters.Length];
                for (int i = 0; i < parameters.Length; i++)
                {
                    var pt = parameters[i];
                    if (pt.ParameterType == typeof(Point)) args[i] = p1;
                    else if (pt.ParameterType == typeof(Brush)) args[i] = tsvet;
                    else if (pt.ParameterType == typeof(double)) args[i] = tolshchina;
                    else args[i] = null!;
                }
            }

            var result = _createMethod.Invoke(_foreignFactory, args);
            if (result is Figura fig)
            {
                fig.Tsvet = tsvet;
                fig.TolshchinaLinii = tolshchina;
                if (fig is FiguraZamknutaya fz) fz.TsvetZalivki = zalivka;
                return fig;
            }

            throw new InvalidCastException("Foreign factory did not return a Figura-derived object.");
        }
    }

    /// <summary>
    /// Adapts a foreign renderer object to the native IFiguraRenderer interface via reflection.
    /// </summary>
    public class ForeignRendererAdapter : IFiguraRenderer
    {
        private readonly object _foreignRenderer;
        private readonly MethodInfo? _renderMethod;

        public ForeignRendererAdapter(object foreignRenderer)
        {
            _foreignRenderer = foreignRenderer;
            _renderMethod = foreignRenderer.GetType().GetMethod("Render")
                ?? foreignRenderer.GetType().GetMethod("Draw");
        }

        public UIElement Render(Figura figura, bool isPreview = false)
        {
            if (_renderMethod == null)
                throw new InvalidOperationException("No suitable render method found on foreign renderer.");

            var result = _renderMethod.Invoke(_foreignRenderer, new object[] { figura, isPreview });
            if (result is UIElement ui) return ui;

            throw new InvalidCastException("Foreign renderer did not return a UIElement.");
        }
    }
}