using OOPLab6.Models;

using System.Windows;
using System.Windows.Media;

namespace OOPLab6.Factories
{
    public class TochkaFactory : IFiguraFactory
    {
        public string Nazvanie => "Точка";
        public string Ikona => "•";

        public Figura Sozdat(Point p1, Point p2, Brush tsvet, Brush zalivka, double tolshchina)
        {
            return new Tochka(p1.X, p1.Y) { Tsvet = tsvet };
        }
    }
}