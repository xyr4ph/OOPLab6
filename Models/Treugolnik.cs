using System.Runtime.Serialization;
using System.Windows;

namespace OOPLab6.Models
{
    /// <summary>
    /// Represents a triangle figure defined by three vertices.
    /// </summary>
    [DataContract]
    public class Treugolnik : Mnogougolnik
    {
        private double _x1, _y1, _x2, _y2, _x3, _y3;

        public Treugolnik() { }

        public Treugolnik(double x1, double y1, double x2, double y2, double x3, double y3)
        {
            _x1 = x1;
            _y1 = y1;
            _x2 = x2;
            _y2 = y2;
            _x3 = x3;
            _y3 = y3;
            ObnovitVershiny();
        }

        /// <summary>
        /// X coordinate of the first vertex.
        /// </summary>
        [DataMember]
        public double X1
        {
            get => _x1;
            set { _x1 = value; ObnovitVershiny(); }
        }

        /// <summary>
        /// Y coordinate of the first vertex.
        /// </summary>
        [DataMember]
        public double Y1
        {
            get => _y1;
            set { _y1 = value; ObnovitVershiny(); }
        }

        /// <summary>
        /// X coordinate of the second vertex.
        /// </summary>
        [DataMember]
        public double X2
        {
            get => _x2;
            set { _x2 = value; ObnovitVershiny(); }
        }

        /// <summary>
        /// Y coordinate of the second vertex.
        /// </summary>
        [DataMember]
        public double Y2
        {
            get => _y2;
            set { _y2 = value; ObnovitVershiny(); }
        }

        /// <summary>
        /// X coordinate of the third vertex.
        /// </summary>
        [DataMember]
        public double X3
        {
            get => _x3;
            set { _x3 = value; ObnovitVershiny(); }
        }

        /// <summary>
        /// Y coordinate of the third vertex.
        /// </summary>
        [DataMember]
        public double Y3
        {
            get => _y3;
            set { _y3 = value; ObnovitVershiny(); }
        }

        private void ObnovitVershiny()
        {
            Vershiny.Clear();
            Vershiny.Add(new Point(_x1, _y1));
            Vershiny.Add(new Point(_x2, _y2));
            Vershiny.Add(new Point(_x3, _y3));
        }

        public override string Opisanie() => $"Treug({_x1:F0},{_y1:F0}) ({_x2:F0},{_y2:F0}) ({_x3:F0},{_y3:F0})";
    }
}