using Logistica.Helper.Grafico;

namespace Logistica.Model.Grafico
{
    public enum EntityType2
    {
        Arc,
        Circle,
        Ellipse,
        Line,
        LwPolyline,
        //LwPolylineVertex,
        Point,
        Text

    }
    public abstract class EntityObject : ICloneable
    {
        private readonly EntityType2 type;
        private ObjColor color;

        private object tag;
        protected bool isVisible;
        protected bool selected;
        public int TypePredio { get; set; }


        // public EventHandler? eSelected;

        public SolidBrush Brushh { get; set; } = null;
        public Pen Penn { get; set; } = null;
        public PointF PointStart { get; set; } = new(0, 0);

        public EntityObject(EntityType2 type)
        {
            this.type = type;
            this.color = ObjColor.ByLayer;
            this.isVisible = true;
            this.selected = false;
        }


        public EntityType2 Type { get { return this.type; } }

        public ObjColor Color
        {
            get { return this.color; }
            set
            {
                this.color = value;
            }
        }

        public object Tag
        {
            get { return this.tag; }
            set
            {
                this.tag = value;
            }
        }

        public bool IsVisible
        {
            get { return this.isVisible; }
            set { this.isVisible = value; }
        }
        public bool IsSelected
        {
            get { return this.selected; }
        }
        public bool Selected
        {
            get { return this.selected; }
            set { this.selected = value; }
        }

        public void Select()
        {
            this.selected = true;
        }
        public void DeSelect()
        {
            this.selected = false;
        }
        public abstract object CopyOrMove(VectorMe3 fromPoint, VectorMe3 toPoint);
        public abstract object Rotate2D(VectorMe3 basePoint, VectorMe3 targetPoint);

        public abstract object Rotate2D(VectorMe3 basePoint, double angle);

        public abstract object Mirror2D(VectorMe3 basePoint, VectorMe3 targetPoint);
        public abstract object Scale(VectorMe3 basePoint, double value);



        public abstract object LinearArray2D(int horizontalQty, int verticalQty, double horizontalDistance, double verticalDistance, int direcction);

        public abstract object Clone();
    }
}
