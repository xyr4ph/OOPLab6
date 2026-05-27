using System.Runtime.Serialization;
using System.Windows;
using System.Windows.Media;

namespace OOPLab6.Models
{
    /// <summary>
    /// Base class for polygonal figures (multi-sided shapes).
    /// </summary>
    [DataContract]
    public abstract class Mnogougolnik : FiguraZamknutaya
    {
        protected PointCollection Vershiny { get; set; } = [];

        /// <summary>
        /// Serializable list of polygon vertices.
        /// </summary>
        [DataMember]
        public List<Point> Vertices
        {
            get => [.. Vershiny];
            set { Vershiny.Clear(); foreach (var p in value) Vershiny.Add(p); }
        }

        public IReadOnlyList<Point> GetVershiny() => [.. Vershiny];
    }
}