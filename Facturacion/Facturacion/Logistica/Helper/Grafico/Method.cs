using System.Drawing.Drawing2D;
using System.Numerics;

using Logistica.Model.Grafico;

using static Logistica.Credito.Plano.FrmGraphics;

namespace Logistica.Helper.Grafico
{
    public static class Method
    {
        public static bool IsPointOnLine(Line line1, VectorMe3 point)
        {
            return HelperClass.IsEqual(line1.Length, line1.StartPoint.DistanceFrom(point) + line1.EndPoint.DistanceFrom(point));
        }

        public static double LineAngle(VectorMe3 start, VectorMe3 end)
        {
            double angle = Math.Atan2(end.Y - start.Y, end.X - start.X) * 180.0 / Math.PI;
            if (angle < 0.0)
                angle += 360.0;
            return angle;
        }

        public static Ellipse GetEllipse(VectorMe3 center, VectorMe3 fisrtPoint, VectorMe3 secondPoint)
        {
            double major = center.DistanceFrom(fisrtPoint);
            double minor = center.DistanceFrom(secondPoint);
            double angle = LineAngle(center, fisrtPoint);
            Ellipse elp = new Ellipse(center, Math.Max(major, minor), Math.Min(major, minor));
            angle = (major > minor) ? angle : angle + 90;
            elp.Rotation = angle % 360;
            return elp;
        }

        public static Ellipse GetEllipticalArc(VectorMe3 center, VectorMe3 fisrtPoint, VectorMe3 secondPoint, VectorMe3 thirdPoint, VectorMe3 fourthPoint)
        {
            Ellipse elp = GetEllipse(center, fisrtPoint, secondPoint);
            double start = LineAngle(center, thirdPoint);
            double end = LineAngle(center, fourthPoint);

            end = end > start ? end - start : end - start + 360.0;
            start -= elp.Rotation;

            elp.StartAngle = start;
            elp.EndAngle = end;

            return elp;
        }


        #region intersection Between two lines
        public static VectorMe3 LineLineIntersection(Line line1, Line line2, bool extended = false)
        {
            VectorMe3 result;
            VectorMe3 p1 = line1.StartPoint;
            VectorMe3 p2 = line1.EndPoint;
            VectorMe3 p3 = line2.StartPoint;
            VectorMe3 p4 = line2.EndPoint;

            double dx12 = p2.X - p1.X;
            double dy12 = p2.Y - p1.Y;
            double dx34 = p4.X - p3.X;
            double dy34 = p4.X - p3.X;

            double denominator = dy12 * dx34 - dx12 * dy34;
            double k1 = ((p1.X - p3.X) * dy34 + (p3.Y - p1.Y) * dx34) / denominator;

            if (double.IsInfinity(k1))
                return new VectorMe3(double.NaN, double.NaN);

            result = new VectorMe3(p1.X + dx12 * k1, p1.Y + dy12 * k1);

            if (extended)
                return result;
            else
            {
                if (IsPointOnLine(line1, result) && IsPointOnLine(line2, result))
                    return result;
                else
                    return new VectorMe3(double.NaN, double.NaN);

            }

        }

        #endregion

        #region Intersection Between line and ellipse

        public static List<VectorMe3> LineEllipseIntersection(Line line, Ellipse ellipse)
        {
            double x1 = line.StartPoint.X;
            double y1 = line.StartPoint.Y;
            double x2 = line.EndPoint.X;
            double y2 = line.EndPoint.Y;

            double xc = ellipse.Center.X;
            double yc = ellipse.Center.Y;

            double a = ellipse.MajorAxis;
            double b = ellipse.MinorAxis;

            double angle = ellipse.Rotation * HelperClass.DegToRad;

            double x, y;
            List<VectorMe3> result = new();
            double x21 = x2 - x1;
            double y21 = y2 - y1;

            x1 -= xc;
            y1 -= yc;

            double sin = Math.Sin(angle);
            double cos = Math.Cos(angle);

            double A1 = b * b * cos * cos + a * a * sin * sin;
            double B1 = a * a * cos * cos + b * b * a * sin * sin;
            double C1 = 2 * (b * b - a * a) * sin * cos;

            double A = A1 * x21 * x21 + B1 * y21 * y21 + C1 * x21 * y21;
            double B = 2 * A1 * x1 * x21 + 2 * B1 * y1 * y21 + C1 * x1 * y21 + C1 * x21 * y1;
            double C = A1 * x1 * x1 + B1 * y1 * y1 + C1 * x1 * y1 - a * a * b * b;

            double Delta = B * B - 4 * A * C;

            List<double> t_value = new();

            if (Delta == 0)
                t_value.Add(-B / 2 / A);
            else if (Delta > 0)
            {
                t_value.Add((-B + Math.Sqrt(Delta)) / 2 / A);
                t_value.Add((-B - Math.Sqrt(Delta)) / 2 / A);
            }

            foreach (double t in t_value)
            {
                if (t >= 0.0 && t <= 1.0)
                {
                    x = x1 + x21 * t + xc;
                    y = y1 + y21 * t + yc;
                    result.Add(new VectorMe3(x, y));
                }
            }

            return result;

        }


        #endregion

        #region Intersection between line and circle


