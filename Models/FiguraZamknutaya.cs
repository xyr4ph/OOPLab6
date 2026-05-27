using System.Runtime.Serialization;
using System.Windows.Media;

namespace OOPLab6.Models
{
    /// <summary>
    /// Base class for closed figures (shapes with fill).
    /// </summary>
    [DataContract]
    public abstract class FiguraZamknutaya : Figura
    {
        /// <summary>
        /// Gets or sets the brush color for filling the figure interior.
        /// </summary>
        [IgnoreDataMember]
        public Brush TsvetZalivki
        {
            get => (Brush)new BrushConverter().ConvertFromString(TsvetZalivkiHex);
            set => TsvetZalivkiHex = value?.ToString() ?? "#00FFFFFF";
        }

        /// <summary>
        /// Hex color string for fill serialization/deserialization.
        /// </summary>
        [DataMember]
        public string TsvetZalivkiHex { get; set; } = "#00FFFFFF";
    }
}