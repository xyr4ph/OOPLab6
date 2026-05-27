using OOPLab6.Models;

using System.Windows.Controls;

namespace OOPLab6.Renderers
{
    public class RendererRegistry
    {
        private readonly Dictionary<Type, IFiguraRenderer> _map = [];

        public RendererRegistry()
        {
            Register<Tochka>(new TochkaRenderer());
            Register<Liniya>(new LiniyaRenderer());
            Register<Otrezok>(new OtrezokRenderer());
            Register<Ellips>(new EllipsRenderer());
            Register<Krug>(new EllipsRenderer());
            Register<Pryamougolnik>(new MnogougolnikRenderer());
            Register<Treugolnik>(new MnogougolnikRenderer());
            Register<Romb>(new MnogougolnikRenderer());
        }

        public void Register<T>(IFiguraRenderer renderer) where T : Figura => _map[typeof(T)] = renderer;

        // Новый метод для динамической регистрации из плагинов
        public void Register(Type type, IFiguraRenderer renderer) => _map[type] = renderer;

        public IFiguraRenderer? GetRenderer(Figura figura)
        {
            Type? t = figura.GetType();
            while (t != null && t != typeof(object))
            {
                if (_map.TryGetValue(t, out var r)) return r;
                t = t.BaseType;
            }
            return null;
        }

        public void Render(Figura figura, Canvas canvas, bool isPreview = false)
        {
            var renderer = GetRenderer(figura);
            if (renderer == null) return;

            var element = renderer.Render(figura, isPreview);
            canvas.Children.Add(element);
        }

        public void RenderAll(IEnumerable<Figura> figury, Canvas canvas)
        {
            canvas.Children.Clear();
            foreach (var figura in figury)
                Render(figura, canvas);
        }
    }
}