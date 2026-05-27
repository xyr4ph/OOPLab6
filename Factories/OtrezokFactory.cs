using OOPLab6.Models;

using System.Windows;
using System.Windows.Media;

namespace OOPLab6.Factories
{
    public class OtrezokFactory : IFiguraFactory
    {
        public string Nazvanie => "Отрезок";
        public string Ikona => "⊸";

        public Figura Sozdat(Point p1, Point p2, Brush tsvet, Brush zalivka, double tolshchina)
        {
            return new Otrezok(p1.X, p1.Y, p2.X, p2.Y)
            {
                Tsvet = tsvet,
                TolshchinaLinii = tolshchina
            };
        }
    }
}