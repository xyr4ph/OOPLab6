using OOPLab6.Models;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace OOPLab6.Renderers
{
    public class EllipsRenderer : IFiguraRenderer
    {
        public UIElement Render(Figura figura, bool isPreview = false)
        {
            var e = (Ellips)figura;

            var ellipse = new Ellipse
            {
                Width = e.Shirina,
                Height = e.Vysota,
                Stroke = e.Tsvet,
                StrokeThickness = e.TolshchinaLinii,
                Fill = e.TsvetZalivki,
                Opacity = isPreview ? 0.5 : 1.0
            };

            if (isPreview) ellipse.StrokeDashArray = [5, 3];

            Canvas.SetLeft(ellipse, e.X - e.Shirina / 2);
            Canvas.SetTop(ellipse, e.Y - e.Vysota / 2);

            return ellipse;
        }
    }
}