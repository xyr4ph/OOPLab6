using OOPLab6.Models;

using System.Windows;
using System.Windows.Media;

namespace OOPLab6.Factories
{
    public class PryamougolnikFactory : IFiguraFactory
    {
        public string Nazvanie => "Прямоугольник";
        public string Ikona => "▭";

        public Figura Sozdat(Point p1, Point p2, Brush tsvet, Brush zalivka, double tolshchina)
        {
            double x = Math.Min(p1.X, p2.X);
            double y = Math.Min(p1.Y, p2.Y);
            double w = Math.Max(Math.Abs(p2.X - p1.X), 2);
            double h = Math.Max(Math.Abs(p2.Y - p1.Y), 2);

            return new Pryamougolnik(x, y, w, h)
            {
                Tsvet = tsvet,
                TolshchinaLinii = tolshchina,
                TsvetZalivki = zalivka
            };
        }
    }
}