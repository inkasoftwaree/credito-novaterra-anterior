using System.Drawing.Drawing2D;

using Logistica.Credito.Credito;
using Logistica.Credito.Lote;
using Logistica.Helper;
using Logistica.Helper.Grafico;
using Logistica.Model.Grafico;

using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Credito.Plano
{
    public partial class FrmPlano : Form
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
        private bool active_selection = true;
        private bool selectWindow = false;
        private bool active_modify = false;
        // List
        private List<Pointt> puntos = new List<Pointt>();
        private List<LwPolyline> polylines = new List<LwPolyline>();

        //Vector
        private VectorMe3 currentPosition;
        private VectorMe3 firstPoint = VectorMe3.NaN;
        private VectorMe3 panPoint;


        // System Point
        private Point firstCorner;
        private Point startLocation;
        private PointF pointMin;
        // Object
        private LwPolyline tempPolyline = new LwPolyline();

        // Int
        private int DrawIndex = -1;
        private int ClickNum = 1;
        private int zoomClick = 1;
        private int cursorIndex = 0;
        private int direction;
        private int sidesQty = 5;
        private int inscribed = 0;
        private int entityIndex = -1;


        //Float
        private float XsScroll;
        private float YsScroll;
        private float x1, y1, x2, y2;
        private float ScaleFactor = 1.0f;

        private float cursorSize = 0;
        public float edit_cursorSize = 2.5f;
        public float draw_cursorSize = 15.0f;

        float fontSizeManzana = 5;
        float fontSizeLote = 5;

        // base si
        private SizeF drawingSize = new SizeF(297, 210);


        //  //Font _font = new Font(FontFamily.GenericSansSerif, 8, FontStyle.Regular);
        Font fontManzana = new Font(new FontFamily(genericFamily: System.Drawing.Text.GenericFontFamilies.SansSerif), 5, FontStyle.Regular, GraphicsUnit.Millimeter);
        Font fontLote = new Font(new FontFamily(genericFamily: System.Drawing.Text.GenericFontFamilies.SansSerif), 4, FontStyle.Regular, GraphicsUnit.Millimeter);

        //StringFormat stringFormat = new StringFormat()
        //{
        //    Alignment = StringAlignment.Center,
        //    LineAlignment = StringAlignment.Center
        //};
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


        private List<EntityObject> entities = new List<EntityObject>();

        public EtapaModel Etapa { get; set; }
        public List<LoteModel> LoteLst { get; set; }
        public List<ManzanaModel> ManzanaLst { get; set; }





        public FrmPlano(EtapaModel model)
        {
            InitializeComponent();
            Etapa = model;
            this.Load += FrmPlano_Load;
            Picture.MouseMove += Picture_MouseMove;
            //Picture.DoubleClick += Picture_DoubleClick;
            Picture.MouseWheel += Picture_MouseWheel;
            Picture.MouseDown += Picture_MouseDown;
            Picture.MouseUp += Picture_MouseUp;
            Picture.Paint += Picture_Paint;
        }

        private void FrmPlano_Load(object? sender, EventArgs e)
        {
            GetAll();
        }

        private void GetAll()
        {
            LoteBusiness bLote = new();
            ManzanaBusiness bManzana = new();

            ManzanaLst = bManzana.GetAllActive(new ManzanaModel() { CoEmpresa = Etapa.CoEmpresa, CoProyecto = Etapa.CoProyecto, CoEtapa = Etapa.CoEtapa }).ToList().FindAll(x => x.BlPlano.NoNulo());
            LoteLst = bLote.GetAllActive(new LoteModel() { CoEmpresa = Etapa.CoEmpresa, CoProyecto = Etapa.CoProyecto, CoEtapa = Etapa.CoEtapa }).ToList().FindAll(x => x.BlPlano.NoNulo());

            foreach (ManzanaModel itemManzana in ManzanaLst)
            {
                itemManzana.Plano = itemManzana.BlPlano.Deserializa<PlanoModel>();
                itemManzana.LoteLst = LoteLst.FindAll(x => x.CoManzana == itemManzana.CoManzana);

                foreach (LoteModel itemLote in itemManzana.LoteLst)
                    itemLote.Plano = itemLote.BlPlano.Deserializa<PlanoModel>();
            }

            if (ManzanaLst.Count == 0) return;

            double minPointStarX = ManzanaLst.Min(x => x.Plano.PointStart.X);
            double minPointStarY = ManzanaLst.Min(x => x.Plano.PointStart.Y);

            double minPointX = ManzanaLst.Min(x => x.Plano.PointLst.Min(y => y.X));
            double minPointY = ManzanaLst.Min(x => x.Plano.PointLst.Min(y => y.Y));


            if (minPointStarX < 0)
                minPointStarX = 0;

            if (minPointStarY < 0)
                minPointStarY = 0;


            pointMin = new((float)(minPointStarX + minPointX), (float)(minPointStarY + minPointY));
            //{X = 628227.1 Y = 9236515}



            foreach (ManzanaModel itemManzana in ManzanaLst)
            {

                itemManzana.Plano.PointStart = new PointF(itemManzana.Plano.PointStart.X - pointMin.X, itemManzana.Plano.PointStart.Y - pointMin.Y);


                LwPolyline plManzana = new LwPolyline(GetVertexes(itemManzana.Plano), false);
                plManzana.Penn = GetPenManzana(itemManzana.CoTipoManzana ?? 0); plManzana.Brushh = GetBrushManzana(itemManzana.CoTipoManzana ?? 0);
                plManzana.TypePredio = eEntidad.ManzanaLote;

                entities.Add(plManzana);

                Textt nameManzana = new Textt(itemManzana.NoManzana) { Rotation = 0, Heigth = 22, FontFamliyName = "Calibri", PositionManzana = plManzana.Center, Tag = itemManzana };
                nameManzana.Penn = GetPenManzana(eEntidad.ManzanaText);

                //if (itemManzana.LoteLst.Count > 0)
                    //nameManzana.PositionLote = plManzana.Vertexes[0].Position.ToVectorMe3;
                nameManzana.TypePredio = eEntidad.ManzanaText;
                entities.Add(nameManzana);

                foreach (LoteModel itemLote in itemManzana.LoteLst)
                {



                    itemLote.Plano.PointStart = new PointF(itemLote.Plano.PointStart.X - pointMin.X, itemLote.Plano.PointStart.Y - pointMin.Y);

                    LwPolyline plLote = new LwPolyline(GetVertexes(itemLote.Plano), true);
                    plLote.Penn = GetPenLote(eEntidad.Lote, itemLote); plLote.Brushh = GetBrushLote(eEntidad.Lote, itemLote);
                    plLote.TypePredio = eEntidad.Lote;
                    entities.Add(plLote);

                    Textt nameLote = new Textt(itemLote.NuLote.Text()) { Rotation = 0, Heigth = 10, Alignment = TextAlignment2.MiddleCenter, FontFamliyName = "Calibri", Position = plLote.Center, Tag = itemLote };
                    nameLote.Penn = GetPenLote(eEntidad.LoteText, itemLote);
                    nameLote.TypePredio = eEntidad.LoteText;
                    entities.Add(nameLote);

                }
            }

            bManzana.Dispose();
            bManzana = null;
            bLote.Dispose();
            bLote = null;
        }


        #region "Picture Events"

        Func<int, Pen> GetPenManzana = x =>
        {
            Pen? pen = null;
            switch (x)
            {
                case eEntidad.ManzanaLote:
                    pen = new Pen(Color.DarkBlue, 0.1f); break;
                case eEntidad.ManzanaJardin:
                    pen = new Pen(Color.DarkGreen, 0.1f); break;
                case eEntidad.ManzanaMercado:
                    pen = new Pen(Color.DarkSalmon, 0.1f); break;
                case eEntidad.ManzanaColegio:
                    pen = new Pen(Color.DarkTurquoise, 0.1f); break;
                case eEntidad.ManzanaUniversidad:
                    pen = new Pen(Color.DarkOrchid, 0.1f); break;
                case eEntidad.ManzanaText:
                    return new Pen(Color.Red, 0.1f);
                default:
                    pen = new Pen(Color.Black, 0.1f); break;
            }
            return pen;
        };

        Func<int, SolidBrush> GetBrushManzana = x =>
        {
            SolidBrush? brush = null;
            switch (x)
            {
                case eEntidad.ManzanaLote:
                    brush = new SolidBrush(Color.LightBlue); break;
                case eEntidad.ManzanaJardin:
                    brush = new SolidBrush(Color.DarkGreen); break;
                case eEntidad.ManzanaMercado:
                    brush = new SolidBrush(Color.LightSalmon); break;
                case eEntidad.ManzanaColegio:
                    brush = new SolidBrush(Color.MediumTurquoise); break;
                case eEntidad.ManzanaUniversidad:
                    brush = new SolidBrush(Color.MediumOrchid); break;
                default:
                    brush = new SolidBrush(Color.Black); break;
            }
            return brush;
        };


        Func<int, LoteModel, Pen> GetPenLote = (y, x) =>
        {
            if (y == eEntidad.Lote && (x.FlVendido ?? 0) == 1)
                return new Pen(Color.Gray, 0.1f);
            else if (y == eEntidad.Lote && (x.FlVendido ?? 0) == 0 && (x.FlBloqueado ?? 0) == 1)
                return new Pen(Color.Gray, 0.1f);
            if (y == eEntidad.Lote && (x.FlVendido ?? 0) == 0 && (x.FlBloqueado ?? 0) == 0)
                return new Pen(Color.Gray, 0.1f);
            if (y == eEntidad.LoteText)
                return new Pen(Color.DarkBlue, 0.1f);
            else
                return new Pen(Color.Gray, 0.1f);
        };


        Func<int, LoteModel, SolidBrush> GetBrushLote = (y, x) =>
        {
            if (y == eEntidad.Lote && (x.FlVendido ?? 0) == 1)
                return new SolidBrush(Color.LavenderBlush);
            else if (y == eEntidad.Lote && (x.FlVendido ?? 0) == 0 && (x.FlBloqueado ?? 0) == 1)
                return new SolidBrush(Color.LightBlue);
            else
                return new SolidBrush(Color.GreenYellow);
        };


        #region Paint        
        private void Picture_Paint(object? sender, PaintEventArgs e)
        {
            System.GC.Collect();
            System.GC.WaitForPendingFinalizers();
            e.Graphics.Clear(Color.White);
            e.Graphics.SetParameter(XsScroll, YsScroll, ScaleFactor, PixelToMilimiter(Picture.Height));

            int i = 0;


            if (ChkManzana.Checked)
            {
                foreach (EntityObject entity in entities.FindAll(x => x.TypePredio == eEntidad.ManzanaLote))
                {
                    e.Graphics.DrawEntity2(entity);

                }
            }


            if (ChkLote.Checked)
            {
                foreach (EntityObject entity in entities.FindAll(x => x.TypePredio == eEntidad.Lote || x.TypePredio == eEntidad.LoteText))
                {
                    e.Graphics.DrawEntity2(entity);
                }
            }


            if (ChkManzana.Checked)
            {
                foreach (EntityObject entity in entities.FindAll(x => x.TypePredio == eEntidad.ManzanaText))
                {

                    if (ChkLote.Checked && (entity as Textt).PositionLote != null)
                    {
                        (entity as Textt).Position = (entity as Textt).PositionLote;
                        (entity as Textt).Alignment = TextAlignment2.BottomCenter;
                    }
                    else
                    {
                        (entity as Textt).Position = (entity as Textt).PositionManzana;
                        (entity as Textt).Alignment = TextAlignment2.MiddleCenter;
                    }

                    e.Graphics.DrawEntity2(entity);

                }
            }



            if (entityIndex != -1)
            {

                e.Graphics.DrawEntity(new Pen(Color.FromArgb(128, Color.LightBlue), 1.5f / ScaleFactor), entities[entityIndex]);

                e.Graphics.DrawEntity(new Pen(Color.Fuchsia, 0.5f / ScaleFactor), entities[entityIndex]);

            }



       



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
                            e.Graphics.DrawLwPolyline(new Pen(Color.Gray, 0), polyline);
                            break;

                    }
                }
            }
            #endregion


        }


        private List<LwPolylineVertex> GetVertexes(PlanoModel? plano)
        {
            List<LwPolylineVertex> result = new();

            float xMove = 0;
            float yMove = 0;

            PointF pointStart = plano.PointStart;


            xMove = pointStart.X;
            yMove = pointStart.Y;

            //pointText = new(xMove, yMove);

            if (plano.PointLst.Count() > 0)
            {
                foreach (PointF p in plano.PointLst)
                {
                    LwPolylineVertex lwv = new(p.X + xMove, p.Y + yMove);
                    result.Add(lwv);
                }
                // pointText = new(plano.PointLst[0].X + xMove, plano.PointLst[0].Y + yMove);
            }

            return result;
        }
        #endregion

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


            //if (Picture.Cursor == Cursors.Hand)
            //{
            //    PointF pictureBoxPoint = new PointF((e.X - mouseLocation.X) / m_dZoomscale, (e.Y - mouseLocation.Y) / m_dZoomscale);
            //    ZoomScroll(pictureBoxPoint, false);
            //    Picture.Cursor = Cursors.Default;
            //}

            if (e.Button == MouseButtons.Left)
            {

                foreach (ManzanaModel manzana in ManzanaLst)
                {
                    foreach (LoteModel lote in manzana.LoteLst)
                    {
                        GraphicsPath? graphicsPath = lote.Gp;
                        //if (graphicsPath.IsVisible(e.Location))
                        //{
                        //    MessageBox.Show("Lote " + lote.NuLote);
                        //}

                    }
                }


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

                if (active_drawing && !active_zoom)
                {
                    switch (DrawIndex)
                    {
                        case 0://Point
                            puntos.Add(new Pointt(currentPosition));
                            break;
                        case 4:// Polyline
                               //tempPolyline.Vertexes.Add(new //LwPolylineVertex(currentPosition));
                               //   ClickNum = 2;
                            break;
                    }




                }

                if (!active_drawing && !selectWindow)
                {
                    if (entityIndex != -1)
                    {
                        if (entities[entityIndex].Tag != null)
                        {
                            if (entities[entityIndex].Tag.GetType().Name == "ManzanaModel")
                            {


                                ManzanaModel manzana = entities[entityIndex].Tag as ManzanaModel;
                                this.Info(manzana.NoTipoManzana, true);
                                //MessageBox.Show(manzana.NoTipoManzana);

                            }
                            else if (entities[entityIndex].Tag.GetType().Name == "LoteModel")
                            {
                                LoteModel lote = entities[entityIndex].Tag as LoteModel;
                                if (lote.FlVendido == 1)
                                {
                                    CreditoModel? model = new() { CoEmpresa = lote.CoEmpresa, CoCredito = lote.CoCredito, CoProyecto = lote.CoProyecto, CoEtapa = lote.CoEtapa };
                                    model.CoEstadoPagina = CoEstadoPagina.Edicion;
                                    FrmCreditoGetById frm2 = new(model);
                                    //frm2.RefreshPadre += new EventHandler(Refresh);
                                    Formu.Show(frm2, this.MdiParent);

                                }
                                else
                                {
                                    FrmLoteBloqueaGetById frm = new(lote);
                                    frm.eRefreshParent += new EventHandler(OnRefresh);
                                    Formu.Show(frm, this.MdiParent);

                                }

                            }


                            CancelAll();
                        }

                    }





                    //Method.IsMouseOnEntityClick(entities, currentPosition, CursorRect(currentPosition), out entityIndex);
                }
                Picture.Refresh();
            }
        }
        #endregion

        public void OnRefresh(object? sender, EventArgs e) { GetAll(); Picture.Refresh(); }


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

            Picture.Refresh();
        }
        #endregion Mouse Move

        #endregion


        //private void Picture_DoubleClick(object? sender, EventArgs e)
        //{
        //    m_dZoomscale = 1.0f;
        //    transform.Reset();
        //    Picture.Invalidate();
        //}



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

        #region "Graphics form components event"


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
            //return new VectorMe3((PixelToMilimiter(point.X) + XsScroll) / ScaleFactor, (PixelToMilimiter(Picture.Height - point.Y) - YsScroll) / ScaleFactor);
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
            //AnnotateIndex = -1;
            //tempText = new Textt("");
            active_drawing = false;
            active_selection = true;
            active_modify = false;
            ActiveCursor(0, 0);
            ClickNum = 1;
            //LwPolylineCloseStatus(index);
            //tempEllipse.Clear();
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

        private void ChkVista_ItemCheck(object sender, ItemCheckEventArgs e)
        {


        }

        private void ChkManzana_CheckedChanged(object sender, EventArgs e)
        {
            Picture.Refresh();
        }

        private void ChkLote_CheckedChanged(object sender, EventArgs e)
        {
            Picture.Refresh();
        }

        private void ChkJardin_CheckedChanged(object sender, EventArgs e)
        {
            Picture.Refresh();
        }

        private void ChkPistas_CheckedChanged(object sender, EventArgs e)
        {
            Picture.Refresh();
        }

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
    }
}

