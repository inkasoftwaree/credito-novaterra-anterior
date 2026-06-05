using System.Drawing.Drawing2D;

using Logistica.Model.Grafico;

namespace Logistica.Helper.Grafico
{
    public static class GraphicsExtension
    {
        private static float Height;
        private static float XScroll;
        private static float YScroll;
        private static float ScaleFactor;
        private static Pen extpen = new Pen(Color.Gray, 0);
        public static void SetParameter(this Graphics g, float xScroll, float yScroll, float scaleFactor, float heigth)
        {

            XScroll = xScroll;
            YScroll = yScroll;
            ScaleFactor = scaleFactor;
            Height = heigth;
            extpen.DashPattern = new float[] { 1.5f / scaleFactor, 2.0f / scaleFactor };
        }

        public static void SetTransform(this Graphics g)
        {
            g.PageUnit = GraphicsUnit.Millimeter;
            g.TranslateTransform(0, Height);
            g.ScaleTransform(ScaleFactor, -ScaleFactor);
            g.TranslateTransform(-XScroll / ScaleFactor, YScroll / ScaleFactor);
        }

        public static void DrawPoint(this Graphics g, Pen pen, Pointt point)
        {
            g.SetTransform();
            PointF p = point.Position.ToPointF;
            if (!point.IsSelected)
                g.DrawEllipse(pen, p.X - 1, p.Y - 1, 2, 2);
            else
                g.DrawEllipse(extpen, p.X - 1, p.Y - 1, 2, 2);
            g.ResetTransform();
        }

        public static void DrawPath2(this Graphics g, GraphicsPath path, Pen pen, SolidBrush brush)
        {
            g.SetTransform();
            g.FillPath(brush, path);          
            g.DrawPath(pen, path);
            g.ResetTransform();
        }


        public static void DrawLine(this Graphics g, Pen pen, Line line)
        {
            g.SetTransform();
            if (!line.IsSelected)
                g.DrawLine(pen, line.StartPoint.ToPointF, line.EndPoint.ToPointF);
            else
                g.DrawLine(extpen, line.StartPoint.ToPointF, line.EndPoint.ToPointF);
            g.ResetTransform();
        }



        public static void DrawCircle(this Graphics g, Pen pen, Circle circle)
        {
            float x = (float)(circle.Center.X - circle.Radius);
            float y = (float)(circle.Center.Y - circle.Radius);
            float d = (float)circle.Diameter;


            g.SetTransform();
            if (!circle.IsSelected)
                g.DrawEllipse(pen, x, y, d, d);
            else
                g.DrawEllipse(extpen, x, y, d, d);
            g.ResetTransform();
        }
        public static void DrawEllipse(this Graphics g, Pen pen, Ellipse ellipse)
        {
            //g.DrawPoint(new Pen(Color.Red, 0), new Pointt(ellipse.FocalPoint1));
            //g.DrawPoint(new Pen(Color.Red, 0), new Pointt(ellipse.FocalPoint2));

            //foreach (VectorMe3 v in ellipse.BoundingPoints())
            //    g.DrawPoint(new Pen(Color.Red), new Pointt(v));



            g.SetTransform();
            g.TranslateTransform(ellipse.Center.ToPointF.X, ellipse.Center.ToPointF.Y);
            g.RotateTransform((float)ellipse.Rotation);
            if (!ellipse.IsSelected)
                g.DrawEllipse(pen, -(float)ellipse.MajorAxis, -(float)ellipse.MinorAxis, (float)ellipse.MajorAxis * 2, (float)ellipse.MinorAxis * 2);
            else
                g.DrawEllipse(extpen, -(float)ellipse.MajorAxis, -(float)ellipse.MinorAxis, (float)ellipse.MajorAxis * 2, (float)ellipse.MinorAxis * 2);

            g.ResetTransform();
        }

