using OOPLab6.Models;

using System.Windows;
using System.Windows.Shapes;
using System.Windows.Controls;

namespace OOPLab6.Renderers
{
    public class TochkaRenderer : IFiguraRenderer
    {
        public UIElement Render(Figura figura, bool isPreview = false)
        {
            var t = (Tochka)figura;

            var ellipse = new Ellipse
            {
                Width = t.Razmer * 2,
                Height = t.Razmer * 2,
                Fill = t.Tsvet,
                Stroke = t.Tsvet,
                StrokeThickness = 1,
                Opacity = isPreview ? 0.5 : 1.0
            };

            Canvas.SetLeft(ellipse, t.X - t.Razmer);
            Canvas.SetTop(ellipse, t.Y - t.Razmer);
            return ellipse;
        }
    }
}