        public static List<VectorMe3> LineCircleIntersection(Line line, Circle circle)
        {
            List<VectorMe3> result = new();
            double x1 = line.StartPoint.X;
            double y1 = line.StartPoint.Y;
            double x2 = line.EndPoint.X;
            double y2 = line.EndPoint.Y;

            double xc = circle.Center.X;
            double yc = circle.Center.Y;
            double r = circle.Radius;

            double dx = x2 - x1;
            double dy = y2 - y1;

            x1 -= xc;
            y1 -= yc;

            double A = dx * dx + dy * dy;
            double B = 2 * (x1 * dx + y1 * dy);
            double C = x1 * x1 + y1 * y1 - r * r;

            double Delta = B * B - 4 * A * C;

            List<double> t_values = new();

            if (Delta == 0)
                t_values.Add(-B / 2 / A);
            else if (Delta > 0)
            {
                t_values.Add((-B + Math.Sqrt(Delta)) / 2 / A);
                t_values.Add((-B - Math.Sqrt(Delta)) / 2 / A);
            }

            foreach (double t in t_values)
            {
                if (t >= 0.0 && t <= 1.0)
                {
                    double X = x1 + dx * t + xc;
                    double Y = y1 + dy * t + yc;
                    result.Add(new VectorMe3(X, Y));
                }
            }

            return result;

        }

        #endregion

        #region Intersection between line and arc
        public static List<VectorMe3> LineArcIntersection(Line line, Arc arc)
        {
            List<VectorMe3> result = new();
            List<VectorMe3> list = LineCircleIntersection(line, new Circle(arc.Center, arc.Radius));
            foreach (VectorMe3 v in list)
            {
                if (IsPointOnArc(arc, v))
                {
                    result.Add(v);
                }
            }

            return result;
        }

        public static bool IsPointOnArc(Arc arc, VectorMe3 v)
        {
            Line line = new Line(arc.Center, v);

            double angle = line.Angle;
            double start = arc.StarAngle;
            double end = (arc.EndAngle + arc.StarAngle) % 360.00;

            if ((start < end) && (start <= angle) && (angle <= end))
                return true;
            else if ((start > end) && (angle >= start) && (angle <= 360.00))
                return true;
            else if ((start > end) && (angle >= 0) && (angle <= end))
                return true;
            else
                return false;

        }

        #endregion

        #region Intersection between line and polyline
        public static List<VectorMe3> LinePolylineIntersection(Line line, LwPolyline polyline)
        {
            List<VectorMe3> result = new();
            foreach (EntityObject entity in polyline.Explode())
            {
                switch (entity.Type)
                {
                    case EntityType2.Arc:
                        List<VectorMe3> list = LineArcIntersection(line, entity as Arc);
                        foreach (VectorMe3 v in list)
                        {
                            if (IsVector(v))
                                result.Add(v);
                        }
                        break;
                    case EntityType2.Line:
                        VectorMe3 intersect = LineLineIntersection(line, entity as Line, false);
                        if (IsVector(intersect))
                            result.Add(intersect);
                        break;

                }
            }
            return result;
        }
        #endregion

        #region Intersection between two circles
        public static List<VectorMe3> CircleCircleIntersection(Circle circle1, Circle circle2)
        {
            List<VectorMe3> result = new();

            double r1 = circle1.Radius;
            double r2 = circle2.Radius;
            double cx1 = circle1.Center.X;
            double cy1 = circle1.Center.Y;
            double cx2 = circle2.Center.X;
            double cy2 = circle2.Center.Y;

            double length = circle1.Center.DistanceFrom(circle2.Center);

            if (length > r1 + r2)
                return result;
            else if (length < Math.Abs(r1 - r2))
                return result;
            else if (HelperClass.IsZero(length))
                return result;
            else
            {
                double a = (r1 * r1 - r2 * r2 + length * length) / length;
                double h = Math.Sqrt(r1 * r1 - a * a);
                double kx = cx1 + a * (cx2 - cx1) / length;
                double ky = cy1 + a * (cy2 - cy1) / length;

                result.Add(new VectorMe3(kx + h * (cy2 * cy1) / length, ky - h * (cx2 - cx1) / length));
                result.Add(new VectorMe3(kx - h * (cy2 * cy1) / length, ky + h * (cx2 - cx1) / length));
            }

            return result;
        }
        #endregion

        #region Intersection between circle and arc
        public static List<VectorMe3> ArcCircleIntersection(Arc arc, Circle circle)
        {
            List<VectorMe3> result = new();
            Circle circle1 = new Circle(arc.Center, arc.Radius);
            List<VectorMe3> list = CircleCircleIntersection(circle, circle1);
            if (list.Count > 0)
            {
                foreach (VectorMe3 v in list)
                {
                    if (IsPointOnArc(arc, v))
                        result.Add(v);
                }
            }
            return result;
        }
        #endregion

