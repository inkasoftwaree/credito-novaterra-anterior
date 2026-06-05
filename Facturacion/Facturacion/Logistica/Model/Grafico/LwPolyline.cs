using System.Drawing.Drawing2D;

using Logistica.Helper.Grafico;

namespace Logistica.Model.Grafico
{
    [Flags]
    public enum PolylineTypeFlag
    {
        OpenLwPolyline = 0,
        CloseLwPolyline = 1
    }
    public class LwPolyline : EntityObject
    {
        private List<LwPolylineVertex> vertexes;
        private PolylineTypeFlag flags;
        private double thickness;



        public LwPolyline() : this(new List<LwPolylineVertex>(), false) { }

        public LwPolyline(List<LwPolylineVertex> vertexes, bool isClosed) : base(EntityType2.LwPolyline)
        {
            if (vertexes == null)
            {
                throw new ArgumentNullException(nameof(vertexes));
            }
            this.vertexes = vertexes; ;
            this.flags = isClosed ? PolylineTypeFlag.CloseLwPolyline : PolylineTypeFlag.OpenLwPolyline;
            this.thickness = 0.0;
        }
        public List<LwPolylineVertex> Vertexes
        {
            get { return vertexes; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(vertexes));

                this.vertexes = value;
            }
        }



        public List<EntityObject> Explode()
        {
            List<EntityObject> entities = new List<EntityObject>();
            int index = 0;
            foreach (LwPolylineVertex vertex in this.vertexes)
            {
                double bulge = vertex.Bulge;
                VectorMe2 p1, p2;
                if (index == this.vertexes.Count - 1)
                {
                    if (!this.IsClosed)
                    {
                        break;
                    }
                    p1 = new VectorMe2(vertex.Position.X, vertex.Position.Y);
                    p2 = new VectorMe2(this.vertexes[0].Position.X, this.vertexes[0].Position.Y);
                }
                else
                {
                    p1 = new VectorMe2(vertex.Position.X, vertex.Position.Y);
                    p2 = new VectorMe2(this.vertexes[index + 1].Position.X, this.vertexes[index + 1].Position.Y);
                }

                if (HelperClass.IsZero(bulge))
                {
                    entities.Add(new Line
                    {
                        StartPoint = new VectorMe3(p1.X, p1.Y),
                        EndPoint = new VectorMe3(p2.X, p2.Y),
                        Thickness = this.thickness,
                        Color = this.Color

                    });
                }
                else
                {
                    double theta = 4 * Math.Atan(Math.Abs(bulge));
                    double c = p1.DistanceFrom(p2);
                    double r = c / 2 / Math.Sin(theta / 2);

                    if (HelperClass.IsZero(r))
                    {
                        entities.Add(new Line
                        {
                            StartPoint = new VectorMe3(p1.X, p1.Y),
                            EndPoint = new VectorMe3(p2.X, p2.Y),
                            Thickness = this.thickness,
                            Color = this.Color
                        });
                    }
                    else
                    {
                        double gama = (Math.PI - theta) / 2;
                        double phi = p1.AngleWith(p2) + Math.Sign(bulge) * gama;
                        VectorMe2 center = new VectorMe2(p1.X + r * Math.Cos(phi), p1.Y + r * Math.Sin(phi));

                        double startAngle, endAngle;

                        if (bulge > 0)
                        {
                            startAngle = VectorMe2.Angle(p1 - center) * HelperClass.DegToRad;
                            endAngle = startAngle + theta * HelperClass.DegToRad;
                        }
                        else
                        {
                            endAngle = VectorMe2.Angle(p1 - center) * HelperClass.DegToRad;
                            startAngle = endAngle - theta * HelperClass.DegToRad;
                        }

                        entities.Add(new Arc
                        {
                            Center = new VectorMe3(center.X, center.Y),
                            Radius = r,
                            StarAngle = startAngle,
                            EndAngle = endAngle,
                            Thickness = this.thickness,
                            Color = this.Color
                        });

                    }


                }
                index++;
            }
            return entities;
        }

