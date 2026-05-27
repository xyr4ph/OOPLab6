using System.Runtime.Serialization;
using System.Windows.Media;

namespace OOPLab6.Models
{
    /// <summary>
    /// Base class for all drawable figures (shapes).
    /// </summary>
    [DataContract]
    [KnownType(typeof(Tochka))]
    [KnownType(typeof(Liniya))]
    [KnownType(typeof(Otrezok))]
    [KnownType(typeof(Ellips))]
    [KnownType(typeof(Krug))]
    [KnownType(typeof(Pryamougolnik))]
    [KnownType(typeof(Treugolnik))]
    [KnownType(typeof(Romb))]
    public abstract class Figura
    {
        /// <summary>
        /// Gets or sets the brush color for drawing the figure outline.
        /// </summary>
        [IgnoreDataMember]
        public Brush Tsvet
        {
            get => (Brush)new BrushConverter().ConvertFromString(TsvetHex);
            set => TsvetHex = value?.ToString() ?? "#FF000000";
        }

        /// <summary>
        /// Hex color string for serialization/deserialization.
        /// </summary>
        [DataMember]
        public string TsvetHex { get; set; } = "#FF000000";

        /// <summary>
        /// Line thickness in pixels.
        /// </summary>
        [DataMember]
        public double TolshchinaLinii { get; set; } = 2.0;

        public virtual string Opisanie() => GetType().Name;

        public override string ToString() => Opisanie();
    }
}