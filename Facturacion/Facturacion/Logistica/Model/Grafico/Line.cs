using Logistica.Helper.Grafico;


namespace Logistica.Model.Grafico
{
    public class Line : EntityObject
    {

        private VectorMe3 startPoint;
        private VectorMe3 endPoint;
        private double thickness;

        public Line() : this(VectorMe3.Zero, VectorMe3.Zero) { }

        public Line(VectorMe3 start, VectorMe3 end) : base(EntityType2.Line)
        {
            this.StartPoint = start;
            this.EndPoint = end;
            this.Thickness = 0.0;
        }

        public VectorMe3 EndPoint
        {
            get { return endPoint; }
            set { endPoint = value; }
        }


        public VectorMe3 StartPoint
        {
            get { return startPoint; }
            set { startPoint = value; }
        }

        public double Thickness
        {
            get { return thickness; }
            set { thickness = value; }
        }

        public double Length
        {
            get
            {
                double dx = endPoint.X - startPoint.X;
                double dy = endPoint.Y - startPoint.Y;
                double dz = endPoint.Z - startPoint.Z;
                return Math.Sqrt(dx * dx + dy * dy + dz * dz);
            }
        }

        public override object CopyOrMove(VectorMe3 fromPoint, VectorMe3 toPoint)
        {
            VectorMe3 startPoint = this.startPoint.CopyOrMove(fromPoint, toPoint);
            VectorMe3 endPoint = this.endPoint.CopyOrMove(fromPoint, toPoint);
            return new Line
            {
                StartPoint = startPoint,
                EndPoint = endPoint,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public double Angle
        {
            get
            {
                double angle = Math.Atan2((endPoint.Y - startPoint.Y), (endPoint.X - startPoint.X)) * 180.00 / Math.PI;
                if (angle < 0)
                    angle += 360.00;
                return angle;
            }
        }
        public override object Scale(VectorMe3 basePoint, double value)
        {

            VectorMe3 startPoint = this.startPoint.Scale(basePoint, value);
            VectorMe3 endPoint = this.endPoint.Scale(basePoint, value);
            return new Line
            {
                StartPoint = startPoint,
                EndPoint = endPoint,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }


        public override object LinearArray2D(int horizontalQty, int verticalQty, double horizontalDistance, double verticalDistance, int direcction)
        {
            Line[] lines = new Line[horizontalQty * verticalQty];
            int counter = 0;
            HelperClass.Direction(direcction, out int h, out int v);

            double y = this.startPoint.Y;
            EntityObject circle = this;

            for (int i = 0; i < horizontalQty; i++)
            {
                double x = this.startPoint.X;

                for (int j = 0; j < verticalQty; j++)
                {
                    VectorMe3 start = new VectorMe3(x, y);
                    if (!this.startPoint.Equals(start))
                    {
                        lines[counter] = circle.CopyOrMove(this.startPoint, start) as Line;
                    }
                    x += horizontalDistance * h;
                    counter++;
                }
                y += verticalDistance * v;
            }
            return lines;
        }

        public override object Clone()
        {
            return new Line
            {
                StartPoint = this.startPoint,
                EndPoint = this.endPoint,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public override object Mirror2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            VectorMe3 startpoint = this.startPoint.Mirror2D(basePoint, targetPoint);
            VectorMe3 endpoint = this.endPoint.Mirror2D(basePoint, targetPoint);

            return new Line
            {
                StartPoint = startpoint,
                EndPoint = endpoint,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public override object Rotate2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            VectorMe3 startPoint = this.startPoint.Rotate2D(basePoint, targetPoint);
            VectorMe3 endPoint = this.endPoint.Rotate2D(basePoint, targetPoint);
            return new Line
            {
                StartPoint = startPoint,
                EndPoint = endPoint,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public override object Rotate2D(VectorMe3 basePoint, double angle)
        {
            VectorMe3 startPoint = this.startPoint.Rotate2D(basePoint, angle);
            VectorMe3 endPoint = this.endPoint.Rotate2D(basePoint, angle);
            return new Line
            {
                StartPoint = startPoint,
                EndPoint = endPoint,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };

        }


    }
}
