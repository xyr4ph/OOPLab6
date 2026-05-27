using OOPLab6.Models;

using System.Windows;
using System.Windows.Media;

namespace OOPLab6.Factories
{
    public class TreugolnikFactory : IFiguraFactory
    {
        public string Nazvanie => "Треугольник";
        public string Ikona => "△";

        public Figura Sozdat(Point p1, Point p2, Brush tsvet, Brush zalivka, double tolshchina)
        {
            double left = Math.Min(p1.X, p2.X);
            double right = Math.Max(p1.X, p2.X);
            double top = Math.Min(p1.Y, p2.Y);
            double bottom = Math.Max(p1.Y, p2.Y);
            double midX = (left + right) / 2;

            return new Treugolnik(midX, top, right, bottom, left, bottom)
            {
                Tsvet = tsvet,
                TolshchinaLinii = tolshchina,
                TsvetZalivki = zalivka
            };
        }
    }
}