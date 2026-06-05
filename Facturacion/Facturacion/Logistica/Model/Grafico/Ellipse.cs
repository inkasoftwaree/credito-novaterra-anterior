using Logistica.Helper.Grafico;

namespace Logistica.Model.Grafico
{
    public class Ellipse : EntityObject
    {
        private VectorMe3 center;
        private double majorAxis;
        private double minorAxis;
        private double rotation;
        private double startAngle;
        private double endAngle;
        private double thickness;


        public Ellipse() : this(VectorMe3.Zero, 1.0, 0.5) { }
        public Ellipse(VectorMe3 center, double majorAxis, double minorAxis) : base(EntityType2.Ellipse)
        {
            this.Center = center;
            this.MajorAxis = majorAxis;
            this.MinorAxis = minorAxis;
            this.startAngle = 0.0;
            this.endAngle = 360.0;
            this.rotation = 0.0;
            this.thickness = 0.0;
        }

        public bool IsFullEllipse
        {
            get
            {
                return HelperClass.IsEqual(this.startAngle, this.endAngle, HelperClass.Epsilon);
            }
        }

        public VectorMe3 MajorPoint
        {
            get
            {
                double x = this.majorAxis * Math.Cos(this.rotation * Math.PI / 180.0) + this.center.X;
                double y = this.majorAxis * Math.Sin(this.rotation * Math.PI / 180.0) + this.center.Y;
                return new VectorMe3(x, y);
            }
        }

        public VectorMe3 MinorPoint
        {
            get
            {
                double x = this.minorAxis * Math.Cos((this.rotation + 90.0) * Math.PI / 180.0) + this.center.X;
                double y = this.minorAxis * Math.Sin((this.rotation + 90.0) * Math.PI / 180.0) + this.center.Y;
                return new VectorMe3(x, y);
            }
        }

        public VectorMe3 StartPoint
        {
            get
            {
                double a = this.majorAxis;
                double b = this.minorAxis;
                double cos = Math.Cos(this.startAngle * Math.PI / 180.0);
                double sin = Math.Sin(this.startAngle * Math.PI / 180.0);
                double radius = a * b / Math.Sqrt(b * b * cos * cos + a * a * sin * sin);

                VectorMe3 c = this.center.Trancfer2D(radius, this.startAngle);

                return c.Rotate2D(this.center, this.Rotation);

            }
        }

