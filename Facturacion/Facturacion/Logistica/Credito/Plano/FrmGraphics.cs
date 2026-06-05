using Logistica.Helper.Grafico;
using Logistica.Model.Grafico;

namespace Logistica.Credito.Plano
{
    public partial class FrmGraphics : Form
    {
        public static class eEntidad
        {
            public const int ManzanaLote = 1;
            public const int ManzanaJardin = 2;
            public const int ManzanaMercado = 3;
            public const int ManzanaColegio = 4;
            public const int ManzanaUniversidad = 5;

            public const int ManzanaText = 10;
            public const int Lote = 11;
            public const int LoteText = 12;




        }

        #region Variable

        //Bolean
        private bool active_drawing = false;
        private bool active_zoom = false;
        private bool active_pan = false;
        private bool active_modify = false;
        private bool active_selection = true;
        private bool selectWindow = false;

        // List
        //private List<Pointt> puntos = new List<Pointt>();
        //private List<Line> lines = new List<Line>();
        //private List<Circle> circles = new List<Circle>();
        //private List<Ellipse> ellipses = new List<Ellipse>();
        //private List<Arc> arcs = new List<Arc>();
        //private List<LwPolyline> polylines = new List<LwPolyline>();
        private List<EntityObject> entities = new List<EntityObject>();
        private List<Ellipse> tempEllipse = new List<Ellipse>();

        //Vector
        private VectorMe3 currentPosition;
        private VectorMe3 firstPoint = VectorMe3.NaN;
        private VectorMe3 secondPoint;
        private VectorMe3 panPoint;
        private VectorMe3 thirdPoint;
        private VectorMe3 fourthPoint;


        // System Point
        private Point firstCorner;
        private Point startLocation;
        private PointF pointMin;
        // Object
        private LwPolyline tempPolyline = new LwPolyline();

        // Int
        private int DrawIndex = -1;
        private int Modify1Index = -1;
        private int entityIndex = -1;
        private int AnnotateIndex = -1;

        private int ClickNum = 1;
        private int zoomClick = 1;
        private int cursorIndex = 0;
        private int direction;
        private int sidesQty = 5;
        private int inscribed = 0;


        //Float
        private float XsScroll;
        private float YsScroll;

        private float x1, y1, x2, y2;
        private float ScaleFactor = 1.0f;

        private float cursorSize = 0;
        public float edit_cursorSize = 2.5f;
        public float draw_cursorSize = 15.0f;


        // base size drawing
        private SizeF drawingSize = new SizeF(297, 210);
        public string Value1 = "0", Value2 = "0", Value3 = "0", Value4 = "0";
        public bool Value5;


        public Textt tempText = new("");


        #endregion Variable

        #region Zoom Window
        private void SetZoomWin(Point firstCorner, Point secondCorner)
        {
            VectorMe3 p1 = PointToCartesian(firstCorner);
            VectorMe3 p2 = PointToCartesian(secondCorner);

            float minX = Math.Min(p1.ToPointF.X, p2.ToPointF.X);
            float minY = Math.Min(p1.ToPointF.Y, p2.ToPointF.Y);

            float w = Math.Abs(firstCorner.X - secondCorner.X);
            float h = Math.Abs(firstCorner.Y - secondCorner.Y);

            float width = Picture.ClientSize.Width / w;
            float height = Picture.ClientSize.Height / h;

            float min = Math.Min(width, height);

            ScaleFactor *= min;

            float w1 = (Picture.ClientSize.Width - w * min) / 2;
            float h1 = (Picture.ClientSize.Height - h * min) / 2;

            XsScroll = ScaleFactor * minX - PixelToMilimiter(w1);
            YsScroll = -ScaleFactor * minY - PixelToMilimiter(h1);

            SetScrollBarValues();

        }
        #endregion

        #region Zoom in & out
        private void SetZoomInOut(int index)
        {
            float scale = (index == 0) ? 1 / 1.25f : 1.25f;
            ScaleFactor *= scale;

            float width = Picture.ClientSize.Width * scale;
            float height = Picture.ClientSize.Height * scale;

            float w1 = (Picture.ClientSize.Width - width) / 2;
            float h1 = (Picture.ClientSize.Height - height) / 2;

            XsScroll = XsScroll * scale - PixelToMilimiter(w1);
            YsScroll = YsScroll * scale + PixelToMilimiter(h1);

            SetScrollBarValues();
        }
        #endregion

        #region Set Zoom Events
        private void ZoomEvents(int index)
        {
            switch (index)
            {
                case 0://zoom in
                case 1:// zoom out
                    SetZoomInOut(index);
                    break;
                case 2:// zoom out
                    active_zoom = true;
                    if (active_drawing)
                    {
                        cursorIndex = 1;
                        cursorSize = 15;
                    }
                    else
                    {
                        cursorIndex = 0;
                        cursorSize = 0;
                    }
                    ActiveCursor(1, draw_cursorSize);
                    break;
            }

        }
        #endregion