        #region Intersection between circle and ellipse
        public static List<VectorMe3> CircleEllipseIntersection(Circle circle, Ellipse ellipse)
        {
            List<VectorMe3> result = new();
            ellipse.GetGeneralParameter(
                out double A,
                out double B,
                out double C,
                out double D,
                out double E,
                out double F);

            double xc = circle.Center.X;
            double yc = circle.Center.Y;
            double r = circle.Radius;
            double xe = ellipse.Center.X;
            double ye = ellipse.Center.Y;

            double A1 = A * xc * xc - 2 * A * xc * r + A * r * r + B * xc * yc -
                B * yc * r + C * yc * yc + D * xc - D * r + E * yc + F;
            double B1 = 2 * B * xc * r - 2 * B * r * r + 4 * C * yc * r + 2 * E * r;
            double C1 = 2 * A * (xc * xc - r * r) + 2 * B * xc * yc + 2 * C * yc * yc +
                4 * C * r * r + 2 * D * xc + 2 * E * yc + 2 * F;
            double D1 = 2 * B * xc * r + 2 * B * r * r + 4 * C * yc * r + 2 * E * r;
            double E1 = A * xc * xc + 2 * A * xc * r + A * r * r + B * xc * yc +
                B * yc * r + C * yc * yc + D * xc + D * r + E * yc + F;

            double X, Y;

            List<Complex> list = MyMath.SolvingQuadraticEquation(A1, B1, C1, D1, E1);

            foreach (Complex c in list)
            {
                double t = c.Real;
                X = xc + r * (1 - t * t) / (1 + t * t);
                Y = yc + 2 * r * t / (1 + t * t);

                VectorMe3 v = new VectorMe3(X, Y);

                if (IsPointOnEllipse(ellipse, v))
                    result.Add(v);
            }
            return result;
        }
        #endregion

        #region Intersection between circle and polyline
        public static List<VectorMe3> CirclePolylineIntersection(Circle circle, LwPolyline polyline)
        {
            List<VectorMe3> result = new List<VectorMe3>();

            foreach (EntityObject entity in polyline.Explode())
            {

                switch (entity.Type)
                {
                    case EntityType2.Arc:
                        result.AddRange(ArcCircleIntersection(entity as Arc, circle));
                        break;
                    case EntityType2.Line:
                        result.AddRange(LineCircleIntersection(entity as Line, circle));
                        break;

                }

            }
            return result;
        }
        #endregion

        #region Intersection between two arcs
        public static List<VectorMe3> ArcArcintersection(Arc arc1, Arc arc2)
        {
            List<VectorMe3> result = new List<VectorMe3>();

            try
            {
                Circle c1 = new Circle(arc1.Center, arc1.Radius);
                Circle c2 = new Circle(arc2.Center, arc2.Radius);

                List<VectorMe3> list = CircleCircleIntersection(c1, c2);
                if (list.Count > 0)
                {
                    foreach (VectorMe3 v in list)
                    {
                        if (IsPointOnArc(arc1, v) && IsPointOnArc(arc2, v))
                        {
                            result.Add(v);
                        }
                    }
                }
            }
            catch { }
            return result;
        }
        #endregion

        #region Intersection between arc and polyline
        public static List<VectorMe3> ArcPolylineIntersection(Arc arc, LwPolyline polyline)
        {
            List<VectorMe3> result = new();

            foreach (EntityObject entity in polyline.Explode())
            {
                switch (entity.Type)
                {
                    case EntityType2.Arc:
                        result.AddRange(ArcArcintersection(entity as Arc, arc));
                        break;
                    case EntityType2.Line:
                        result.AddRange(LineArcIntersection(entity as Line, arc));
                        break;
                }
            }
            return result;
        }
        #endregion

        #region intersection between arc and ellipse
        public static List<VectorMe3> ArcEllipseIntersection(Arc arc, Ellipse ellipse)
        {
            List<VectorMe3> result = new List<VectorMe3>();
            Circle c = new Circle(arc.Center, arc.Radius);
            List<VectorMe3> list = CircleEllipseIntersection(c, ellipse);

            if (list.Count > 0)
            {
                foreach (VectorMe3 v in list)
                {
                    if (IsPointOnArc(arc, v))
                    {
                        result.Add(v);
                    }
                }
            }
            return result;
        }
        #endregion

        #region intersection between polyline and ellipse
        public static List<VectorMe3> PolylineEllipseIntersection(LwPolyline polyline, Ellipse ellipse)
        {

            List<VectorMe3> result = new List<VectorMe3>();

            foreach (EntityObject entity in polyline.Explode())
            {
                switch (entity.Type)
                {
                    case EntityType2.Arc:
                        result.AddRange(ArcEllipseIntersection(entity as Arc, ellipse));
                        break;
                    case EntityType2.Line:
                        result.AddRange(LineEllipseIntersection(entity as Line, ellipse));
                        break;

                }
            }
            return result;
        }
        #endregion

        #region intersection between two polyline
        public static List<VectorMe3> PolylinePolylineIntersection(LwPolyline polyline1, LwPolyline polyline2)
        {
            List<VectorMe3> result = new List<VectorMe3>();

            foreach (EntityObject entity in polyline1.Explode())
            {
                switch (entity.Type)
                {
                    case EntityType2.Arc:
                        result.AddRange(ArcPolylineIntersection(entity as Arc, polyline2));
                        break;
                    case EntityType2.Line:
                        result.AddRange(LinePolylineIntersection(entity as Line, polyline2));
                        break;
                }
            }
            return result;
        }
        #endregion


