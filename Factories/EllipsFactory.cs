using OOPLab6.Models;

using System.Windows;
using System.Windows.Media;

namespace OOPLab6.Factories
{
    public class EllipsFactory : IFiguraFactory
    {
        public string Nazvanie => "Эллипс";
        public string Ikona => "⬭";

        public Figura Sozdat(Point p1, Point p2, Brush tsvet, Brush zalivka, double tolshchina)
        {
            double cx = (p1.X + p2.X) / 2;
            double cy = (p1.Y + p2.Y) / 2;
            double w = Math.Abs(p2.X - p1.X);
            double h = Math.Abs(p2.Y - p1.Y);

            return new Ellips(cx, cy, Math.Max(w, 4), Math.Max(h, 4))
            {
                Tsvet = tsvet,
                TolshchinaLinii = tolshchina,
                TsvetZalivki = zalivka
            };
        }
    }
}