        public static void DrawEllipticalArc(this Graphics g, Pen pen, Ellipse ellipse)
        {
            try
            {
                g.SetTransform();
                g.TranslateTransform(ellipse.Center.ToPointF.X, ellipse.Center.ToPointF.Y);
                g.RotateTransform((float)ellipse.Rotation);
                RectangleF rect = new RectangleF(-(float)ellipse.MajorAxis, -(float)ellipse.MinorAxis, (float)ellipse.MajorAxis * 2, (float)ellipse.MinorAxis * 2);

                if (!ellipse.IsSelected)
                    g.DrawArc(pen, rect, (float)ellipse.StartAngle, (float)ellipse.EndAngle);
                else
                    g.DrawArc(extpen, rect, (float)ellipse.StartAngle, (float)ellipse.EndAngle);
                g.ResetTransform();
            }
            catch { }
        }
        public static void DrawArc(this Graphics g, Pen pen, Arc arc)
        {
            float x = (float)(arc.Center.X - arc.Radius);
            float y = (float)(arc.Center.Y - arc.Radius);
            float d = (float)arc.Diameter;

            RectangleF rect = new RectangleF(x, y, d, d);

            g.SetTransform();
            try
            {
                if (!arc.IsSelected)
                    g.DrawArc(pen, rect, (float)arc.StarAngle, (float)arc.EndAngle);
                else
                    g.DrawArc(extpen, rect, (float)arc.StarAngle, (float)arc.EndAngle);
            }
            catch { }

            g.ResetTransform();
        }
        public static void DrawLwPolyline(this Graphics g, Pen pen, LwPolyline polyline)
        {
            foreach (EntityObject entity in polyline.Explode())
            {
                //g.DrawPoint(new Pen(Color.Red, 0), new Pointt(polyline.Center));

                if (!polyline.IsSelected)
                    g.DrawEntity(pen, entity);
                else
                    g.DrawEntity(extpen, entity);
            }


            //PointF[] vertexes = new PointF[polyline.Vertexes.Count];
            //if (polyline.IsClosed)
            //{
            //    vertexes = new PointF[polyline.Vertexes.Count + 1];
            //    vertexes[polyline.Vertexes.Count] = polyline.Vertexes[0].Position.ToPointF;
            //}
            //for (int i = 0; i < polyline.Vertexes.Count; i++)
            //{

            //    vertexes[i] = polyline.Vertexes[i].Position.ToPointF;
            //}
            //g.SetTransform();
            //if (!polyline.IsSelected)
            //    g.DrawLines(pen, vertexes);
            //else
            //    g.DrawLines(extpen, vertexes);           
            //g.ResetTransform();
        }


        public static void DrawEntity(this Graphics g, Pen pen, EntityObject entity)
        {
            SolidBrush brush = new SolidBrush(Color.WhiteSmoke);
            if (entity != null)
                switch (entity.Type)
                {

                    case EntityType2.Arc:
                        g.DrawArc(pen, entity as Arc);
                        break;
                    case EntityType2.Ellipse:
                        if ((entity as Ellipse).IsFullEllipse)
                            g.DrawEllipse(pen, entity as Ellipse);
                        else
                            g.DrawEllipticalArc(pen, entity as Ellipse);
                        break;
                    case EntityType2.Circle:
                        g.DrawCircle(pen, entity as Circle);
                        break;
                    case EntityType2.Line:
                        g.DrawLine(pen, entity as Line);
                        break;
                    case EntityType2.LwPolyline:
                        GraphicsPath path = (entity as LwPolyline).GraphicsPath;
                        if (entity.Penn != null)
                            pen = entity.Penn;
                        if (entity.Brushh != null)
                            brush = entity.Brushh;
                        g.DrawPath2(path, pen, brush);
                        //g.DrawLwPolyline(pen, entity as LwPolyline);
                        break;
                    case EntityType2.Point:
                        g.DrawPoint(pen, entity as Pointt);
                        break;
                    case EntityType2.Text:
                        g.DrawText(pen, entity as Textt);
                        break;
                    default: break;
                }

        }


        public static void DrawEntity2(this Graphics g, EntityObject entity)
        {
            if (entity != null)
                switch (entity.Type)
                {
                    case EntityType2.LwPolyline:
                        GraphicsPath path = (entity as LwPolyline).GraphicsPath;
                        g.DrawPath2(path, entity.Penn, entity.Brushh);
                        //g.DrawLwPolyline(pen, entity as LwPolyline);
                        break;
                    case EntityType2.Text:
                        g.DrawText(entity.Penn, entity as Textt);
                        break;
                    default: break;
                }

        }