        public GraphicsPath GraphicsPath
        {
            get
            {
                PointF pointStart = this.PointStart;
                float xMove = pointStart.X;
                float yMove = pointStart.Y;
                int length = this.vertexes.Count;
                PointF[] pointFs = new PointF[length];
                List<byte> typesLst = new();

                for (int i = 0; i < length; i++)
                {
                    PointF p = this.vertexes[i].Position.ToPointF;
                    p.X = p.X + xMove;
                    p.Y = p.Y + yMove;
                    pointFs[i] = p;
                }

                for (int i = 0; i < length; i++)
                {
                    if (i == 0)
                        typesLst.Add(0);
                    else
                        typesLst.Add(1);
                }

                return new GraphicsPath(pointFs.ToArray(), typesLst.ToArray());

            }
        }
        public List<VectorMe2> PolygonalVertexex(int num)
        {
            List<VectorMe2> tempVertexes = new List<VectorMe2>();
            int counter = 0;

            foreach (LwPolylineVertex vertex in this.vertexes)
            {
                double bulge = vertex.Bulge;
                VectorMe2 p1, p2;

                if (counter == this.vertexes.Count - 1)
                {
                    p1 = new VectorMe2(vertex.Position.X, vertex.Position.Y);
                    if (!this.IsClosed)
                    {
                        tempVertexes.Add(p1);
                        continue;
                    }
                    p2 = new VectorMe2(this.vertexes[0].Position.X, this.vertexes[0].Position.Y);
                }
                else
                {
                    p1 = new VectorMe2(vertex.Position.X, vertex.Position.Y);
                    p2 = new VectorMe2(this.vertexes[counter + 1].Position.X, this.vertexes[counter + 1].Position.Y);
                }
                if (!p1.Equals(p2))
                {
                    if (HelperClass.IsZero(bulge) || num == 0)
                    {
                        tempVertexes.Add(p1);
                    }
                    else
                    {
                        double c = p1.DistanceFrom(p2);
                        if (c >= 0.001)
                        {
                            double s = (c / 2) * Math.Abs(bulge);
                            double r = ((c / 2) * (c / 2) + s * s) / (2 * s);
                            double theta = 4 * Math.Atan(Math.Abs(bulge));
                            double gama = (Math.PI - theta) / 2;
                            double phi = VectorMe2.Angle(p1, p2) + Math.Sign(bulge) * gama;
                            VectorMe2 center = new VectorMe2(p1.X + r * Math.Cos(phi), p1.Y + r * Math.Sin(phi));

                            VectorMe2 a1 = p1 - center;
                            double angle = Math.Sign(bulge) * theta / (num + 1);
                            tempVertexes.Add(p1);
                            VectorMe2 pPoint = p1;
                            for (int i = 0; i <= num; i++)
                            {
                                VectorMe2 cPoint = new VectorMe2();
                                cPoint.X = center.X + Math.Cos(i * angle) * a1.X - Math.Sin(i * angle) * a1.Y;
                                cPoint.Y = center.Y + Math.Sin(i * angle) * a1.X + Math.Cos(i * angle) * a1.Y;

                                if (!cPoint.Equals(pPoint) && !cPoint.Equals(p2))
                                {
                                    tempVertexes.Add(cPoint);
                                    pPoint = cPoint;
                                }
                            }
                        }
                        else
                        {
                            tempVertexes.Add(p1);
                        }
                    }
                }
                counter++;
            }

            return tempVertexes;
        }



        public double Area
        {
            get
            {
                int length = this.PolygonalVertexex(3).Count();
                VectorMe2[] points = new VectorMe2[length + 1];
                this.PolygonalVertexex(3).CopyTo(points, 0);
                points[length] = points[0];

                double result = 0;

                for (int i = 0; i < length; i++)
                {
                    result += (points[i + 1].X - points[i].X) * (points[i + 1].Y + points[i].Y) / 2;

                }

                //double XY = 0; double YX = 0;
                //for (int i = 0; i < length - 1; i++)
                //{
                //    XY = XY + points[i].X * points[i + 1].Y;
                //    YX = YX + points[i].Y * points[i + 1].X;
                //}

                //return Math.Abs((XY - YX) / 2);
                return Math.Abs(result);
            }
        }



        public VectorMe3 Center
        {
            get
            {
                int length = this.PolygonalVertexex(3).Count();
                VectorMe2[] points = new VectorMe2[length + 1];
                this.PolygonalVertexex(3).CopyTo(points, 0);
                points[length] = points[0];

                double X = 0, Y = 0, factor;

                for (int i = 0; i < length; i++)
                {
                    factor = points[i].X * points[i + 1].Y - points[i].Y * points[i + 1].X;
                    X += (points[i].X + points[i + 1].X) * factor;
                    Y += (points[i].Y + points[i + 1].Y) * factor;
                }

                X /= (6 * this.Area);
                Y /= (6 * this.Area);

                if (X < 0)
                {
                    X = -X;
                    Y = -Y;
                }
                return new VectorMe3(X, Y);
            }

        }


