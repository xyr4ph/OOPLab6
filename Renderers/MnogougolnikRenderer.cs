using OOPLab6.Models;

using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace OOPLab6.Renderers
{
    public class MnogougolnikRenderer : IFiguraRenderer
    {
        public UIElement Render(Figura figura, bool isPreview = false)
        {
            var m = (Mnogougolnik)figura;

            var polygon = new Polygon
            {
                Points = [.. m.GetVershiny()],
                Stroke = m.Tsvet,
                StrokeThickness = m.TolshchinaLinii,
                Fill = m.TsvetZalivki,
                Opacity = isPreview ? 0.5 : 1.0
            };

            if (isPreview) polygon.StrokeDashArray = [5, 3];

            return polygon;
        }
    }
}