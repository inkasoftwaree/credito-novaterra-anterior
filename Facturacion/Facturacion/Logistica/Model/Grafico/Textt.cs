using Logistica.Helper.Grafico;

namespace Logistica.Model.Grafico
{
    public enum TextAlignment2
    {
        TopLeft,
        TopCenter,
        TopRigth,
        MiddleLeft,
        MiddleCenter,
        MiddleRigth,
        BottomLeft,
        BottomCenter,
        BottomRigth,

    }
    public class Textt : EntityObject
    {
        private VectorMe3 position;
        private string text;
        private TextAlignment2 alignment;
        private string fontFamliyName;
        private double heigth;
        private double rotation;

        public Textt(string text) : this(text, VectorMe3.Zero) { }
        public Textt(string text, VectorMe3 position) : this(text, position, 2.50, "Calibri") { }

        public Textt(string text, VectorMe3 position, double height, string fontname) : base(EntityType2.Text)
        {
            this.text = text;
            this.position = position;
            this.alignment = TextAlignment2.BottomLeft;
            this.heigth = height;
            this.fontFamliyName = fontname;
            this.rotation = 0.0;
        }

        public double Rotation
        {
            get { return rotation; }
            set { rotation = value; }
        }
        public string FontFamliyName
        {
            get { return fontFamliyName; }
            set { fontFamliyName = value; }
        }

        public double Heigth
        {
            get { return heigth; }
            set
            {
                if (heigth < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), value.ToString(Thread.CurrentThread.CurrentCulture));
                heigth = value;

            }
        }


        public TextAlignment2 Alignment
        {
            get { return alignment; }
            set { alignment = value; }
        }

        public string Value
        {
            get { return text; }
            set { text = value; }
        }

        public VectorMe3 Position
        {
            get { return position; }
            set { position = value; }
        }

        public VectorMe3 PositionLote { get; set; } = null;
        public VectorMe3 PositionManzana { get; set; } = null;