        public static Circle GetCircleWithTwoPoints(VectorMe3 firstPoint, VectorMe3 secondPoint)
        {
            double radius = firstPoint.DistanceFrom(secondPoint) / 2;
            double x = (secondPoint.X + firstPoint.X) / 2;
            double y = (secondPoint.Y + firstPoint.Y) / 2;
            return new Circle(new VectorMe3(x, y), radius);
        }
        public static Circle GetCircleWith3Points(VectorMe3 p1, VectorMe3 p2, VectorMe3 p3)
        {
            double x1 = (p1.X + p2.X) / 2;
            double y1 = (p1.Y + p2.Y) / 2;
            double dx1 = p2.X - p1.X;
            double dy1 = p2.Y - p1.Y;

            double x2 = (p2.X - p3.X) / 2;
            double y2 = (p2.Y - p3.Y) / 2;

            double dx2 = p3.X - p2.X;
            double dy2 = p3.Y - p2.Y;

            Line line1 = new Line(new VectorMe3(x1, y1), new VectorMe3(x1 - dy1, y1 - dx1));
            Line line2 = new Line(new VectorMe3(x2, y2), new VectorMe3(x2 - dy2, y2 - dx2));

            VectorMe3 center = LineLineIntersection(line1, line2, true);

            double dx = center.X - p1.X;
            double dy = center.Y - p1.Y;

            double radius = Math.Sqrt(dx * dx + dy * dy);

            return new Circle(center, radius);
        }

        public static Arc GetArcWithPoints(VectorMe3 p1, VectorMe3 p2, VectorMe3 p3)
        {
            double start, end;
            Arc result = new Arc();
            Circle c = GetCircleWith3Points(p1, p2, p3);
            if (c.Radius > 0)
            {
                if (DeterminePointOfLine(new Line(p1, p3), p2) < 0)
                {
                    start = LineAngle(c.Center, p3);
                    end = LineAngle(c.Center, p1);
                }
                else
                {
                    start = LineAngle(c.Center, p1);
                    end = LineAngle(c.Center, p3);
                }
                if (end < start)
                    end -= start;
                else
                    end += 360.0 - start;

                result = new Arc(c.Center, c.Radius, start, end);

            }
            return result;
        }

        public static double CopySing(double a, double b)
        {
            return a * Math.Sign(b);
        }

        public static Arc GetArcWith3Points(VectorMe3 p1, VectorMe3 p2, VectorMe3 p3)
        {
            double start, end;
            Arc result = new Arc();

            Circle c = GetCircleWith3Points(p1, p2, p3);

            if (c.Radius > 0)
            {
                if (DeterminePointOfLine(new Line(p1, p3), p2) < 0)
                {
                    start = LineAngle(c.Center, p3);
                    end = LineAngle(c.Center, p1);
                }
                else
                {
                    start = -LineAngle(c.Center, p1);
                    end = LineAngle(c.Center, p3);
                }

                if (end > start)
                    end -= start;
                else
                    end += 360.0 - start;

                result = new Arc(c.Center, c.Radius, start, end);


            }
            return result;
        }

        private static double DeterminePointOfLine(Line line, VectorMe3 v)
        {
            return (v.X - line.StartPoint.X) * (line.EndPoint.Y - line.StartPoint.Y) - (v.Y - line.StartPoint.Y) * (line.EndPoint.X - line.StartPoint.X);
        }

        public static LwPolyline PointToRect(VectorMe3 firstCorner, VectorMe3 secondCorner, out int direction)
        {
            double x = Math.Min(firstCorner.X, secondCorner.X);
            double y = Math.Min(firstCorner.Y, secondCorner.Y);

            double width = Math.Abs(secondCorner.X - firstCorner.X);
            double heigth = Math.Abs(secondCorner.Y - firstCorner.Y);

            double dx = secondCorner.X - firstCorner.X;

            List<LwPolylineVertex> vertexes = new List<LwPolylineVertex>();

            vertexes.Add(new LwPolylineVertex(x, y));
            vertexes.Add(new LwPolylineVertex(x + width, y));
            vertexes.Add(new LwPolylineVertex(x + width, y + heigth));
            vertexes.Add(new LwPolylineVertex(x, y + heigth));

            if (dx > 0) direction = 1;
            else if (dx < 0) direction = 2;
            else direction = -1;
            return new LwPolyline(vertexes, true);
        }

        public static LwPolyline GetPolygon(VectorMe3 center, VectorMe3 secondPoint, int sidesQty, int inscribed)
        {
            List<LwPolylineVertex> vertexes = new List<LwPolylineVertex>();
            double sides_angle = 360.0 / sidesQty;
            double radius = center.DistanceFrom(secondPoint);
            double lineaangle = LineAngle(center, secondPoint);

            if (inscribed == 1)
            {
                lineaangle -= sides_angle / 2.0;
                radius /= Math.Cos(sides_angle / 180.0 * Math.PI / 2.0);
            }

            for (int i = 0; i < sidesQty; i++)
            {
                double x = center.X + radius * Math.Cos(lineaangle / 180.0 * Math.PI);
                double y = center.Y + radius * Math.Sin(lineaangle / 180.0 * Math.PI);

                vertexes.Add(new LwPolylineVertex(x, y));
                lineaangle += sides_angle;

            }

            return new LwPolyline(vertexes, true);
        }



