using OOPLab6.Models;

using System.Windows;
using System.Windows.Shapes;

namespace OOPLab6.Renderers
{
    public class LiniyaRenderer : IFiguraRenderer
    {
        public UIElement Render(Figura figura, bool isPreview = false)
        {
            var l = (Liniya)figura;

            var line = new Line
            {
                X1 = l.X1,
                Y1 = l.Y1,
                X2 = l.X2,
                Y2 = l.Y2,
                Stroke = l.Tsvet,
                StrokeThickness = l.TolshchinaLinii,
                Opacity = isPreview ? 0.5 : 1.0
            };

            if (isPreview) line.StrokeDashArray = [5, 3];

            return line;
        }
    }
}