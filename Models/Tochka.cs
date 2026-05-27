using System.Runtime.Serialization;

namespace OOPLab6.Models
{
    /// <summary>
    /// Represents a single point in 2D space.
    /// </summary>
    [DataContract]
    public class Tochka : Figura
    {
        public Tochka() { }

        public Tochka(double x, double y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// X coordinate of the point.
        /// </summary>
        [DataMember]
        public double X { get; set; }

        /// <summary>
        /// Y coordinate of the point.
        /// </summary>
        [DataMember]
        public double Y { get; set; }

        /// <summary>
        /// Size (radius) of the point when rendered.
        /// </summary>
        [DataMember]
        public double Razmer { get; set; } = 5;

        public override string Opisanie() => $"Tochka({X:F0}, {Y:F0})";
    }
}