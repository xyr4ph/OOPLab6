using OOPLab6.Models;

using System.Windows;
using System.Windows.Media;

namespace OOPLab6.Factories
{
    public interface IFiguraFactory
    {
        string Nazvanie { get; }

        string Ikona { get; }

        Figura Sozdat(Point p1, Point p2, Brush tsvet, Brush zalivka, double tolshchina);
    }
}