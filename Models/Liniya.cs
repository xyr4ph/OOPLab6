using System.Runtime.Serialization;

namespace OOPLab6.Models
{
    /// <summary>
    /// Represents a line segment with start and end points.
    /// </summary>
    [DataContract]
    public class Liniya : Figura
    {
        public Liniya() { }

        public Liniya(double x1, double y1, double x2, double y2)
        {
            X1 = x1;
            Y1 = y1;
            X2 = x2;
            Y2 = y2;
        }

        /// <summary>
        /// X coordinate of the start point.
        /// </summary>
        [DataMember]
        public double X1 { get; set; }

        /// <summary>
        /// Y coordinate of the start point.
        /// </summary>
        [DataMember]
        public double Y1 { get; set; }

        /// <summary>
        /// X coordinate of the end point.
        /// </summary>
        [DataMember]
        public double X2 { get; set; }

        /// <summary>
        /// Y coordinate of the end point.
        /// </summary>
        [DataMember]
        public double Y2 { get; set; }

        public double DlinaLinii()
        {
            double dx = X2 - X1, dy = Y2 - Y1;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public override string Opisanie() => $"Liniya({X1:F0},{Y1:F0})→({X2:F0},{Y2:F0})";
    }
}