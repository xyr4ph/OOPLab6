using System.Runtime.Serialization;

namespace OOPLab6.Models
{
    /// <summary>
    /// Represents a line segment with end point markers.
    /// </summary>
    [DataContract]
    public class Otrezok : Liniya
    {
        public Otrezok() { }

        public Otrezok(double x1, double y1, double x2, double y2) : base(x1, y1, x2, y2)
        {
        }

        /// <summary>
        /// Radius of the marker circles at segment endpoints.
        /// </summary>
        [DataMember]
        public double RadiusMarkera { get; set; } = 4;

        public override string Opisanie() => $"Otrezok({X1:F0},{Y1:F0})→({X2:F0},{Y2:F0}), L={DlinaLinii():F1}";
    }
}