        public static void FillLwPolyline(this Graphics g, SolidBrush brush, LwPolyline polyline)
        {
            List<PointF> list = new List<PointF>();
            foreach (LwPolylineVertex lpw in polyline.Vertexes)
            {
                list.Add(lpw.Position.ToPointF);
            }
            g.SetTransform();
            g.FillPolygon(brush, list.ToArray());
            g.ResetTransform();
        }

        #region Draw Text
        public static void DrawText(this Graphics g, Pen pen, Textt text)
        {
            //g.PageUnit = GraphicsUnit.Millimeter;
            //g.TranslateTransform(0, Height);
            //g.ScaleTransform(ScaleFactor, -ScaleFactor);
            //g.TranslateTransform(-XScroll / ScaleFactor, YScroll / ScaleFactor);

            try
            {
                SolidBrush brush = new SolidBrush(pen.Color);
                SolidBrush brush1 = new SolidBrush(extpen.Color);

                //g.DrawLwPolyline(new Pen(Color.Black, 0), text.Rectangle);

                float rotate = -(float)Math.Abs(text.Rotation % 360.0);
                VectorMe3 p = text.Position * ScaleFactor;

                g.PageUnit = GraphicsUnit.Millimeter;
                g.ScaleTransform(ScaleFactor, ScaleFactor);
                g.RotateTransform(rotate);
                g.TranslateTransform((float)p.X - XScroll, Height - (float)p.Y - YScroll, MatrixOrder.Append);

                float[] _x = { 0, -text.Size.Width / 2, -text.Size.Width };
                float[] _y = { 0, -text.Size.Height / 2, -text.Size.Height };

                int i = (int)text.Alignment % 3;
                int j = (int)Math.Truncate((int)text.Alignment / 3.0);

                if (!text.IsSelected)
                    g.DrawString(text.Value, text.Font, brush, _x[i], _y[j]);
                else
                    g.DrawString(text.Value, text.Font, brush1, _x[i], _y[j]);

               g.ResetTransform();
            }
            catch { }

        }
        //public static void DrawText2(this Graphics g, string str, Font font, Brush brush, PointF[] points, float xSuma = -5, float ySuma = 0)
        //{

        //    float y = points.Max(x => x.Y);
        //    PointF point = point = points.FirstOrDefault(x => x.Y == y);
        //    float _avgX = points.Sum(o => o.X) / points.Count();
        //    float _avgY = points.Sum(o => o.Y) / points.Count();

        //    //SizeF _textSize = g.MeasureString(str, font);

        //    g.SetTransform();
        //    g.ScaleTransform(1, -1);
        //    g.DrawString(str, font, brush, new RectangleF(point.X + xSuma, -(point.Y + ySuma), 10, 10));
        //    g.ResetTransform();
        //}
        #endregion

        #region Extended of modify
        public static void ExtendedOfModify(this Graphics g, Pen pen, int modifyIndex, List<EntityObject> entities, VectorMe3 fromPoint, VectorMe3 toPoint)
        {
            g.DrawLine(pen, new Line(fromPoint, toPoint));

            for (int i = 0; i < entities.Count; i++)
            {
                if (entities[i].IsSelected)
                {
                    switch (modifyIndex)
                    {
                        case 0://copy
                        case 1://move
                            g.DrawEntity(pen, entities[i].CopyOrMove(fromPoint, toPoint) as EntityObject);
                            break;
                        case 2://Rotate
                            g.DrawEntity(pen, entities[i].Rotate2D(fromPoint, fromPoint.AngleWith(toPoint)) as EntityObject);
                            break;
                        case 3:// Mirror
                            g.DrawEntity(pen, entities[i].Mirror2D(fromPoint, toPoint) as EntityObject);
                            break;
                        case 4: // Scale
                            g.DrawEntity(pen, entities[i].Scale(fromPoint, fromPoint.DistanceFrom(toPoint)) as EntityObject);
                            break;
                    }


                }
            }
        }

        #endregion

    }
}