        public override object CopyOrMove(VectorMe3 fromPoint, VectorMe3 toPoint)
        {
            List<LwPolylineVertex> vertex = new List<LwPolylineVertex>();

            foreach (LwPolylineVertex lw in this.vertexes)
            {
                LwPolylineVertex lv = new LwPolylineVertex
                {
                    Position = lw.Position.CopyOrMove(fromPoint.ToVectorMe2, toPoint.ToVectorMe2),
                    Bulge = lw.Bulge
                };
                vertex.Add(lv);
            }
            return new LwPolyline
            {
                Vertexes = vertex,
                Flags = this.flags,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }


        public override object Mirror2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            List<LwPolylineVertex> vertex = new List<LwPolylineVertex>();

            foreach (LwPolylineVertex lw in this.vertexes)
            {
                LwPolylineVertex lv = new LwPolylineVertex
                {
                    Position = lw.Position.Mirror2D(basePoint, targetPoint),
                    Bulge = lw.Bulge
                };
                vertex.Add(lv);
            }
            return new LwPolyline
            {
                Vertexes = vertex,
                Flags = this.flags,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }
        public override object Scale(VectorMe3 basePoint, double value)
        {
            List<LwPolylineVertex> vertex = new List<LwPolylineVertex>();

            foreach (LwPolylineVertex lw in this.vertexes)
            {
                LwPolylineVertex lv = new LwPolylineVertex
                {
                    Position = lw.Position.Scale(basePoint, value),
                    Bulge = lw.Bulge
                };
                vertex.Add(lv);
            }
            return new LwPolyline
            {
                Vertexes = vertex,
                Flags = this.flags,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }


        public override object LinearArray2D(int horizontalQty, int verticalQty, double horizontalDistance, double verticalDistance, int direcction)
        {
            LwPolyline[] polylines = new LwPolyline[horizontalQty * verticalQty];
            int counter = 0;
            HelperClass.Direction(direcction, out int h, out int v);

            double y = this.vertexes[0].Position.Y;
            EntityObject polyline = this;

            for (int i = 0; i < horizontalQty; i++)
            {
                double x = this.vertexes[0].Position.X;

                for (int j = 0; j < verticalQty; j++)
                {
                    VectorMe3 v0 = this.vertexes[0].Position.ToVectorMe3;
                    VectorMe3 c = new VectorMe3(x, y);
                    if (!v0.Equals(c))
                    {
                        polylines[counter] = polyline.CopyOrMove(v0, c) as LwPolyline;
                    }
                    x += horizontalDistance * h;
                    counter++;
                }
                y += verticalDistance * v;
            }
            return polylines;
        }


        public override object Clone()
        {
            List<LwPolylineVertex> vertexes_copy = new List<LwPolylineVertex>();

            foreach (LwPolylineVertex vertex in this.vertexes)
            {
                vertexes_copy.Add((LwPolylineVertex)vertex.Clone());
            }
            return new LwPolyline
            {
                Vertexes = vertexes_copy,
                Flags = this.flags,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }


        internal PolylineTypeFlag Flags
        {
            get { return this.flags; }
            set
            {
                this.flags = value;
            }
        }

        public override object Rotate2D(VectorMe3 basePoint, VectorMe3 targetPoint)
        {
            List<LwPolylineVertex> vertex = new List<LwPolylineVertex>();
            foreach (LwPolylineVertex lw in this.vertexes)
            {
                LwPolylineVertex lv = new LwPolylineVertex
                {
                    Position = lw.Position.Rotate2D(basePoint, targetPoint),
                    Bulge = lw.Bulge
                };
                vertex.Add(lv);
            }
            return new LwPolyline
            {
                Vertexes = vertex,
                Flags = this.flags,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };

        }

        public override object Rotate2D(VectorMe3 basePoint, double angle)
        {
            List<LwPolylineVertex> vertex = new List<LwPolylineVertex>();
            foreach (LwPolylineVertex lw in this.vertexes)
            {
                LwPolylineVertex lv = new LwPolylineVertex
                {
                    Position = lw.Position.Rotate2D(basePoint, angle),
                    Bulge = lw.Bulge
                };
                vertex.Add(lv);
            }
            return new LwPolyline
            {
                Vertexes = vertex,
                Flags = this.flags,
                Thickness = this.thickness,
                IsVisible = this.isVisible,
                Color = this.Color,
            };
        }

        public bool IsClosed
        {
            get
            {
                return (this.flags & PolylineTypeFlag.CloseLwPolyline) == PolylineTypeFlag.CloseLwPolyline;
            }
            set
            {
                this.flags = value ? PolylineTypeFlag.CloseLwPolyline : PolylineTypeFlag.OpenLwPolyline;
            }
        }

        public double Thickness
        {
            get { return thickness; }
            set { thickness = value; }
        }




        //private VectorMe3 position;





    }
}
