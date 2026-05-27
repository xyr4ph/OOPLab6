using OOPLab6.Models;

using System.Windows;
using System.Windows.Media;

namespace OOPLab6.Factories
{
    public class RombFactory : IFiguraFactory
    {
        public string Nazvanie => "Ромб";
        public string Ikona => "◇";

        public Figura Sozdat(Point p1, Point p2, Brush tsvet, Brush zalivka, double tolshchina)
        {
            double cx = (p1.X + p2.X) / 2;
            double cy = (p1.Y + p2.Y) / 2;
            double dh = Math.Max(Math.Abs(p2.X - p1.X), 4);
            double dv = Math.Max(Math.Abs(p2.Y - p1.Y), 4);

            return new Romb(cx, cy, dh, dv)
            {
                Tsvet = tsvet,
                TolshchinaLinii = tolshchina,
                TsvetZalivki = zalivka
            };
        }
    }
}