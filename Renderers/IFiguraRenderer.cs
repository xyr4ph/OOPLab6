using OOPLab6.Models;

using System.Windows;

namespace OOPLab6.Renderers
{
    public interface IFiguraRenderer
    {
        UIElement Render(Figura figura, bool isPreview = false);
    }
}