        #region Set Scroll bar values

        private void SetScrollBarValues()
        {
            float width = Math.Max(0, drawingSize.Width * ScaleFactor - PixelToMilimiter(Picture.ClientSize.Width)) + 50 * ScaleFactor;

            float height = Math.Max(0, drawingSize.Height * ScaleFactor - PixelToMilimiter(Picture.ClientSize.Height)) + 59 * ScaleFactor;

            HS.Maximum = (int)width;
            HS.Minimum = -(int)(50 * ScaleFactor);

            VS.Maximum = (int)(59 * ScaleFactor);
            VS.Minimum = -(int)height;

            try
            {
                HS.Minimum = (int)Math.Min(XsScroll, HS.Minimum);
                HS.Maximum = (int)Math.Max(XsScroll, HS.Maximum);

                VS.Minimum = (int)Math.Min(YsScroll, VS.Minimum);
                VS.Maximum = (int)Math.Max(YsScroll, VS.Maximum);

                HS.Value = (int)XsScroll;
                VS.Value = (int)YsScroll;
            }
            catch { }

            Picture.Refresh();

        }

        #endregion


        #region Get cursor rectangle
        private PointF[] CursorRect(VectorMe3 mousePosition)
        {
            float l = edit_cursorSize * 0.5f;
            float x = mousePosition.ToPointF.X;
            float y = mousePosition.ToPointF.Y;

            return new PointF[]
            {
                new PointF(x - 1, y - 1),
                new PointF(x + 1, y - 1),
                new PointF(x + 1, y + 1),
                new PointF(x - 1, y + 1)
            };
        }
        #endregion




        public FrmGraphics()
        {
            InitializeComponent();
            this.Load += FrmPlano_Load;
            Picture.MouseMove += Picture_MouseMove;
            Picture.MouseWheel += Picture_MouseWheel;
            Picture.MouseDown += Picture_MouseDown;
            Picture.MouseUp += Picture_MouseUp;
            Picture.Paint += Picture_Paint;
        }

        private void FrmPlano_Load(object? sender, EventArgs e)
        {

        }



        #region "Picture Events"

        #region Mouse Up        
        private void Picture_MouseUp(object? sender, MouseEventArgs e)
        {
            if (active_pan)
            {
                active_pan = false;
                ActiveCursor(cursorIndex, cursorSize);
                int dx = e.Location.X - startLocation.X;
                int dy = e.Location.Y - startLocation.Y;

                firstCorner = new Point(firstCorner.X + dx, firstCorner.Y + dy);



            }

        }
        #endregion

        #region  Mouse Wheel   
        private void Picture_MouseWheel(object? sender, MouseEventArgs e)
        { /*
            Picture.Focus();
            if (Picture.Focused == true && e.Delta != 0)
            {
                PointF pictureBoxPoint = new PointF((mouseLocation.X - e.X) / 50, (mouseLocation.Y - e.Y) / 50);
                ZoomScroll(pictureBoxPoint, e.Delta > 0);
            }*/
            /*
           
            */

            float cx = Picture.ClientSize.Width / 2.0f;
            float cy = Picture.ClientSize.Height / 2.0f;

            float w = (x1 < cx) ? Math.Min(x1, x2) * 2.0f : Math.Max(x1, x2) * 2.0f;
            float h = (y1 < cy) ? Math.Min(y1, y2) * 2.0f : Math.Max(y1, y2) * 2.0f;

            float scale = (e.Delta < 0) ? 1 / 1.25f : 1.25f;

            ScaleFactor *= scale;

            float width = w * scale;
            float height = h * scale;

            float w1 = (w - width) / 2;
            float h1 = (h - height) / 2;

            XsScroll = XsScroll * scale - PixelToMilimiter(w1);
            YsScroll = YsScroll * scale - PixelToMilimiter(h1);

            SetScrollBarValues();
            //setscr
        }
        #endregion

        #region Mouse Down
        private void Picture_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                if (!active_pan)
                    startLocation = e.Location;
                active_pan = true;
                panPoint = currentPosition;
                Picture.Cursor = Cursors.Hand;
                if (active_drawing || active_zoom)
                {
                    cursorIndex = 1;
                    cursorSize = 15;
                }
                else
                {
                    cursorIndex = 0;
                    cursorSize = 0;
                }
            }

            if (e.Button == MouseButtons.Right)
            {
                //Button btnSender = (Button)sender;
                //Point ptLowerLeft = new((float)currentPosition.ToPointF.X, (float)currentPosition.ToPointF.Y);
                Point ptLowerLeft = Picture.PointToScreen(new((int)currentPosition.ToPointF.X, (int)currentPosition.ToPointF.Y));
                popup.Show(ptLowerLeft);
            }


