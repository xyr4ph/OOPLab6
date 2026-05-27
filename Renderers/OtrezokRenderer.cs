using OOPLab6.Models;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace OOPLab6.Renderers
{
    public class OtrezokRenderer : IFiguraRenderer
    {
        public UIElement Render(Figura figura, bool isPreview = false)
        {
            var o = (Otrezok)figura;
            double opacity = isPreview ? 0.5 : 1.0;

            var container = new Canvas { Opacity = opacity };

            var line = new Line
            {
                X1 = o.X1,
                Y1 = o.Y1,
                X2 = o.X2,
                Y2 = o.Y2,
                Stroke = o.Tsvet,
                StrokeThickness = o.TolshchinaLinii
            };
            if (isPreview) line.StrokeDashArray = [5, 3];
            container.Children.Add(line);

            AddMarker(container, o.X1, o.Y1, o.RadiusMarkera, o.Tsvet);
            AddMarker(container, o.X2, o.Y2, o.RadiusMarkera, o.Tsvet);

            return container;
        }

        private static void AddMarker(Canvas c, double x, double y, double r, Brush color)
        {
            var e = new Ellipse
            {
                Width = r * 2,
                Height = r * 2,
                Fill = color,
                Stroke = color,
                StrokeThickness = 1
            };
            Canvas.SetLeft(e, x - r);
            Canvas.SetTop(e, y - r);
            c.Children.Add(e);
        }
    }
}