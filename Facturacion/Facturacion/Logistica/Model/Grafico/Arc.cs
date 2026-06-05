using Logistica.Helper.Grafico;

namespace Logistica.Model.Grafico
{
    public class Arc : EntityObject
    {

        private VectorMe3 center;
        private double radius;
        private double starAngle;
        private double endAngle;
        private double thickness;

        public Arc() : this(VectorMe3.Zero, 1.0, 0.0, 180.0) { }

        public Arc(VectorMe3 center, double radius, double start, double end) : base(EntityType2.Arc)
        {

            this.Center = center;
            this.Radius = radius;
            this.StarAngle = start;
            this.EndAngle = end;
            this.Thickness = 0.0;

        }

        public double Thickness
        {
            get { return thickness; }
            set { thickness = value; }
        }

        public double EndAngle
        {
            get { return endAngle; }
            set { endAngle = value; }
        }

        public double StarAngle
        {
            get { return starAngle; }
            set { starAngle = value; }
        }

        public double Radius
        {
            get { return radius; }
            set { radius = value; }
        }

        public VectorMe3 Center
        {
            get { return center; }
            set { center = value; }
        }

        public VectorMe3 StartPoint
        {
            get
            {
                double x = radius * Math.Cos(starAngle * HelperClass.DegToRad);
                double y = radius * Math.Sin(starAngle * HelperClass.DegToRad);

                return new VectorMe3(center.X + x, center.Y + y);
            }

        }
        public VectorMe3 EndPoint
        {
            get
            {
                double x = radius * Math.Cos((starAngle + endAngle) * HelperClass.DegToRad);
                double y = radius * Math.Sin((starAngle + endAngle) * HelperClass.DegToRad);

                return new VectorMe3(center.X + x, center.Y + y);
            }

        }
        public List<VectorMe3> Quadrant()
        {
            List<VectorMe3> result = new List<VectorMe3>();
            for (int i = 0; i < 360; i += 90)
            {
                VectorMe3 v = this.center.Trancfer2D(this.radius, i);
                if (Method.IsPointOnArc(this, v))
                    result.Add(v);
            }

            return result;
        }
        public LwPolyline FitRectangle
        {
            get
            {
                int direction;
                List<VectorMe3> pointlist = this.Quadrant();
                pointlist.Add(this.StartPoint);
                pointlist.Add(this.EndPoint);

                double x1 = this.StartPoint.X;
                double y1 = this.StartPoint.Y;
                double x2 = this.StartPoint.X;
                double y2 = this.StartPoint.Y;

                foreach (VectorMe3 p in pointlist)
                {
                    x1 = Math.Min(p.X, x1);
                    y1 = Math.Min(p.Y, y1);
                    x2 = Math.Max(p.X, x2);
                    y2 = Math.Max(p.Y, y2);
                }

                VectorMe3 start = new VectorMe3(x1, y1);
                VectorMe3 end = new VectorMe3(x2, y2);

                return Method.PointToRect(start, end, out direction);
            }
        }



        public double Diameter
        {

            get { return this.Radius * 2; }
        }
        public bool IsVisible
        {
            get
            {
                return this.isVisible;
            }
            set
            {
                this.isVisible = value;
            }
        }

        public override object Mirror2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            VectorMe3 c = this.center.Mirror2D(basePoint, targetPoint);
            VectorMe3 startPoint = this.StartPoint.Mirror2D(basePoint, targetPoint);
            VectorMe3 endPoint = this.EndPoint.Mirror2D(basePoint, targetPoint);

            double start = c.AngleWith(endPoint);
            double end = c.AngleWith(startPoint);

            end = (end > start) ? end - start : end - start + 360.0;

            return new Arc
            {
                Center = c,
                Radius = this.radius,
                StarAngle = start,
                EndAngle = end,
                Thickness = this.thickness,
                IsVisible = this.isVisible,

            };

        }

        public override object Scale(VectorMe3 basePoint, double value)
        {
            VectorMe3 c = this.center.Scale(basePoint, value);
            double r = this.radius * value;
            return new Arc
            {
                Center = c,
                Radius = r,
                StarAngle = this.starAngle,
                EndAngle = this.endAngle,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public override object LinearArray2D(int horizontalQty, int verticalQty, double horizontalDistance, double verticalDistance, int direcction)
        {
            Arc[] arcs = new Arc[horizontalQty * verticalQty];
            int counter = 0;
            HelperClass.Direction(direcction, out int h, out int v);

            double y = this.center.Y;
            EntityObject arc = this;

            for (int i = 0; i < horizontalQty; i++)
            {
                double x = this.center.X;

                for (int j = 0; j < verticalQty; j++)
                {
                    VectorMe3 c = new VectorMe3(x, y);
                    if (!this.center.Equals(c))
                    {
                        arcs[counter] = arc.CopyOrMove(this.center, c) as Arc;
                    }
                    x += horizontalDistance * h;
                    counter++;
                }
                y += verticalDistance * v;
            }
            return arcs;
        }

        public override object Clone()
        {
            return new Arc
            {
                Center = this.center,
                Radius = this.radius,
                StarAngle = this.starAngle,
                EndAngle = this.endAngle,
                Thickness = this.thickness,

                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public override object CopyOrMove(VectorMe3 fromPoint, VectorMe3 toPoint)
        {
            VectorMe3 c = this.center.CopyOrMove(fromPoint, toPoint);
            return new Arc
            {
                Center = c,
                Radius = this.radius,
                StarAngle = this.starAngle,
                EndAngle = this.endAngle,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,

            };
        }
        public override object Rotate2D(VectorMe3 basePoint, double angle)
        {
            VectorMe3 c = this.center.Rotate2D(basePoint, angle);
            VectorMe3 startpoint = this.StartPoint.Rotate2D(basePoint, angle);
            VectorMe3 endpoint = this.EndPoint.Rotate2D(basePoint, angle);

            double start = c.AngleWith(startpoint);
            double end = c.AngleWith(endpoint);

            end = (end > start) ? end - start : end - start + 360.0;

            return new Arc
            {
                Center = c,
                Radius = this.radius,
                StarAngle = start,
                EndAngle = end,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };

        }
        public override object Rotate2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            VectorMe3 c = this.Center.Rotate2D(basePoint, targetPoint);
            VectorMe3 startpoint = this.StartPoint.Rotate2D(basePoint, targetPoint);
            VectorMe3 endpoint = this.EndPoint.Rotate2D(basePoint, targetPoint);

            double start = c.AngleWith(startpoint);
            double end = c.AngleWith(endpoint);

            if (end > start)
                end -= start;
            else
                end += 360.0;

            return new Arc
            {
                Center = c,
                Radius = this.radius,
                StarAngle = start,
                EndAngle = end,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };


        }
    }
}