            if (e.Button == MouseButtons.Left)
            {
                if (active_zoom)
                {
                    switch (zoomClick)
                    {
                        case 1:
                            firstCorner = e.Location;
                            zoomClick++;
                            break;
                        case 2:
                            SetZoomWin(firstCorner, e.Location);
                            ActiveCursor(cursorIndex, cursorSize);
                            active_zoom = false;
                            zoomClick = 1;
                            break;
                    }
                }
                else if (!active_drawing && !active_selection)
                {
                    if (entityIndex == -1)
                        selectWindow = true;
                    else
                        entities[entityIndex].Select();

                    if (selectWindow)
                    {
                        if (active_modify)
                            ActiveCursor(1, draw_cursorSize);

                        switch (ClickNum)
                        {
                            case 1:
                                firstPoint = currentPosition;
                                ClickNum++;
                                break;
                            case 2:
                                Method.SelectWindow(entities, firstPoint, currentPosition);
                                if (active_modify)
                                    ActiveCursor(2, draw_cursorSize);
                                selectWindow = false;
                                ClickNum = 1;
                                break;
                        }

                    }

                }
                else
                {

                    if (active_drawing)
                    {
                        switch (DrawIndex)
                        {
                            case 10://Arc (3 point)
                            case 11://Arc (Start, Center, End)
                            case 12://Arc (Center, Start, Angle)
                            case 13://Arc (Start, Start, Length)
                            case 14://Arc (Start, End, Angle)
                            case 15://Arc (Start, End, Direction)
                            case 16://Arc (start, Center, Radius)
                            case 17://Arc (Center, Start, End)
                            case 18://Arc (Center, Start, Angle)
                            case 19://Arc (Center, Start, Length)
                                switch (ClickNum)
                                {
                                    case 1:
                                        firstPoint = currentPosition;
                                        ClickNum++;
                                        break;
                                    case 2:
                                        secondPoint = currentPosition;
                                        ClickNum++;
                                        break;
                                    case 3:
                                        //Method.GetArc(DrawIndex, firstPoint, secondPoint, currentPosition);
                                        //entities.Add(resulArc);
                                        CancelAll();
                                        break;
                                }
                                break;
                            case 21:// Circle (Center, Radius, )
                            case 22: // Circle (Center, Diameter )
                            case 23: // Circle with 3 point
                            case 24: // Circle with 2 point
                                switch (ClickNum)
                                {
                                    case 1:
                                        firstPoint = currentPosition;
                                        ClickNum++;
                                        break;
                                    case 2:
                                        switch (DrawIndex)
                                        {
                                            case 21:
                                                double r = firstPoint.DistanceFrom(currentPosition);
                                                entities.Add(new Circle(firstPoint, r));
                                                CancelAll();
                                                break;
                                            case 22:
                                                r = firstPoint.DistanceFrom(currentPosition) / 2;
                                                entities.Add(new Circle(firstPoint, r));
                                                CancelAll();
                                                break;
                                            case 23:
                                                secondPoint = currentPosition;
                                                ClickNum++;
                                                break;
                                            case 24:
                                                entities.Add(Method.GetCircleWithTwoPoints(firstPoint, currentPosition));
                                                break;
                                        }
                                        break;
                                    case 3:
                                        entities.Add(Method.GetCircleWith3Points(firstPoint, secondPoint, currentPosition));
                                        CancelAll();
                                        break;
                                }
                                break;
                            case 31://Ellipse
                            case 32://Elliptical arc
                                switch (ClickNum)
                                {
                                    case 1:
                                        firstPoint = currentPosition;
                                        ClickNum++;
                                        break;
                                    case 2:
                                        secondPoint = currentPosition;
                                        ClickNum++;
                                        break;
                                    case 3:
                                        switch (DrawIndex)
                                        {
                                            case 31:
                                                Ellipse ellipse = Method.GetEllipse(firstPoint, secondPoint, currentPosition);
                                                entities.Add(ellipse);
                                                CancelAll();
                                                break;
                                            case 32:
                                                thirdPoint = currentPosition;
                                                tempEllipse.Add(Method.GetEllipse(firstPoint, secondPoint, thirdPoint));
                                                ClickNum++;
                                                break;

                                        }
                                        break;
                                    case 4:
                                        fourthPoint = currentPosition;
                                        ClickNum++;
                                        break;
                                    case 5:
                                        entities.Add(Method.GetEllipticalArc(firstPoint, secondPoint, thirdPoint, fourthPoint, currentPosition));
                                        CancelAll();
                                        break;
                                }
                                break;
                            case 3://Line
                                switch (ClickNum)
                                {
                                    case 1:
                                        firstPoint = currentPosition;
                                        //entities.Add(new Pointt(currentPosition));
                                        ClickNum++;
                                        break;
                                    case 2:
                                        entities.Add(new Line(firstPoint, currentPosition));
                                        // entity.Add(new Pointt(currentPosition));
                                        firstPoint = currentPosition;
                                        break;

                                }
                                break;
                            case 4://LwPolyline
                                firstPoint = currentPosition;
                                tempPolyline.Vertexes.Add(new LwPolylineVertex(firstPoint.ToVectorMe2));
                                ClickNum = 2;
                                break;
                            case 5://Polygon
                                switch (ClickNum)
                                {
                                    case 1:
                                        firstPoint = currentPosition;
                                        ClickNum++;
                                        using (SetPolygonValueForm setpolygon = new SetPolygonValueForm())
                                        {
                                            DialogResult result = setpolygon.ShowDialog();
                                            if (result == DialogResult.OK)
                                            {
                                                sidesQty = setpolygon.SidesQty;
                                                inscribed = setpolygon.Inscribed;
                                            }
                                            else
                                                CancelAll();

                                        }
                                        break;
                                    case 2:
                                        entities.Add(Method.GetPolygon(firstPoint, currentPosition, sidesQty, inscribed));
                                        CancelAll();
                                        break;
                                }

                                break;
                            case 6://Point
                                entities.Add(new Pointt(currentPosition));
                                break;
                            case 7://rectangle
                                switch (ClickNum)
                                {
                                    case 1:
                                        firstPoint = currentPosition;
                                        ClickNum++;
                                        break;
                                    case 2:
                                        entities.Add(Method.PointToRect(firstPoint, currentPosition, out direction));
                                        CancelAll();
                                        break;
                                }
                                break;

                        }

                        switch (AnnotateIndex)
                        {
                            case 0: // Single Text
                                entities.Add(new Pointt(currentPosition));
                                using (FrmTextEditor frmEditor = new FrmTextEditor(this))
                                {
                                    //timer1
                                    frmEditor.Position = currentPosition;
                                    DialogResult result = frmEditor.ShowDialog();
                                    if (result == DialogResult.OK)
                                    {
                                        entities.Add(tempText);
                                    }
                                    CancelAll();
                                }
                                break;

                        }
                    }

                    if (active_modify)
                    {
                        if (!active_selection)
                        {
                            switch (ClickNum)
                            {
                                case 1:
                                    firstPoint = currentPosition;
                                    ClickNum++;
                                    break;
                                case 2:
                                    switch (Modify1Index)
                                    {
                                        case 0:// Copy object
                                            Method.Modify1Selection(Modify1Index, entities, firstPoint, currentPosition);
                                            CancelAll();
                                            break;
                                        case 1:// Move object
                                        case 2:// Rotate object
                                        case 4:// Scale
                                            Method.Modify1Selection(Modify1Index, entities, firstPoint, currentPosition);
                                            CancelAll();
                                            break;
                                        case 3://Mirror object
                                            if (MessageBox.Show("Erese source object", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                                                Method.Modify1Selection(Modify1Index, entities, firstPoint,
        currentPosition, true);
                                            else Method.Modify1Selection(Modify1Index, entities, firstPoint,
    currentPosition);
                                            CancelAll();
                                            break;

                                    }
                                    break;
                            }
                        }
                    }
                }





                Picture.Refresh();
            }
        }
        #endregion

        #region Paint    
        Line extLine = new Line();
        private void Picture_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);
            e.Graphics.SetParameter(XsScroll, YsScroll, ScaleFactor, PixelToMilimiter(Picture.Height));
            Pen pen = new Pen(Color.Blue, 0.1f);
            Pen extpen = new Pen(Color.Gray, 0.1f);
            extpen.DashPattern = new float[] { 1.0f, 2.0f };

