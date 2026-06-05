namespace Logistica.Helper.Grafico
{
    public class VectorMe3
    {
        private double x;
        private double y;
        private double z;

        public VectorMe3() : this(0.0, 0.0, 0.0)
        {
        }
        public VectorMe3(double _x, double _y)
        {
            X = _x;
            Y = _y;
            Z = 0.0;
        }
        public VectorMe3(double _x, double _y, double _z)
            : this(_x, _y)
        {
            Z = _z;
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

        public double Z
        {
            get { return this.z; }
            set { this.z = value; }
        }

        public static VectorMe3 UnitX
        {
            get { return new VectorMe3(1.0, 0.0, 0.0); }
        }
        public static VectorMe3 UnitY
        {
            get { return new VectorMe3(0.0, 1.0, 0.0); }
        }
        public static VectorMe3 UnitZ
        {
            get { return new VectorMe3(0.0, 0.0, 1.0); }
        }
        public static VectorMe3 NaN
        {
            get { return new VectorMe3(double.NaN, double.NaN, double.NaN); }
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
                    case 2:
                        return this.z;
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
                    case 2:
                        this.z = value;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(index));
                }
            }
        }
        public static VectorMe3 Zero
        {
            get { return new VectorMe3(0.0, 0.0); }
        }

        public PointF ToPointF
        {
            get
            {
                return new PointF((float)X, (float)Y);
            }
        }

        public double DistanceFrom(VectorMe3 v)
        {
            double dx = v.X - this.x;
            double dy = v.Y - this.y;
            double dz = v.Z - this.z;
            return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }






        public static double DotProduct(VectorMe3 v1, VectorMe3 v2)
        {
            return v1.X * v2.X + v1.Y * v2.Y + v1.Z * v2.Z;
        }

        public static VectorMe3 CrossProduct(VectorMe3 v1, VectorMe3 v2)
        {
            double vx = v1.Y * v2.Z - v1.Z * v1.Y; // Very
            double vy = v1.Z * v2.X - v1.X * v2.Z;
            double vz = v1.X * v2.Y - v1.Y * v2.X;
            return new VectorMe3(vx, vy, vz);
        }

        public VectorMe3 Round(int numDigits)
        {
            return new VectorMe3(
                Math.Round(this.x, numDigits),
                Math.Round(this.y, numDigits),
                Math.Round(this.z, numDigits));
        }




        public double AngleWith(VectorMe3 v)
        {
            double angle = Math.Atan2(v.Y - this.y, v.X - this.x) * 180 / Math.PI;
            if (angle < 0)
                angle += 360.0;
            return angle;
        }

        public bool Equals(VectorMe3 v, double threshold)
        {
            return HelperClass.IsEqual(v.X, this.x, threshold) &&
                    HelperClass.IsEqual(v.Y, this.y, threshold) &&
                    HelperClass.IsEqual(v.Z, this.z, threshold);
        }

        public override bool Equals(object obj)
        {
            if (obj is VectorMe3)
                return Equals((VectorMe3)obj, HelperClass.Epsilon);
            return false;
        }

        public static bool operator ==(VectorMe3 v1, VectorMe3 v2)
        {
            return Equals(v1, v2);
        }

        public static bool operator !=(VectorMe3 v1, VectorMe3 v2)
        {
            return !Equals(v1, v2);
        }

        public static VectorMe3 operator +(VectorMe3 v1, VectorMe3 v2)
        {
            return new VectorMe3(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z);
        }
        public static VectorMe3 operator -(VectorMe3 v1, VectorMe3 v2)
        {
            return new VectorMe3(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z);
        }

        public static VectorMe3 operator -(VectorMe3 v)
        {
            return new VectorMe3(-v.X, -v.Y, -v.Z);
        }
        public static VectorMe3 operator *(VectorMe3 v, double d)
        {
            return new VectorMe3(v.X * d, v.Y * d, v.Z * d);
        }
        public static VectorMe3 operator *(double d, VectorMe3 v)
        {
            return new VectorMe3(v.X * d, v.Y * d, v.Z * d);
        }
        public static VectorMe3 operator /(VectorMe3 v, double d)
        {
            double inv = 1 / d;
            return v * inv;
        }
        public static VectorMe3 operator /(double d, VectorMe3 v)
        {
            return new VectorMe3(d / v.X, d / v.Y, d / v.Z);
        }
        public void Normalize()
        {
            double m = Modulus();
            if (HelperClass.IsZero(m, HelperClass.Epsilon))
                throw new ArgumentException("Cannot normalize a zero vector");
            double m_inv = 1 / m;
            x *= m_inv;
            y *= m_inv;
            z *= m_inv;

        }
        public double Modulus()
        {
            return Math.Sqrt(DotProduct(this, this));
        }
        public VectorMe3 CopyOrMove(VectorMe3 fromPoint, VectorMe3 toPoint)
        {
            double dx = toPoint.X - fromPoint.X;
            double dy = toPoint.Y - fromPoint.Y;
            double dz = toPoint.Z - fromPoint.Z;

            return new VectorMe3(this.x + dx, this.y + dy, this.z + dz);
        }


        public VectorMe3 Rotate2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            double angle = basePoint.AngleWith(targetPoint);
            double length = basePoint.DistanceFrom(this);
            angle += basePoint.AngleWith(this);

            double sin = Math.Sin(angle * Math.PI / 180.0);
            double cos = Math.Cos(angle * Math.PI / 180.0);

            double x = length * cos + basePoint.X;
            double y = length * sin + basePoint.Y;

            return new VectorMe3(x, y);
        }

        public VectorMe3 Rotate2D(VectorMe3 basePoint, double angle)
        {
            angle += basePoint.AngleWith(this);
            double length = basePoint.DistanceFrom(this);

            double sin = Math.Sin(angle * Math.PI / 180.0);
            double cos = Math.Cos(angle * Math.PI / 180.0);

            double x = length * cos + basePoint.X;
            double y = length * sin + basePoint.Y;

            return new VectorMe3(x, y);

        }

        public VectorMe3 Mirror2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            double angle = basePoint.AngleWith(targetPoint);
            angle = 2 * angle - basePoint.AngleWith(this);
            double length = basePoint.DistanceFrom(this);

            double sin = Math.Sin(angle * Math.PI / 180.0);
            double cos = Math.Cos(angle * Math.PI / 180.0);

            double x = length * cos + basePoint.X;
            double y = length * sin + basePoint.Y;

            return new VectorMe3(x, y);
        }

        public VectorMe2 ToVectorMe2
        {
            get => new VectorMe2(X, Y);
        }


        public VectorMe3 Trancfer2D(double length, double angle)
        {
            double x = length * Math.Cos(angle * Math.PI / 180.0) + this.x;
            double y = length * Math.Sin(angle * Math.PI / 180.0) + this.y;


            return new VectorMe3(x, y);
        }


        public VectorMe3 Scale(VectorMe3 basePoint, double value)
        {
            double length = this.DistanceFrom(basePoint) * value;
            double angle = basePoint.AngleWith(this) * Math.PI / 180.0;
            double x = length * Math.Cos(angle) + basePoint.X;
            double y = length * Math.Sin(angle) + basePoint.Y;
            return new VectorMe3(x, y);
        }


        public override string ToString()
        {
            return string.Format("{0},{1}", x, y);
        }



    }
}