        public SizeF Size
        {
            get
            {
                Bitmap bmp = new Bitmap(100, 100);
                SizeF size = new Size();
                Font font = new Font(this.fontFamliyName, (float)this.heigth);

                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.PageUnit = GraphicsUnit.Millimeter;
                    size = g.MeasureString(this.text, font);
                }
                return size;
            }
        }

        public Font Font
        {
            get
            {
                return new Font(FontFamliyName, (float)heigth);
            }
        }


        public LwPolyline Rectangle
        {
            get
            {
                List<LwPolylineVertex> vertexes = new List<LwPolylineVertex>();
                float rotate;
                double x = position.X;
                double y = position.Y;
                float width = this.Size.Width;
                float height = this.Size.Height;

                double[] _x = { x, x - width / 2.0, x - width };
                double[] _y = { y, y + height / 2.0, y + height };

                int i = (int)this.alignment % 3;
                int j = (int)Math.Truncate((int)this.alignment / 3.0);

                vertexes.Add(new LwPolylineVertex(_x[i], _y[j]));
                vertexes.Add(new LwPolylineVertex(_x[i] + width, _y[j]));
                vertexes.Add(new LwPolylineVertex(_x[i] + width, _y[j] - height));
                vertexes.Add(new LwPolylineVertex(_x[i], _y[j] - height));

                LwPolyline result = new LwPolyline(vertexes, true);

                rotate = (float)Math.Abs(rotation % 360);
                return result.Rotate2D(position, rotate) as LwPolyline;
            }
        }

        public PointF[] RectangleF
        {
            get
            {
                PointF[] result = new PointF[this.Rectangle.Vertexes.Count];
                for (int i = 0; i < this.Rectangle.Vertexes.Count; i++)
                    result[i] = this.Rectangle.Vertexes[i].Position.ToPointF;

                return result;
            }
        }

        private VectorMe3 AlignmentCoordinate(LwPolyline rect, TextAlignment2 textAlignment, out double rotate)
        {
            VectorMe3 result = new VectorMe3();
            double angle = rect.Vertexes[0].Position.AngleWith(rect.Vertexes[1].Position);
            double width = this.Size.Width;
            double height = this.Size.Height;
            double radius = Math.Sqrt(width * width + height * height) / 2;
            double a = Math.Acos((2 * radius * radius - height * height) / 2 / radius / radius) * HelperClass.DegToRad / 2;
            double b = Math.Acos((2 * radius * radius - width * width) / 2 / radius / radius) * HelperClass.DegToRad / 2;
            rotate = (angle + 180) % 360;

            switch (alignment)
            {
                case TextAlignment2.TopLeft:
                    result = rect.Center.Trancfer2D(radius, angle + 180 + a + 2 * b);
                    break;
                case TextAlignment2.TopCenter:
                    result = rect.Center.Trancfer2D(height / 2, angle + 180 + a + b);
                    break;
                case TextAlignment2.TopRigth:
                    result = rect.Center.Trancfer2D(radius, angle + 180 + a);
                    break;
                case TextAlignment2.MiddleLeft:
                    result = rect.Center.Trancfer2D(width / 2, angle);
                    break;
                case TextAlignment2.MiddleCenter:
                    result = rect.Center;
                    break;
                case TextAlignment2.MiddleRigth:
                    result = rect.Center.Trancfer2D(width, angle + 2 * a + 2 * b);
                    break;
                case TextAlignment2.BottomLeft:
                    result = rect.Center.Trancfer2D(width, angle + a);
                    break;
                case TextAlignment2.BottomCenter:
                    result = rect.Center.Trancfer2D(-height / 2, angle - a - b);
                    break;
                case TextAlignment2.BottomRigth:
                    result = rect.Center.Trancfer2D(radius, angle + a + 2 * b);
                    break;
            }
            return result;
        }

        public override object CopyOrMove(VectorMe3 fromPoint, VectorMe3 toPoint)
        {
            VectorMe3 p = this.position.CopyOrMove(fromPoint, toPoint);

            return new Textt(this.text)
            {
                Position = p,
                Alignment = this.alignment,
                Heigth = this.heigth,
                FontFamliyName = this.fontFamliyName,
                Rotation = this.rotation,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public override object Rotate2D(VectorMe3 basePoint, double angle)
        {
            VectorMe3 p = this.position.Rotate2D(basePoint, angle);
            double rotate = this.rotation + angle;
            return new Textt(this.text)
            {
                Position = p,
                Alignment = this.alignment,
                Heigth = this.heigth,
                FontFamliyName = this.fontFamliyName,
                Rotation = rotate,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public override object Rotate2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            VectorMe3 p = this.position.Rotate2D(basePoint, targetPoint);
            double rotate = this.rotation + basePoint.AngleWith(targetPoint);
            return new Textt(this.text)
            {
                Position = p,
                Alignment = this.alignment,
                Heigth = this.heigth,
                FontFamliyName = this.fontFamliyName,
                Rotation = rotate,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public override object LinearArray2D(int horizontalQty, int verticalQty, double horizontalDistance, double verticalDistance, int direcction)
        {
            //Textt[] texts = new Textt[horizontalqt];
            throw new NotImplementedException();
        }

        public override object Mirror2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            double rotate;
            LwPolyline rect = this.Rectangle.Mirror2D(basePoint, targetPoint) as LwPolyline;
            Textt newText = new Textt(this.text)
            {
                position = AlignmentCoordinate(rect, alignment, out rotate),
                Alignment = this.alignment,
                Heigth = this.heigth,
                FontFamliyName = this.fontFamliyName,
                Rotation = rotate,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
            if (rotate > 90 && rotate < 270)
                return newText.Rotate2D(rect.Center, 180);
            else
                return newText;
        }

        public override object Scale(VectorMe3 basePoint, double value)
        {
            VectorMe3 p = this.position.Scale(basePoint, value);
            double h = this.heigth * value;

            return new Textt(this.text)
            {
                position = p,
                Alignment = this.alignment,
                Heigth = h,
                FontFamliyName = this.fontFamliyName,
                Rotation = this.rotation,
                IsVisible = this.isVisible,
                Color = this.Color,
            };

        }

        public override object Clone()
        {

            return new Textt(this.text)
            {
                position = this.position,
                Alignment = this.alignment,
                Heigth = this.heigth,
                FontFamliyName = this.fontFamliyName,
                Rotation = this.rotation,
                IsVisible = this.isVisible,
                Color = this.Color,
            };

        }





    }
}