            foreach (EntityObject entity in entities)
            {
                switch (entity.Type)
                {
                    case EntityType2.Line:
                        VectorMe3 p;
                        foreach (EntityObject entity1 in entities)
                        {
                            switch (entity1.Type)
                            {
                                case EntityType2.Ellipse:
                                    List<VectorMe3> intersection = Method.LineEllipseIntersection(entity as Line, entity1 as Ellipse);
                                    foreach (VectorMe3 v in intersection)
                                        e.Graphics.DrawPoint(new Pen(Color.Red), new Pointt(v));
                                    break;
                                case EntityType2.Circle:
                                    intersection = Method.LineCircleIntersection(entity as Line, entity1 as Circle);
                                    foreach (VectorMe3 v in intersection)
                                        e.Graphics.DrawPoint(new Pen(Color.Red), new Pointt(v));
                                    break;
                                case EntityType2.Arc:
                                    intersection = Method.LineArcIntersection(entity as Line, entity1 as Arc);
                                    foreach (VectorMe3 v in intersection)
                                        e.Graphics.DrawPoint(new Pen(Color.Red), new Pointt(v));
                                    break;
                                case EntityType2.LwPolyline:
                                    intersection = Method.LinePolylineIntersection(entity as Line, entity1 as LwPolyline);
                                    foreach (VectorMe3 v in intersection)
                                        e.Graphics.DrawPoint(new Pen(Color.Red), new Pointt(v));
                                    break;
                            }
                        }
                        break;
                    case EntityType2.Ellipse:
                        break;
                    case EntityType2.Circle:
                        foreach (EntityObject entity1 in entities)
                        {
                            switch (entity1.Type)
                            {
                                case EntityType2.Circle:
                                    List<VectorMe3> intersection = Method.CircleCircleIntersection(entity as Circle, entity1 as Circle);
                                    foreach (VectorMe3 v in intersection)
                                        e.Graphics.DrawPoint(new Pen(Color.Red), new Pointt(v));
                                    break;
                                case EntityType2.Arc:
                                    break;
                                case EntityType2.Ellipse:
                                    intersection = Method.CircleEllipseIntersection(entity as Circle, entity1 as Ellipse);
                                    foreach (VectorMe3 v in intersection)
                                        e.Graphics.DrawPoint(new Pen(Color.Red), new Pointt(v));
                                    break;
                                case EntityType2.LwPolyline:
                                    intersection = Method.CirclePolylineIntersection(entity as Circle, entity1 as LwPolyline);
                                    foreach (VectorMe3 v in intersection)
                                        e.Graphics.DrawPoint(new Pen(Color.Red), new Pointt(v));
                                    break;
                            }
                        }
                        break;
                    case EntityType2.Arc:
                        foreach (EntityObject entity1 in entities)
                        {
                            switch (entity1.Type)
                            {
                                case EntityType2.Arc:
                                    List<VectorMe3> intersection = Method.ArcArcintersection(entity as Arc, entity1 as Arc);
                                    foreach (VectorMe3 v in intersection)
                                        e.Graphics.DrawPoint(new Pen(Color.Red), new Pointt(v));
                                    break;
                            }
                        }


                        break;
                    case EntityType2.LwPolyline:
                        break;
                }

            }




