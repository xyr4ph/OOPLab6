using OOPLab6.Models;

using System.Windows;
using System.Windows.Media;

namespace OOPLab6.Factories
{
    public class KrugFactory : IFiguraFactory
    {
        public string Nazvanie => "Круг";
        public string Ikona => "○";

        public Figura Sozdat(Point p1, Point p2, Brush tsvet, Brush zalivka, double tolshchina)
        {
            double dx = p2.X - p1.X;
            double dy = p2.Y - p1.Y;
            double radius = Math.Max(Math.Sqrt(dx * dx + dy * dy), 2);

            return new Krug(p1.X, p1.Y, radius)
            {
                Tsvet = tsvet,
                TolshchinaLinii = tolshchina,
                TsvetZalivki = zalivka
            };
        }
    }
}