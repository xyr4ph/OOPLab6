using System.Runtime.Serialization;
using System.Windows;

namespace OOPLab6.Models
{
    /// <summary>
    /// Represents a diamond (rhombus) figure defined by center point and diagonal dimensions.
    /// </summary>
    [DataContract]
    public class Romb : Mnogougolnik
    {
        private double _centerX, _centerY, _diagonalGorizontal, _diagonalVertikal;

        public Romb() { }

        public Romb(double cx, double cy, double diagH, double diagV)
        {
            _centerX = cx;
            _centerY = cy;
            _diagonalGorizontal = diagH;
            _diagonalVertikal = diagV;
            ObnovitVershiny();
        }

        /// <summary>
        /// X coordinate of the diamond's center point.
        /// </summary>
        [DataMember]
        public double CenterX
        {
            get => _centerX;
            set { _centerX = value; ObnovitVershiny(); }
        }

        /// <summary>
        /// Y coordinate of the diamond's center point.
        /// </summary>
        [DataMember]
        public double CenterY
        {
            get => _centerY;
            set { _centerY = value; ObnovitVershiny(); }
        }

        /// <summary>
        /// Horizontal diagonal length of the diamond.
        /// </summary>
        [DataMember]
        public double DiagonalGorizontal
        {
            get => _diagonalGorizontal;
            set { _diagonalGorizontal = value; ObnovitVershiny(); }
        }

        /// <summary>
        /// Vertical diagonal length of the diamond.
        /// </summary>
        [DataMember]
        public double DiagonalVertikal
        {
            get => _diagonalVertikal;
            set { _diagonalVertikal = value; ObnovitVershiny(); }
        }

        private void ObnovitVershiny()
        {
            Vershiny.Clear();
            Vershiny.Add(new Point(_centerX, _centerY - _diagonalVertikal / 2));
            Vershiny.Add(new Point(_centerX + _diagonalGorizontal / 2, _centerY));
            Vershiny.Add(new Point(_centerX, _centerY + _diagonalVertikal / 2));
            Vershiny.Add(new Point(_centerX - _diagonalGorizontal / 2, _centerY));
        }

        public override string Opisanie()
            => $"Romb(c=({_centerX:F0},{_centerY:F0}), {_diagonalGorizontal:F0}×{_diagonalVertikal:F0})";
    }
}