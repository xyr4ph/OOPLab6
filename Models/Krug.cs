using System.Runtime.Serialization;

namespace OOPLab6.Models
{
    /// <summary>
    /// Represents a circle figure (a special case of an ellipse with equal width and height).
    /// </summary>
    [DataContract]
    public class Krug : Ellips
    {
        public Krug() { }

        public Krug(double x, double y, double radius) : base(x, y, radius * 2, radius * 2)
        {
            Radius = radius;
        }

        /// <summary>
        /// Radius of the circle.
        /// </summary>
        [DataMember]
        public double Radius { get; set; }

        public override string Opisanie() => $"Krug(c=({X:F0},{Y:F0}), R={Radius:F1})";
    }
}