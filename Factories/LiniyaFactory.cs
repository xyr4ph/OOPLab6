using OOPLab6.Models;

using System.Windows;
using System.Windows.Media;

namespace OOPLab6.Factories
{
    public class LiniyaFactory : IFiguraFactory
    {
        public string Nazvanie => "Линия";
        public string Ikona => "╱";

        public Figura Sozdat(Point p1, Point p2, Brush tsvet, Brush zalivka, double tolshchina)
        {
            return new Liniya(p1.X, p1.Y, p2.X, p2.Y)
            {
                Tsvet = tsvet,
                TolshchinaLinii = tolshchina
            };
        }
    }
}