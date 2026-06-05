namespace Logistica.Helper.Grafico
{
    public class VectorMe2
    {
        private double x;
        private double y;
        public VectorMe2() : this(0.0, 0.0) { }
        public VectorMe2(double _x, double _y)
        {
            X = _x;
            Y = _y;
            //this.Z = 0.0;
        }

        //public VectorMe2(double x, double y, double z) : this(x, y)
        //{
        //    this.z = z;
        //}

        public static VectorMe2 Zero
        {
            get { return new VectorMe2(0.0, 0.0); }
        }

        public PointF ToPointF
        {
            get
            {
                return new PointF((float)X, (float)Y);
            }
        }

        public double DistanceFrom(VectorMe2 v)
        {
            double dx = v.X - this.x;
            double dy = v.Y - this.y;
            return Math.Sqrt(dx * dx + dy * dy);

        }

        public double X
        {
            get { return this.x; }
            set { this.x = value; }
        }

        public double Y
        {
            get { return this.y; }
            set { this.y = value; }
        }

        //public double Z
        //{
        //    get { return z; }
        //    set { z = value; }
        //}

        public static VectorMe2 UnitX
        {
            get { return new VectorMe2(1.0, 0.0); }
        }
        public static VectorMe2 UnitY
        {
            get { return new VectorMe2(0.0, 1.0); }
        }

        public static VectorMe2 Nan
        {
            get
            {
                return new VectorMe2(double.NaN, double.NaN);
            }
        }
        public double this[int index]
        {

            get
            {
                switch (index)
                {
                    case 0:
                        return this.x;
                    case 1:
                        return this.y;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(index));
                }
            }
            set
            {
                switch (index)
                {
                    case 0:
                        this.x = value;
                        break;
                    case 1:
                        this.y = value;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(index));
                }
            }
        }
        public static double DotProduct(VectorMe2 v1, VectorMe2 v2)
        {
            return v1.X * v2.Y + v1.Y * v2.X;
        }

        public static double CrossProduct(VectorMe2 v1, VectorMe2 v2)
        {
            return v1.X * v2.Y - v1.Y * v2.X;
        }

        public static double Angle(VectorMe2 p1, VectorMe2 p2)
        {
            VectorMe2 result = p2 - p1;
            return Angle(result);
        }
        public static double Angle(VectorMe2 v)
        {
            double angle = Math.Atan2(v.Y, v.X);
            if (angle < 0)
                angle = 2 * Math.PI + angle;
            return angle;
        }

        public double Modulus()
        {
            return Math.Sqrt(DotProduct(this, this));
        }
        public void Normalize()
        {
            double m = Modulus();
            if (HelperClass.IsZero(m, HelperClass.Epsilon))
                throw new ArgumentException("Cannot normalize a zero vector");
            double m_inv = 1 / m;
            x *= m_inv;
            y *= m_inv;
        }
        public static bool operator ==(VectorMe2 v1, VectorMe2 v2)
        {
            return Equals(v1, v2);
        }
        public static bool operator !=(VectorMe2 v1, VectorMe2 v2)
        {
            return !Equals(v1, v2);
        }



        public static VectorMe2 operator +(VectorMe2 v1, VectorMe2 v2)
        {
            return new VectorMe2(v1.X + v2.X, v1.Y + v2.Y);
        }
        public static VectorMe2 operator -(VectorMe2 v1, VectorMe2 v2)
        {
            return new VectorMe2(v1.X - v2.X, v1.Y - v2.Y);
        }

        public static VectorMe2 operator -(VectorMe2 v)
        {
            return new VectorMe2(-v.X, -v.Y);
        }
        public static VectorMe2 operator *(VectorMe2 v, double d)
        {
            return new VectorMe2(v.X * d, v.Y * d);
        }

        public static VectorMe2 operator *(double d, VectorMe2 v)
        {
            return new VectorMe2(v.X * d, v.Y * d);
        }
        public static VectorMe2 operator *(VectorMe2 v1, VectorMe2 v2)
        {
            return new VectorMe2(v1.X * v2.X, v1.Y * v2.Y);
        }

        public static VectorMe2 operator /(VectorMe2 v, double d)
        {
            double inv = 1 / d;
            return v * inv;
        }

        public static VectorMe2 operator /(double d, VectorMe2 v)
        {
            return new VectorMe2(d / v.X, d / v.Y);
        }

        public static VectorMe2 operator /(VectorMe2 v1, VectorMe2 v2)
        {
            return new VectorMe2(v1.X / v2.X, v1.Y / v2.Y); //very
        }


        public override bool Equals(object obj)
        {
            if (obj is VectorMe2)
                return Equals((VectorMe2)obj);
            return false;
        }



        public VectorMe3 ToVectorMe3
        {
            get
            {
                return new VectorMe3(this.x, this.y);
            }
        }

        public VectorMe2 Trancfer2D(double length, double angle)
        {
            double x = length * Math.Cos(angle * Math.PI / 180.0) + this.x;
            double y = length * Math.Sin(angle * Math.PI / 180.0) + this.y;


            return new VectorMe2(x, y);
        }

        public bool Equals(VectorMe2 v, double threshold)
        {
            return HelperClass.IsEqual(v.X, threshold) &&
                    HelperClass.IsEqual(v.Y, threshold);
        }

        public bool Equals(VectorMe2 v)
        {
            return Equals(v, HelperClass.Epsilon);
        }

        public static bool Equals(VectorMe2 v1, VectorMe2 v2, double threshold)
        {
            return v1.Equals(v2, threshold);
        }

        public static bool Equals(VectorMe2 v1, VectorMe2 v2)
        {
            return v1.Equals(v2, HelperClass.Epsilon);
        }
        public double AngleWith(VectorMe2 v)
        {
            double angle = Math.Atan2(v.Y - this.y, v.X - this.x) * 180 / Math.PI;
            if (angle < 0) //very
                angle += 360.0;
            return angle;
        }

        public VectorMe2 CopyOrMove(VectorMe2 fromPoint, VectorMe2 toPoint)
        {
            double dx = toPoint.X - fromPoint.X;
            double dy = toPoint.Y - fromPoint.Y;

            return new VectorMe2(this.x + dx, this.y + dy);
        }

        public VectorMe2 Rotate2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            double angle = basePoint.AngleWith(targetPoint);
            double length = basePoint.DistanceFrom(this.ToVectorMe3);
            angle += basePoint.AngleWith(this.ToVectorMe3);

            double sin = Math.Sin(angle * Math.PI / 180.0);
            double cos = Math.Cos(angle * Math.PI / 180.0);

            double x = length * cos + basePoint.X;
            double y = length * sin + basePoint.Y;

            return new VectorMe2(x, y);
        }

        public VectorMe2 Rotate2D(VectorMe3 basePoint, double angle)
        {
            angle += basePoint.AngleWith(this.ToVectorMe3);
            double length = basePoint.DistanceFrom(this.ToVectorMe3);

            double sin = Math.Sin(angle * Math.PI / 180.0);
            double cos = Math.Cos(angle * Math.PI / 180.0);

            double x = length * cos + basePoint.X;
            double y = length * sin + basePoint.Y;

            return new VectorMe2(x, y);
        }

        public VectorMe2 Mirror2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            double angle = basePoint.AngleWith(targetPoint);
            angle = 2 * angle - basePoint.AngleWith(this.ToVectorMe3);
            double length = basePoint.DistanceFrom(this.ToVectorMe3);

            double sin = Math.Sin(angle * Math.PI / 180.0);
            double cos = Math.Cos(angle * Math.PI / 180.0);

            double x = length * cos + basePoint.X;
            double y = length * sin + basePoint.Y;

            return new VectorMe2(x, y);
        }
        public VectorMe2 Scale(VectorMe3 basePoint, double value)
        {
            double length = this.DistanceFrom(basePoint.ToVectorMe2) * value;
            double angle = basePoint.AngleWith(this.ToVectorMe3) * Math.PI / 180.0;
            double x = length * Math.Cos(angle) + basePoint.X;
            double y = length * Math.Sin(angle) + basePoint.Y;
            return new VectorMe2(x, y);
        }
        public override string ToString()
        {
            return string.Format("{0,0:F3},{1,0:F3}", this.x, this.y);
        }
        //public PointF ToPointF
        //{
        //    get { return new PointF((float)X,(float)Y); }
        //}

    }
}
