using System.Runtime.Serialization;

namespace OOPLab6.Models
{
    /// <summary>
    /// Represents an ellipse figure.
    /// </summary>
    [DataContract]
    public class Ellips : FiguraZamknutaya
    {
        public Ellips() { }

        public Ellips(double x, double y, double shirina, double vysota)
        {
            X = x;
            Y = y;
            Shirina = shirina;
            Vysota = vysota;
        }

        /// <summary>
        /// X coordinate of the ellipse center.
        /// </summary>
        [DataMember]
        public double X { get; set; }

        /// <summary>
        /// Y coordinate of the ellipse center.
        /// </summary>
        [DataMember]
        public double Y { get; set; }

        /// <summary>
        /// Width (horizontal diameter) of the ellipse.
        /// </summary>
        [DataMember]
        public double Shirina { get; set; }

        /// <summary>
        /// Height (vertical diameter) of the ellipse.
        /// </summary>
        [DataMember]
        public double Vysota { get; set; }

        public override string Opisanie() => $"Ellips(c=({X:F0},{Y:F0}), {Shirina:F0}×{Vysota:F0})";
    }
}