        public static Bitmap SetCursor(int index, float size, Color color)
        {
            Bitmap bmp = new Bitmap((int)size + 1, (int)size + 1);
            float cx = size / 2;
            float cy = size / 2;
            PointF[] points;
            using (Graphics gr = Graphics.FromImage(bmp))
            {
                gr.Clear(Color.Transparent);
                switch (index)
                {
                    case 0:// default
                        break;
                    case 1: // drawing cursor
                        points = new PointF[] {
                            new PointF(cx, 0),
                            new PointF(2*cx, cy),
                            new PointF(cx, 2* cy),
                            new PointF(0, cy)
                        };
                        gr.DrawLine(new Pen(color, 2.0f), points[0], points[2]);
                        gr.DrawLine(new Pen(color, 2.0f), points[1], points[3]);
                        break;
                    case 2:// editing cursor
                        points = new PointF[]
                        {
                            new PointF(1, 1),
                            new PointF(2 * cx - 1,1),
                            new PointF(2 * cx - 1, 2 * cy - 1),
                            new PointF(1, 2 * cy - 1)
                        };
                        gr.DrawPolygon(new Pen(color, 2.0f), points);
                        break;

                }
            }
            return bmp;

        }

        #region Distance point to Line
        public static double DistanceFromLine(Line line, VectorMe3 point, out VectorMe3 closest, bool IsEstended = false)
        {
            double x1 = line.StartPoint.X;
            double y1 = line.StartPoint.Y;

            double x2 = line.EndPoint.X;
            double y2 = line.EndPoint.Y;

            double x = point.X;
            double y = point.Y;

            double dx = x2 - x1;
            double dy = y2 - y1;

            if (dx == 0 && dy == 0)
            {
                closest = line.StartPoint;
                dx = x - x1;
                dy = y - y1;
                return Math.Sqrt(dx * dx + dy * dy);
            }

            double k = ((x - x1) * dx + (y - y1) * dy) / (dx * dx + dy * dy);

            closest = new VectorMe3(x1 + k * dx, y1 + k * dy);
            dx = x - closest.X;
            dy = y - closest.Y;

            if (!IsEstended)
            {
                if (k < 0)
                {
                    closest = new VectorMe3(x1, y1);
                    dx = x - x1;
                    dy = y - y1;
                }
                else if (k > 1)
                {
                    closest = new VectorMe3(x2, y2);
                    dx = x - x2;
                    dy = y - y2;

                }
            }

            return Math.Sqrt(dx * dx + dy * dy);
        }


        #endregion

        public static Arc GetArcWithCenterStartEnd(VectorMe3 center, VectorMe3 startPoint, VectorMe3 endPoint)
        {
            double start = LineAngle(center, startPoint);
            double end = LineAngle(center, endPoint);
            double radius = center.DistanceFrom(startPoint);

            if (end > start)
                end -= start;
            else
                end += 360.0 - start;

            return new Arc(center, radius, start, end);
        }
        public static Arc GetArcWithCenterStartAngle(VectorMe3 center, VectorMe3 startPoint, double angle)
        {
            double start = LineAngle(center, startPoint);
            double end = angle + start;
            double radius = center.DistanceFrom(startPoint);

            if (end > start)
                end -= start;
            else
                end += 360.0 - start;

            return new Arc(center, radius, start, end);
        }

        public static Arc GetArcWithCenterStartLength(VectorMe3 center, VectorMe3 startPoint, double length)
        {
            Arc arc = new();
            double start = LineAngle(center, startPoint);
            double radius = center.DistanceFrom(startPoint);

            if (length <= radius * 2)
            {
                double a = (2 * radius * radius - length * length) / (2 * radius * radius);
                double end = Math.Acos(a) * 180.0 / Math.PI;
                arc = new Arc(center, radius, start, end);
            }
            return arc;
        }

        public static Arc GetArcWithStartEndAngle(VectorMe3 startPoint, VectorMe3 endPoint, double angle)
        {
            Arc arc = new();

            double length = startPoint.DistanceFrom(endPoint);
            double radius = Math.Sqrt(length * length / (1 - Math.Cos(angle * Math.PI / 180.0)) / 2);

            if (length <= radius * 2)
            {
                double a = (180 - angle) / 2;
                a += LineAngle(startPoint, endPoint);
                double x = radius * Math.Cos(a * Math.PI / 180.0) + startPoint.X;
                double y = radius * Math.Sin(a * Math.PI / 180.0) + startPoint.Y;
                VectorMe3 center = new VectorMe3(x, y);

                double start = LineAngle(center, startPoint);
                double end = LineAngle(center, endPoint);

                if (end > start)
                    end -= start;
                else
                    end += 360.0 - start;

                arc = new Arc(center, radius, start, end);
            }


            return arc;
        }

        public static Arc GetArcWithStartEndRadius(VectorMe3 startPoint, VectorMe3 endPoint, double radius)
        {
            Arc arc = new();

            double l = startPoint.DistanceFrom(endPoint);

            if (l <= radius * 2)
            {
                double a = (2 * radius * radius - 1 - 1) / (2 * radius * radius);
                double angle = Math.Acos(a) * 180.0 / Math.PI;
                angle = (180.0 - angle) / 2;
                angle += LineAngle(startPoint, endPoint);


                double x = radius * Math.Cos(angle * Math.PI / 180.0) + startPoint.X;
                double y = radius * Math.Sin(angle * Math.PI / 180.0) + startPoint.Y;
                VectorMe3 center = new VectorMe3(x, y);

                double start = LineAngle(center, startPoint);
                double end = LineAngle(center, endPoint);

                if (end > start)
                    end -= start;
                else
                    end += 360.0 - start;

                arc = new Arc(center, radius, start, end);
            }


            return arc;
        }
        #region Distance point to circle
        public static double DistancePointToCircle(Circle circle, VectorMe3 point, out VectorMe3 pointOnCircle)
        {

            double d = point.DistanceFrom(circle.Center) - circle.Radius;
            double angle = LineAngle(point, circle.Center);

            double x = d * Math.Cos(angle * HelperClass.DegToRad) + point.X;
            double y = d * Math.Sin(angle * HelperClass.DegToRad) + point.Y;

            pointOnCircle = new VectorMe3(x, y);

            return point.DistanceFrom(pointOnCircle);
        }