        public VectorMe3 EndPoint
        {

            get
            {
                double a = this.majorAxis;
                double b = this.minorAxis;
                double cos = Math.Cos((this.startAngle + this.endAngle) * Math.PI / 180.0);
                double sin = Math.Sin((this.startAngle + this.endAngle) * Math.PI / 180.0);

                double radius = a * b / Math.Sqrt(b * b * cos * cos + a * a * sin * sin);

                VectorMe3 c = this.center.Trancfer2D(radius, this.startAngle + this.endAngle);

                return c.Rotate2D(this.center, this.Rotation);
            }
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


        public double StartAngle
        {
            get { return startAngle; }
            set { startAngle = value; }
        }


        public double Rotation
        {
            get { return rotation; }
            set { rotation = value; }
        }


        public double MinorAxis
        {
            get { return minorAxis; }
            set { minorAxis = value; }
        }


        public double MajorAxis
        {
            get { return majorAxis; }
            set { majorAxis = value; }
        }

        public VectorMe3 Center
        {
            get { return center; }
            set { center = value; }
        }

        public VectorMe3 FocalPoint1
        {
            get
            {
                double e = Math.Sqrt(this.majorAxis * this.majorAxis - this.minorAxis * this.minorAxis);
                double x = e * Math.Cos(this.rotation * HelperClass.DegToRad) + this.center.X;
                double y = e * Math.Sin(this.rotation * HelperClass.DegToRad) + this.center.Y;

                return new VectorMe3(x, y);
            }
        }
        public VectorMe3 FocalPoint2
        {
            get
            {
                double e = Math.Sqrt(this.majorAxis * this.majorAxis - this.minorAxis * this.minorAxis);
                double x = e * Math.Cos((this.rotation - 180.0) * HelperClass.DegToRad) + this.center.X;
                double y = e * Math.Sin((this.rotation - 180.0) * HelperClass.DegToRad) + this.center.Y;

                return new VectorMe3(x, y);
            }
        }

        public List<VectorMe3> BoundingPoints()
        {
            List<VectorMe3> result = new List<VectorMe3>();
            List<double> t_list = new List<double>();

            double a = this.majorAxis;
            double b = this.minorAxis;
            double angle = this.rotation * HelperClass.DegToRad;
            double cos = Math.Cos(angle);
            double sin = Math.Sin(angle);
            double tan = Math.Tan(angle);
            double cot = 1 / tan;

            t_list.Add(Math.Atan(-b / a * tan));
            t_list.Add(Math.PI + Math.Atan(-b / a * tan));
            t_list.Add(Math.Atan(b / a * cot));
            t_list.Add(Math.PI + Math.Atan(b / a * cot));

            foreach (double t in t_list)
            {
                double x = a * Math.Cos(t) * cos - b * Math.Sin(t) * sin + this.center.X;
                double y = a * Math.Cos(t) * sin + b * Math.Sin(t) * cos + this.center.Y;
                result.Add(new VectorMe3(x, y));
            }

            return result;
        }

        public LwPolyline Rectangle
        {

            get
            {
                double a = this.majorAxis;
                double b = this.minorAxis;
                double angle = this.rotation * HelperClass.DegToRad;
                double cos = Math.Cos(angle);
                double sin = Math.Sin(angle);
                List<LwPolylineVertex> vertexes = new List<LwPolylineVertex>();

                double A = a * a * cos * cos + b * b * sin * sin;
                double B = a * a * sin * sin + b * b * cos * cos;

                double x1 = Math.Sqrt(A) + this.center.X;
                double x2 = -Math.Sqrt(A) + this.center.X;
                double y1 = Math.Sqrt(B) + this.center.Y;
                double y2 = -Math.Sqrt(B) + this.center.Y;

                vertexes.Add(new LwPolylineVertex(Math.Min(x1, x2), Math.Min(y1, y2)));
                vertexes.Add(new LwPolylineVertex(Math.Max(x1, x2), Math.Min(y1, y2)));
                vertexes.Add(new LwPolylineVertex(Math.Max(x1, x2), Math.Max(y1, y2)));
                vertexes.Add(new LwPolylineVertex(Math.Min(x1, x2), Math.Max(y1, y2)));

                return new LwPolyline(vertexes, true);
            }
        }

        public LwPolyline FitRectangle
        {
            get
            {
                List<VectorMe3> pointlist = new List<VectorMe3>(
                    new VectorMe3[]
                    {
                        this.StartPoint, this.EndPoint
                    }
               );
                int direction;
                foreach (VectorMe3 v in this.BoundingPoints())
                {
                    if (Method.IsPointOnEllipse(this, v))
                        pointlist.Add(v);
                }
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

        public override object CopyOrMove(VectorMe3 fromPoint, VectorMe3 toPoint)
        {
            VectorMe3 c = this.center.CopyOrMove(fromPoint, toPoint);
            return new Ellipse
            {
                center = c,
                MajorAxis = this.majorAxis,
                MinorAxis = this.minorAxis,
                Rotation = this.rotation,
                StartAngle = this.startAngle,
                EndAngle = this.endAngle,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }
        public override object Mirror2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            VectorMe3 c = this.center.Mirror2D(basePoint, targetPoint);
            VectorMe3 minorpoint = this.MinorPoint.Mirror2D(basePoint, targetPoint);
            VectorMe3 startpoint = this.StartPoint.Mirror2D(basePoint, targetPoint);
            VectorMe3 endpoint = this.EndPoint.Mirror2D(basePoint, targetPoint);
            double angle = c.AngleWith(minorpoint) + 90.0;

            double start = c.AngleWith(endpoint);
            double end = c.AngleWith(startpoint);

            end = (end > start) ? end - start : end - start + 360.0;
            start -= angle;

            return new Ellipse
            {
                center = c,
                MajorAxis = this.majorAxis,
                MinorAxis = this.minorAxis,
                Rotation = angle,
                StartAngle = start,
                EndAngle = end,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }
        public override object Scale(VectorMe3 basePoint, double value)
        {
            VectorMe3 c = this.center.Scale(basePoint, value);
            double major = this.majorAxis * value;
            double minor = this.minorAxis * value;
            return new Ellipse
            {
                center = c,
                MajorAxis = major,
                MinorAxis = minor,
                Rotation = this.rotation,
                StartAngle = this.startAngle,
                EndAngle = this.endAngle,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public override object LinearArray2D(int horizontalQty, int verticalQty, double horizontalDistance, double verticalDistance, int direcction)
        {
            Ellipse[] ellipses = new Ellipse[horizontalQty * verticalQty];
            int counter = 0;
            HelperClass.Direction(direcction, out int h, out int v);

            double y = this.center.Y;
            EntityObject circle = this;

            for (int i = 0; i < horizontalQty; i++)
            {
                double x = this.center.X;

                for (int j = 0; j < verticalQty; j++)
                {
                    VectorMe3 c = new VectorMe3(x, y);
                    if (!this.center.Equals(c))
                    {
                        ellipses[counter] = circle.CopyOrMove(this.center, c) as Ellipse;
                    }
                    x += horizontalDistance * h;
                    counter++;
                }
                y += verticalDistance * v;
            }
            return ellipses;
        }


        public override object Clone()
        {
            return new Ellipse
            {
                center = this.center,
                MajorAxis = this.majorAxis,
                MinorAxis = this.minorAxis,
                Rotation = this.rotation,
                StartAngle = this.startAngle,
                EndAngle = this.endAngle,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public override object Rotate2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            VectorMe3 c = this.center.Rotate2D(basePoint, targetPoint);
            double angle = basePoint.AngleWith(targetPoint) + this.Rotation;
            return new Ellipse
            {
                center = c,
                MajorAxis = this.majorAxis,
                MinorAxis = this.minorAxis,
                Rotation = angle,
                StartAngle = this.startAngle,
                EndAngle = this.endAngle,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public override object Rotate2D(VectorMe3 basePoint, double angle)
        {
            VectorMe3 c = this.center.Rotate2D(basePoint, angle);
            angle += this.rotation;

            return new Ellipse
            {
                center = c,
                MajorAxis = this.majorAxis,
                MinorAxis = this.minorAxis,
                Rotation = angle,
                StartAngle = this.startAngle,
                EndAngle = this.endAngle,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }


        public void GetGeneralParameter(out double A, out double B, out double C, out double D, out double E, out double F)
        {
            double a = this.majorAxis;
            double b = this.minorAxis;
            double sin = Math.Sin(this.Rotation * HelperClass.DegToRad);
            double cos = Math.Cos(this.Rotation * HelperClass.DegToRad);
            double x = this.center.X;
            double y = this.center.Y;

            A = a * a * sin * sin + b * b * cos * cos;
            B = 2 * (b * b - a * a) * sin * cos;
            C = a * a * cos * cos + b * b * sin * sin;
            D = -2 * A * x - B * y;
            E = -B * x - 2 * C * y;
            F = A * x * x * B * x * y + C * y * y - a * a * b * b;
        }



    }
}
