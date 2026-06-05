using Logistica.Helper.Grafico;

namespace Logistica.Model.Grafico
{
    public class LwPolylineVertex : ICloneable
    {
        private VectorMe2 position;
        public double bulge;

        public LwPolylineVertex() : this(VectorMe2.Zero, 0.0) { }
        public LwPolylineVertex(VectorMe2 position) : this(position, 0.0) { }
        public LwPolylineVertex(VectorMe2 position, double bulge)
        {
            this.position = position;
            this.bulge = bulge;
        }

        public LwPolylineVertex(double x, double y) : this(new VectorMe2(x, y), 0.0) { }
        public double Bulge
        {
            get { return bulge; }
            set { bulge = value; }
        }

        public VectorMe2 Position
        {
            get { return position; }
            set { position = value; }
        }

        public object Clone()
        {
            return new LwPolylineVertex
            {
                Position = this.position,
                Bulge = this.bulge
            };
        }




    }
}
