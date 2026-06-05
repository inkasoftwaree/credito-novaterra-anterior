using Logistica.Helper.Grafico;

namespace Logistica.Model.Grafico
{
    public class Circle : EntityObject
    {
        private VectorMe3 center;
        private double radius;
        private double thickness;
        public Circle() : this(VectorMe3.Zero, 1.0) { }
        public Circle(VectorMe3 center, double radius) : base(EntityType2.Circle)
        {
            this.Center = center;
            this.Radius = radius;
            this.Thickness = 0.0;
        }
        public double Thickness
        {
            get { return thickness; }
            set { thickness = value; }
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

        public double Diameter
        {
            get { return this.Radius * 2.0; }
        }

        public LwPolyline Rectangle
        {
            get
            {
                int direction;
                VectorMe3 first = new VectorMe3(this.center.X - this.radius, this.center.Y - this.radius);
                VectorMe3 second = new VectorMe3(this.center.X + this.radius, this.center.Y + this.radius);

                return Method.PointToRect(first, second, out direction);
            }
        }

        public List<VectorMe3> Quadrant()
        {
            List<VectorMe3> result = new List<VectorMe3>();
            for (int i = 0; i < 360; i += 90)
            {
                result.Add(this.center.Trancfer2D(this.radius, i));
            }

            return result;
        }


        public override object CopyOrMove(VectorMe3 fromPoint, VectorMe3 toPoint)
        {
            VectorMe3 c = this.center.CopyOrMove(fromPoint, toPoint);
            return new Circle
            {
                Center = c,
                Radius = this.Radius,
                Thickness = this.Thickness,
                IsVisible = this.IsVisible,
                Color = this.Color,
            };
        }

        public override object Rotate2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            VectorMe3 c = this.center.Rotate2D(basePoint, targetPoint);
            return new Circle
            {
                Center = c,
                Radius = this.radius,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }
        public override object Rotate2D(VectorMe3 basePoint, double angle)
        {
            VectorMe3 c = this.center.Rotate2D(basePoint, angle);
            return new Circle
            {
                Center = c,
                Radius = this.radius,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }
        public override object Mirror2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            VectorMe3 c = this.center.Mirror2D(basePoint, targetPoint);
            return new Circle
            {
                Center = c,
                Radius = this.radius,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public override object Scale(VectorMe3 basePoint, double value)
        {
            VectorMe3 c = this.center.Scale(basePoint, value);
            double r = this.radius * value;
            return new Circle
            {
                Center = c,
                Radius = r,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }
        public override object LinearArray2D(int horizontalQty, int verticalQty, double horizontalDistance, double verticalDistance, int direcction)
        {
            Circle[] circles = new Circle[horizontalQty * verticalQty];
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
                        circles[counter] = circle.CopyOrMove(this.center, c) as Circle;
                    }
                    x += horizontalDistance * h;
                    counter++;
                }
                y += verticalDistance * v;
            }
            return circles;
        }

        public override object Clone()
        {
            return new Circle
            {
                Center = this.center,
                Radius = this.Radius,
                Thickness = this.Thickness,
                IsVisible = this.IsVisible,
                Color = this.Color,

            };
        }

    }
}