        #endregion


        #region Distance point to arc

        public static double DistancePointToArc(Arc arc, VectorMe3 point, out VectorMe3 pointOrArc)
        {
            double d = point.DistanceFrom(arc.Center) - arc.Radius;
            double angle = LineAngle(point, arc.Center);

            double x = d * Math.Cos(angle * HelperClass.DegToRad) + point.X;
            double y = d * Math.Sin(angle * HelperClass.DegToRad) + point.Y;

            VectorMe3 result = new VectorMe3(x, y);

            //double r_angle = LineAngle(arc.Center, result);

            //(r_angle >= arc.StarAngle) && (r_angle <= (arc.StarAngle + arc.EndAngle))
            if (IsPointOnArc(arc, result))
            {
                //if (IsPointOnArc(arc, result)) {
                pointOrArc = result;
            }
            else
            {
                double dist1 = arc.StartPoint.DistanceFrom(point);
                double dist2 = arc.EndPoint.DistanceFrom(point);

                if (dist1 < dist2)
                {
                    d = dist1;
                    pointOrArc = arc.StartPoint;
                }
                else
                {
                    d = dist2;
                    pointOrArc = arc.EndPoint;
                }
            }
            return Math.Abs(d);
        }

        #endregion

        #region Distance point to LwPolyline
        public static double DistancePointToLwPolyline(LwPolyline polyline, VectorMe3 point, out VectorMe3 PointOnLwPolyline)
        {
            double result = double.MaxValue;
            PointOnLwPolyline = new VectorMe3();

            foreach (EntityObject entity in polyline.Explode())
            {
                switch (entity.Type)
                {
                    case EntityType2.Line:
                        double d = DistanceFromLine(entity as Line, point, out VectorMe3 v);
                        if (d < result)
                        {
                            PointOnLwPolyline = v;
                            result = d;
                        }
                        break;
                    case EntityType2.Arc:
                        d = DistancePointToArc(entity as Arc, point, out v);
                        if (d < result)
                        {
                            PointOnLwPolyline = v;
                            result = d;
                        }
                        break;

                }
            }
            return result;
        }
        #endregion

        #region Get entity index
        public static bool IsMouseOnEntity(List<EntityObject> entities, VectorMe3 mousePositiom, PointF[] cursor_Rect, out int index)
        {
            VectorMe3 poSegment = new VectorMe3();

            for (int i = 0; i < entities.Count; i++)
            {
                switch (entities[i].Type)
                {
                    case EntityType2.Arc:
                        double d = DistancePointToArc(entities[i] as Arc, mousePositiom, out poSegment);
                        break;
                    case EntityType2.Circle:
                        d = DistancePointToCircle(entities[i] as Circle, mousePositiom, out poSegment);
                        break;
                    case EntityType2.Ellipse:
                        break;
                    case EntityType2.Line:
                        d = DistanceFromLine(entities[i] as Line, mousePositiom, out poSegment);
                        break;
                    case EntityType2.LwPolyline:
                        d = DistancePointToLwPolyline(entities[i] as LwPolyline, mousePositiom, out poSegment);
                        break;
                    case EntityType2.Point:
                        poSegment = (entities[i] as Pointt).Position;
                        break;
                    case EntityType2.Text:
                        cursor_Rect = (entities[i] as Textt).RectangleF;
                        poSegment = mousePositiom;
                        break;
                }

                if (IsPointInPolyline(cursor_Rect, poSegment))
                {
                    if (entities[i].TypePredio == eEntidad.LoteText || entities[i].TypePredio == eEntidad.ManzanaText)
                    {
                        index = i;
                        //entities[i].eSelected(entities[i].Tag, null);                   
                        return true;
                    }
                }

            }
            index = -1;
            return false;

        }


        public static bool IsMouseOnEntityClick(List<EntityObject> entities, VectorMe3 mousePositiom, PointF[] cursor_Rect, out int index)
        {
            VectorMe3 poSegment = new VectorMe3();

            for (int i = 0; i < entities.Count; i++)
            {
                switch (entities[i].Type)
                {
                    case EntityType2.Arc:
                        double d = DistancePointToArc(entities[i] as Arc, mousePositiom, out poSegment);
                        break;
                    case EntityType2.Circle:
                        d = DistancePointToCircle(entities[i] as Circle, mousePositiom, out poSegment);
                        break;
                    case EntityType2.Ellipse:
                        break;
                    case EntityType2.Line:
                        d = DistanceFromLine(entities[i] as Line, mousePositiom, out poSegment);
                        break;
                    case EntityType2.LwPolyline:
                        d = DistancePointToLwPolyline(entities[i] as LwPolyline, mousePositiom, out poSegment);
                        break;
                    case EntityType2.Point:
                        poSegment = (entities[i] as Pointt).Position;
                        break;
                    case EntityType2.Text:
                        cursor_Rect = (entities[i] as Textt).RectangleF;
                        poSegment = mousePositiom;
                        break;
                }

                if (IsPointInPolyline(cursor_Rect, poSegment))
                {
                    index = i;
                    //entities[i].eSelected(entities[i].Tag, null);
                    return true;
                }

            }
            index = -1;
            return false;

        }
        #endregion