            #region Drawing

            // Draw all entities
            if (entities.Count > 0)
            {
                foreach (EntityObject entity in entities)
                {
                    e.Graphics.DrawEntity(pen, entity);
                }

                if (entityIndex != -1)
                {
                    e.Graphics.DrawEntity(new Pen(Color.FromArgb(128, Color.LightBlue), 1.5f / ScaleFactor), entities[entityIndex]);

                    e.Graphics.DrawEntity(new Pen(Color.Blue, 0.5f / ScaleFactor), entities[entityIndex]);

                }
            }

            //DrawTempPolylunes
            if (tempPolyline.Vertexes.Count() > 1)
            {
                e.Graphics.DrawLwPolyline(pen, tempPolyline);
            }
            #endregion

            #region Extended


            // Draw line extended
            extLine = new Line(firstPoint, currentPosition);
            // draw tempEllipse
            if (tempEllipse.Count() > 0)
            {
                foreach (Ellipse elp in tempEllipse)
                {
                    e.Graphics.DrawEllipse(extpen, elp);
                }

            }

            switch (DrawIndex)
            {
                case 3://Line
                case 4://LwPolyLine
                    if (ClickNum == 2)
                    {
                        e.Graphics.DrawLine(extpen, extLine);
                    }
                    break;
                case 5://Polylines
                    if (ClickNum == 2)
                    {
                        e.Graphics.DrawLine(extpen, extLine);
                        LwPolyline lw = Method.GetPolygon(firstPoint, currentPosition, sidesQty, inscribed);
                        e.Graphics.DrawLwPolyline(extpen, lw);
                    }
                    break;
                case 7://rectangle
                    if (ClickNum == 2)
                    {
                        LwPolyline lw = Method.PointToRect(firstPoint, currentPosition, out direction);
                        e.Graphics.DrawLwPolyline(extpen, lw);
                    }
                    break;
                case 11:// 3 points                   
                case 12://Start, center, end
                case 13://center, start , angle
                    switch (ClickNum)
                    {
                        case 2:
                            e.Graphics.DrawLine(extpen, extLine);
                            break;
                        case 3:
                            Arc a = new Arc();
                            switch (DrawIndex)
                            {
                                case 11:
                                    a = Method.GetArcWith3Points(firstPoint, secondPoint, currentPosition);
                                    break;
                                case 12:
                                    extLine = new Line(secondPoint, currentPosition);
                                    e.Graphics.DrawLine(extpen, extLine);
                                    a = Method.GetArcWithCenterStartEnd(secondPoint, firstPoint, currentPosition);
                                    break;
                                case 13:

                                    e.Graphics.DrawLine(extpen, extLine);
                                    a = Method.GetArcWithCenterStartEnd(firstPoint, secondPoint, currentPosition); break;

                            }
                            e.Graphics.DrawArc(extpen, a);
                            break;
                    }
                    break;
                case 14://Arc (CEnter, Start, Angle)
                case 15://Arc (CEnter, Start, Length)
                case 16://Arc ( Start, end, angle)
                case 17://Arc ( Start, Center, Length)
                case 18://Arc ( Start, End, Radius)
                case 19://Arc ( Start, Center, Angle)
                    switch (ClickNum)
                    {
                        case 2:
                            e.Graphics.DrawLine(extpen, extLine);
                            break;
                    }
                    break;
                case 21://Circle (CEnter, Radius)
                case 22://Circle (CEnter, Diameter)
                    switch (ClickNum)
                    {
                        case 2:
                            e.Graphics.DrawLine(extpen, extLine);
                            double r = firstPoint.DistanceFrom(currentPosition);
                            Circle circle = new Circle(firstPoint, r);
                            if (DrawIndex == 22)
                                circle = new Circle(firstPoint, r / 2);
                            e.Graphics.DrawCircle(extpen, circle);
                            break;
                    }
                    break;
                case 23://Circle (3 Points)
                    switch (ClickNum)
                    {
                        case 2:
                            e.Graphics.DrawLine(extpen, extLine);
                            break;
                        case 3:
                            Circle c = Method.GetCircleWith3Points(firstPoint, secondPoint, currentPosition);
                            e.Graphics.DrawCircle(extpen, c);
                            break;

                    }
                    break;
                case 24://Circle (2 Points)
                    switch (ClickNum)
                    {
                        case 2:
                            //e.Graphics.DrawLine(extpen, extLine);
                            //double r = firstPoint.DistanceFrom(currentPosition) / 2;
                            Circle c = Method.GetCircleWithTwoPoints(firstPoint, currentPosition);
                            e.Graphics.DrawCircle(extpen, c);
                            break;
                    }
                    break;
                case 31: //Ellipse
                    extLine = new Line(firstPoint, currentPosition);
                    switch (ClickNum)
                    {
                        case 2:
                            e.Graphics.DrawLine(extpen, extLine);
                            break;
                        case 3:
                            e.Graphics.DrawLine(extpen, extLine);
                            Ellipse elp = Method.GetEllipse(firstPoint, secondPoint, currentPosition);
                            e.Graphics.DrawEllipse(extpen, elp);
                            break;
                    }
                    break;
                case 32: // Elliptical arc
                    extLine = new Line(firstPoint, currentPosition);
                    switch (ClickNum)
                    {
                        case 2:
                        case 4:
                            e.Graphics.DrawLine(extpen, extLine);
                            break;
                        case 3:
                            e.Graphics.DrawLine(extpen, extLine);
                            Ellipse ellipse = Method.GetEllipse(firstPoint, secondPoint, currentPosition);
                            e.Graphics.DrawEllipse(extpen, ellipse);
                            break;
                        case 5:
                            e.Graphics.DrawLine(extpen, extLine);
                            Ellipse elp = Method.GetEllipticalArc(firstPoint, secondPoint, thirdPoint, fourthPoint, currentPosition);
                            e.Graphics.DrawEllipticalArc(pen, elp);

                            break;
                    }
                    break;

            }
            switch (AnnotateIndex)
            {
                case 0:
                    e.Graphics.DrawText(extpen, tempText);
                    break;
            }

