using Logistica.Helper.Grafico;

namespace Logistica.Model.Grafico
{
    public class Pointt : EntityObject
    {
        private VectorMe3 position;
        private double thickness;
        public Pointt() : this(VectorMe3.Zero)
        {
            this.Position = VectorMe3.Zero;
            this.thickness = 0.0;
        }
        public Pointt(VectorMe3 position) : base(EntityType2.Point)
        {
            this.Position = position;
            this.thickness = 0.0;
        }
        public double Thickness
        {
            get { return thickness; }
            set { thickness = value; }
        }


        public VectorMe3 Position
        {
            get { return position; }
            set { position = value; }
        }

        public override object CopyOrMove(VectorMe3 fromPoint, VectorMe3 toPoint)
        {
            VectorMe3 p = this.position.CopyOrMove(fromPoint, toPoint);
            return new Pointt
            {
                Position = p,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }
        public override object Rotate2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            VectorMe3 p = this.position.Rotate2D(basePoint, targetPoint);
            return new Pointt
            {
                Position = p,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public override object Rotate2D(VectorMe3 basePoint, double angle)
        {
            VectorMe3 p = this.position.Rotate2D(basePoint, angle);
            return new Pointt
            {
                Position = p,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };

        }
        public override object Mirror2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            VectorMe3 p = this.position.Mirror2D(basePoint, targetPoint);
            return new Pointt
            {
                Position = p,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };

        }
        public override object Scale(VectorMe3 basePoint, double value)
        {

            VectorMe3 p = this.position.Scale(basePoint, value);
            return new Pointt
            {
                Position = p,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };

        }

        public override object LinearArray2D(int horizontalQty, int verticalQty, double horizontalDistance, double verticalDistance, int direcction)
        {
            Pointt[] points = new Pointt[horizontalQty * verticalQty];
            int counter = 0;
            HelperClass.Direction(direcction, out int h, out int v);

            double y = this.position.Y;
            EntityObject point = this;

            for (int i = 0; i < horizontalQty; i++)
            {
                double x = this.position.X;

                for (int j = 0; j < verticalQty; j++)
                {
                    VectorMe3 c = new VectorMe3(x, y);
                    if (!this.position.Equals(c))
                    {
                        points[counter] = point.CopyOrMove(this.Position, c) as Pointt;
                    }
                    x += horizontalDistance * h;
                    counter++;
                }
                y += verticalDistance * v;
            }
            return points;
        }
        public override object Clone()
        {
            return new Pointt
            {
                Position = this.position,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }



    }
}