        #region Check if point is in polygon
        public static bool IsPointInPolyline(PointF[] rect, VectorMe3 point)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddPolygon(rect);
            return path.IsVisible(point.ToPointF);
        }
        public static bool IsPointInPolyline(PointF[] rect, VectorMe2 point)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddPolygon(rect);
            return path.IsVisible(point.ToPointF);
        }
        #endregion

        #region Check if point is on the ellipse
        public static bool IsPointOnEllipse(Ellipse ellipse, VectorMe3 point)
        {
            double fl1 = ellipse.FocalPoint1.DistanceFrom(point);
            double fl2 = ellipse.FocalPoint2.DistanceFrom(point);

            double a = ellipse.MajorAxis;
            double angle = ellipse.Center.AngleWith(point);
            double start = (ellipse.Rotation + ellipse.StartAngle) % 360.0;
            double end = start + ellipse.EndAngle;

            if (ellipse.IsFullEllipse)
            {
                return HelperClass.IsEqual(fl1 + fl2, 2 * a, 1e-10);
            }
            else if ((angle >= start) && (angle <= end))
            {
                if (HelperClass.IsEqual(fl1 + fl2, 2 * a, 1e-10))
                    return true;
                else
                    return false;
            }
            return false;
        }
        #endregion

        #region Check if a point is on the circle
        public static bool IsPointOnCircle(Circle circle, VectorMe3 point)
        {
            double length = circle.Center.DistanceFrom(point);
            return HelperClass.IsEqual(circle.Radius, length);
        }

        #endregion

        #region Check if a point is on the polyline
        public static bool IsPointOnPolyline(LwPolyline polyline, VectorMe3 point)
        {
            bool result = false; ;
            foreach (EntityObject entity in polyline.Explode())
            {
                switch (entity.Type)
                {
                    case EntityType2.Arc:
                        if (IsPointOnArc(entity as Arc, point))
                        {
                            result = true;
                            break;
                        }
                        break;
                    case EntityType2.Line:
                        if (IsPointOnLine(entity as Line, point))
                        {
                            result = true;
                            break;
                        }
                        break;

                }

            }
            return result;
        }
        #endregion

        #region Check if an arc is inside the polyline
        public static bool IsArcInsidePolyline(PointF[] rect, Arc arc)
        {
            bool result = true;
            foreach (LwPolylineVertex lw in arc.FitRectangle.Vertexes)
            {
                if (!IsPointInPolyline(rect, lw.Position))
                {
                    result = false;
                    break;
                }
            }
            return result;
        }
        #endregion


        #region Check if a circle is inside the polyline
        public static bool IsCircleInsidePolyline(PointF[] rect, Circle circle)
        {
            bool result = true;
            foreach (LwPolylineVertex lw in circle.Rectangle.Vertexes)
            {
                if (!IsPointInPolyline(rect, lw.Position))
                {
                    result = false;
                    break;
                }
            }
            return result;
        }
        #endregion

        #region Check if a line is inside the polyline
        public static bool IsLineInsidePolyline(PointF[] rect, Line line)
        {
            return IsPointInPolyline(rect, line.StartPoint) && IsPointInPolyline(rect, line.EndPoint);
        }
        #endregion


        #region Check if an ellipse is in inside the polyline
        public static bool IsEllipseInsidePolyline(PointF[] rect, Ellipse ellipse)
        {
            bool result = true;

            foreach (LwPolylineVertex lw in ellipse.FitRectangle.Vertexes)
            {
                if (IsPointInPolyline(rect, lw.Position))
                {
                    result = false;
                    break;
                }

            }
            return result;
        }
        #endregion

        #region Check if a polyline is inside the polyline
        public static bool IsPolylineInsidePolyline(PointF[] rect, LwPolyline polyline)
        {
            bool result = true;
            foreach (LwPolylineVertex lw in polyline.Vertexes)
            {
                if (!IsPointInPolyline(rect, lw.Position))
                {
                    result = false;
                    break;
                }
            }
            return result;

        }
        #endregion

        #region Validate a number
        public static bool IsNumber(double number)
        {
            return !double.IsNaN(number) && !double.IsInfinity(number);
        }

        public static bool IsNumber(float number)
        {
            return !double.IsNaN(number) && !double.IsInfinity(number);
        }
        #endregion

        #region Validate a vector 
        public static bool IsVector(VectorMe3 vector)
        {
            return IsNumber(vector.X) && IsNumber(vector.Y) && IsNumber(vector.Z);
        }
        public static bool IsVector(VectorMe2 vector)
        {
            return IsNumber(vector.X) && IsNumber(vector.Y);
        }
        #endregion

        #region Modify1 Selecction

        public static void Modify1Selection(int modifyIndex, List<EntityObject> entities, VectorMe3 fromPoint, VectorMe3 toPoint, bool flags = false)
        {
            for (int i = 0; i < entities.Count; i++)
            {
                if (entities[i].IsSelected)
                {
                    switch (modifyIndex)
                    {
                        case 0://Copy
                            entities.Add(entities[i].CopyOrMove(fromPoint, toPoint) as EntityObject);
                            break;
                        case 1://Move
                            entities[i] = entities[i].CopyOrMove(fromPoint, toPoint) as EntityObject;
                            entities[i].DeSelect();
                            break;
                        case 2: // Rotate
                            entities[i] = entities[i].Rotate2D(fromPoint, fromPoint.AngleWith(toPoint)) as EntityObject;
                            entities[i].DeSelect();
                            break;
                        case 3://Mirror
                            EntityObject entity = entities[i].Mirror2D(fromPoint, toPoint) as EntityObject;

                            if (flags)
                            {
                                entities[i] = (EntityObject)entity.Clone();
                            }
                            else
                            {
                                entities.Add(entity);
                            }
                            entities[i].DeSelect();
                            break;
                        case 4://Scale
                            entities[i] = entities[i].Scale(fromPoint, fromPoint.DistanceFrom(toPoint)) as EntityObject;
                            entities[i].DeSelect();
                            break;
                    }
                }
            }
        }

        #endregion






        #region Select Window
        public static void SelectWindow(List<EntityObject> entities, VectorMe3 firstCorner, VectorMe3 secondCorner)
        {
            LwPolyline rect = PointToRect(firstCorner, secondCorner, out int direction);
            List<PointF> window = new List<PointF>();
            List<VectorMe3> intersection;
            foreach (LwPolylineVertex lwp in rect.Vertexes)
            {
                window.Add(lwp.Position.ToPointF);
            }

            switch (direction)
            {
                case 1://left to rigth selection
                    foreach (EntityObject entity in entities)
                    {
                        switch (entity.Type)
                        {
                            case EntityType2.Arc:
                                if (IsArcInsidePolyline(window.ToArray(), entity as Arc))
                                {
                                    entity.Select();
                                }
                                break;
                            case EntityType2.Circle:
                                if (IsCircleInsidePolyline(window.ToArray(), entity as Circle))
                                {
                                    entity.Select();
                                }
                                break;
                            case EntityType2.Ellipse:
                                if (IsEllipseInsidePolyline(window.ToArray(), entity as Ellipse))
                                {
                                    entity.Select();
                                }
                                break;
                            case EntityType2.Line:
                                if (IsLineInsidePolyline(window.ToArray(), entity as Line))
                                {
                                    entity.Select();
                                }
                                break;
                            case EntityType2.LwPolyline:
                                if (IsPolylineInsidePolyline(window.ToArray(), entity as LwPolyline))
                                {
                                    entity.Select();
                                }
                                break;
                            case EntityType2.Point:
                                if (IsPointInPolyline(window.ToArray(), (entity as Pointt).Position))
                                {
                                    entity.Select();
                                }
                                break;
                            case EntityType2.Text:
                                if (IsPolylineInsidePolyline(window.ToArray(), (entity as Textt).Rectangle))
                                {
                                    entity.Select();
                                }
                                break;
                        }
                    }
                    break;
                case 2://rigth to left selection
                    foreach (EntityObject entity in entities)
                    {
                        switch (entity.Type)
                        {
                            case EntityType2.Arc:
                                intersection = ArcPolylineIntersection(entity as Arc, rect);
                                if ((intersection.Count > 0) || IsArcInsidePolyline(window.ToArray(), entity as Arc))
                                {
                                    entity.Select();
                                }
                                break;
                            case EntityType2.Ellipse:
                                intersection = PolylineEllipseIntersection(rect, entity as Ellipse);
                                if ((intersection.Count > 0) || IsEllipseInsidePolyline(window.ToArray(), entity as Ellipse))
                                {
                                    entity.Select();
                                }
                                break;
                            case EntityType2.Circle:
                                intersection = CirclePolylineIntersection(entity as Circle, rect);
                                if ((intersection.Count > 0) || IsCircleInsidePolyline(window.ToArray(), entity as Circle))
                                {
                                    entity.Select();
                                }
                                break;
                            case EntityType2.Line:
                                intersection = LinePolylineIntersection(entity as Line, rect);
                                if ((intersection.Count > 0) || IsLineInsidePolyline(window.ToArray(), entity as Line))
                                {
                                    entity.Select();
                                }
                                break;
                            case EntityType2.LwPolyline:
                                intersection = PolylinePolylineIntersection(entity as LwPolyline, rect);
                                if ((intersection.Count > 0) || IsPolylineInsidePolyline(window.ToArray(), entity as LwPolyline))
                                {
                                    entity.Select();
                                }
                                break;
                            case EntityType2.Point:
                                if (IsPointInPolyline(window.ToArray(), (entity as Pointt).Position))
                                {
                                    entity.Select();
                                }
                                break;
                            case EntityType2.Text:
                                intersection = PolylinePolylineIntersection(rect, (entity as Textt).Rectangle);
                                if ((intersection.Count > 0) || IsPolylineInsidePolyline(window.ToArray(), (entity as Textt).Rectangle))
                                {
                                    entity.Select();
                                }
                                break;
                        }
                    }
                    break;
            }


        }


        #endregion


        #region Delete an object
        public static void Delete(List<EntityObject> entities)
        {
            for (int i = 0; i < entities.Count; i++)
            {
                if (entities[i].IsSelected)
                {
                    entities.RemoveAt(i);
                    i--;
                }
            }
        }
        #endregion

    }

}