            #endregion

            #region Extended of modify
            if (active_modify)
            {
                switch (ClickNum)
                {
                    case 2:
                        e.Graphics.ExtendedOfModify(extpen, Modify1Index, entities, firstPoint, currentPosition);
                        break;
                }

            }


            #endregion


            #region Draw zoom rect
            if (active_zoom && !active_pan)
            {
                switch (zoomClick)
                {
                    case 2:
                        LwPolyline rect = Method.PointToRect(PointToCartesian(firstCorner), currentPosition, out direction);
                        e.Graphics.DrawLwPolyline(new Pen(Color.Red, 0), rect);
                        break;
                }
            }
            #endregion
            #region Select Windows
            if (!active_drawing)
            {
                if (selectWindow)
                {
                    switch (ClickNum)
                    {
                        case 2:
                            SolidBrush brush1 = new SolidBrush(Color.FromArgb(128, Color.LightBlue));
                            SolidBrush brush2 = new SolidBrush(Color.FromArgb(128, Color.LightGreen));
                            LwPolyline polyline = Method.PointToRect(firstPoint, currentPosition, out direction);

                            switch (direction)
                            {
                                case 1: //left to rigth
                                    e.Graphics.FillLwPolyline(brush1, polyline);
                                    break;
                                case 2: // rigth  to left
                                    e.Graphics.FillLwPolyline(brush2, polyline);
                                    break;
                            }
                            e.Graphics.DrawLwPolyline(extpen, polyline);
                            break;

                    }
                }
            }
            #endregion

        }
        #endregion

        #region Mouse Move
        private void Picture_MouseMove(object? sender, MouseEventArgs e)
        {
            currentPosition = PointToCartesian(e.Location);
            StatusLabelCoordenada.Text = string.Format("Y={0,0:F3}, Y={1,0:F3}", currentPosition.X, currentPosition.Y);

            if (!active_drawing && !selectWindow)
            {

                Method.IsMouseOnEntity(entities, currentPosition, CursorRect(currentPosition), out entityIndex);


            }

            if (active_pan)
            {
                float dx = (float)(currentPosition.X - panPoint.X);
                float dy = (float)(currentPosition.Y - panPoint.Y);

                XsScroll -= dx * ScaleFactor;
                YsScroll += dy * ScaleFactor;

                SetScrollBarValues();
            }

            x1 = e.Location.X;
            x2 = Picture.ClientSize.Width - x1;
            y1 = e.Location.Y;
            y2 = Picture.ClientSize.Height - y1;

            if (entities.Count() > 0)
            {
                if (entities[0] is LwPolyline)
                    Text = (entities[0] as LwPolyline).Area.ToString();
            }

            Picture.Refresh();
        }
        #endregion Mouse Move

        #endregion



        #region Horizontal Scroll
        private void HS_Scroll(object? sender, ScrollEventArgs e)
        {
            XsScroll = (sender as HScrollBar).Value;
            Picture.Refresh();
        }
        #endregion

        #region Vertical Scroll
        private void VS_Scroll(object sender, ScrollEventArgs e)
        {
            YsScroll = (sender as VScrollBar).Value;
            Picture.Refresh();
        }
        #endregion

        #region Zoom button Click




        #endregion

        #region Annotate buttons event
        private void BtnText_Click(object? sender, EventArgs e)
        {
            AnnotateIndex = 0;
            active_drawing = true;
            ActiveCursor(1, draw_cursorSize);

        }
        #endregion

        #region "Graphics form components event"
        #region Draw Button
        private void BtnPunto_Click(object sender, EventArgs e)
        {
            DrawIndex = 0;
            active_drawing = true;
            ActiveCursor(1, draw_cursorSize);
        }
        #endregion

        #region Zooming Button
        private void BtnZoomIn_Click(object sender, EventArgs e) => ZoomEvents(0);
        private void BtnZoomOut_Click(object sender, EventArgs e) => ZoomEvents(1);
        private void BtnZoomWin_Click(object sender, EventArgs e)
        {
            DrawIndex = -1;
            ZoomEvents(2);
        }

        #endregion

        #endregion

        #region "Custom function"

        #region Convert System point to World point
        private VectorMe3 PointToCartesian(Point point)
        {
            return new VectorMe3((PixelToMilimiter(point.X) + XsScroll) / ScaleFactor, (PixelToMilimiter(Picture.Height - point.Y) - YsScroll) / ScaleFactor);
        }

        #endregion

        #region Convert Pixel to Milimiters
        private float PixelToMilimiter(float pixel)
        {
            return pixel * 25 / DPI;
        }
        #endregion

        #region Convert Milimiters to Pixel 
        private float MilimiterToPixel(float mili)
        {
            return mili / 25 * DPI;
        }
        #endregion



        #region Get DPI
        private float DPI
        {
            get
            {
                using (var g = CreateGraphics())
                    return g.DpiX;
            }
        }
        #endregion

        #region Set Active cursor
        private void ActiveCursor(int index, float size)
        {
            Cursor cursor = Cursors.Default;
            if (index > 0)
            {
                cursor = new Cursor(Method.SetCursor(index, MilimiterToPixel(size), Color.Red).GetHicon());
                Picture.Cursor = cursor;
            }
            Picture.Cursor = cursor;
        }
        #endregion

        #region Cancel Button
        private void CancelAll(int index = 1)
        {
            DrawIndex = -1;
            AnnotateIndex = -1;
            tempText = new Textt("");
            active_drawing = false;
            active_selection = true;
            active_modify = false;
            ActiveCursor(0, 0);
            ClickNum = 1;
            LwPolylineCloseStatus(index);
            tempEllipse.Clear();
            DeSelectAll();

        }



        #endregion
        #region DeSelect All
        private void DeSelectAll()
        {
            foreach (EntityObject entity in entities)
                entity.DeSelect();
            Picture.Refresh();
        }
        #endregion

        #endregion


        #region Custom popup menu
        private ToolStripMenuItem toolitem;
        #endregion

        private void SetModifyPopup()
        {
            popup.Items.Clear();

            toolitem = new ToolStripMenuItem("Enter");
            toolitem.Click += new EventHandler(EnterBtn_Click);
            popup.Items.Add(toolitem);

            toolitem = new ToolStripMenuItem("Cancel");
            toolitem.Click += new EventHandler(CancelBtn_Click);
            popup.Items.Add(toolitem);

        }

        private void CancelBtn_Click(object? sender, EventArgs e)
        {
            active_selection = false;
        }

        private void EnterBtn_Click(object? sender, EventArgs e)
        {
            switch (Modify1Index)
            {
                case 0://Copy
                case 1://Move
                case 2://Rotate
                case 3://Mirror
                case 4://Scale
                    active_selection = false;
                    ActiveCursor(1, draw_cursorSize);
                    break;
                case 6: //Linear array
                    break;
                case 7://Circular array
                    break;
                case 8:// Delete an object
                    Method.Delete(entities);
                    CancelAll();
                    break;
            }



        }

        private void DrawBtn(int index)
        {
            DrawIndex = index;
            active_drawing = true;
            ActiveCursor(1, draw_cursorSize);
        }

        private void BtnArc1_Click(object sender, EventArgs e)
        {

            DrawBtn(11);
        }
        private void BtnArc2_Click(object sender, EventArgs e)
        {

            DrawBtn(12);
        }
        private void BtnArc3_Click(object sender, EventArgs e)
        {

            DrawBtn(13);
        }
        private void BtnArc4_Click(object sender, EventArgs e)
        {

            DrawBtn(14);
        }
        private void BtnArc5_Click(object sender, EventArgs e)
        {

            DrawBtn(15);
        }
        private void BtnArc6_Click(object sender, EventArgs e)
        {

            DrawBtn(16);
        }
        private void BtnArc7_Click(object sender, EventArgs e)
        {

            DrawBtn(17);
        }

        private void BtnCircle1_Click(object sender, EventArgs e)
        {

            DrawBtn(21);
        }
        private void BtnCircle2_Click(object sender, EventArgs e)
        {
            DrawBtn(22);
        }

        private void BtnCircle4_Click(object sender, EventArgs e)
        {

            DrawBtn(23);
        }

        private void BtnCircle3_Click(object sender, EventArgs e)
        {

            DrawBtn(24);
        }

        private void BtnEllipse1_Click(object sender, EventArgs e)
        {

            DrawBtn(31);
        }

        private void BtnEllipse2_Click(object sender, EventArgs e)
        {

            DrawBtn(32);
        }

        private void BtnLine_Click(object sender, EventArgs e)
        {

            DrawBtn(3);
        }

        private void BtnPolyline_Click(object sender, EventArgs e)
        {

            DrawBtn(4);
        }

        private void BtnPoligon_Click(object sender, EventArgs e)
        {

            DrawBtn(5);
        }

        private void BtnPoint_Click(object sender, EventArgs e)
        {

            DrawBtn(6);
        }

        private void BtnRectangle_Click(object sender, EventArgs e)
        {
            DrawBtn(7);
        }



        private void LwPolylineCloseStatus(int index)
        {
            List<LwPolylineVertex> vertexes = new List<LwPolylineVertex>();
            foreach (LwPolylineVertex lw in tempPolyline.Vertexes)
                vertexes.Add(lw);
            if (vertexes.Count() > 1)
            {
                switch (index)
                {
                    case 1:
                        entities.Add(new LwPolyline(vertexes, false));
                        break;
                    case 2:
                        if (vertexes.Count() > 2)
                            entities.Add(new LwPolyline(vertexes, true));
                        else
                            entities.Add(new LwPolyline(vertexes, false));
                        break;


                }
            }

            tempPolyline.Vertexes.Clear();

        }

        private void BtnCopy_Click(object sender, EventArgs e)
        {

            Modify1Index = 0;
            active_modify = true;
            ActiveCursor(2, edit_cursorSize);
            SetModifyPopup();
        }

        private void BtnMove_Click(object sender, EventArgs e)
        {
            Modify1Index = 1;
            active_modify = true;
            ActiveCursor(2, edit_cursorSize);
            SetModifyPopup();
        }
        private void BtnRotate_Click(object sender, EventArgs e)
        {
            Modify1Index = 2;
            active_modify = true;
            ActiveCursor(2, edit_cursorSize);
            SetModifyPopup();
        }
        private void BtnMirror_Click(object sender, EventArgs e)
        {
            Modify1Index = 3;
            active_modify = true;
            ActiveCursor(2, edit_cursorSize);
            SetModifyPopup();
        }
        private void BtnScale_Click(object sender, EventArgs e)
        {
            Modify1Index = 4;
            active_modify = true;
            ActiveCursor(2, edit_cursorSize);
            SetModifyPopup();
        }
        private void CloseBoundary_Click(object sender, EventArgs e)
        {
            switch (DrawIndex)
            {
                case 3://Line
                    break;
                case 4://Polylines
                    CancelAll(2);
                    break;
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            Modify1Index = 8;
            active_modify = true;
            ActiveCursor(2, edit_cursorSize);
            SetModifyPopup();
        }
    }




}

