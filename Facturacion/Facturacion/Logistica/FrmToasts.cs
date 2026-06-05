using System.Drawing.Drawing2D;

using Logistica.Helper;

using Mozo.Comun.Helper.Global;

namespace Logistica
{
    public partial class FrmToasts : Form
    {
        private System.Windows.Forms.Timer? tmr;
        public string? Title { get; set; }
        public string? Content { get; set; }
        private int? IdIcono = 0;
        public FrmToasts(int? idIcono)
        {
            InitializeComponent();
            this.Click += Close_Click;
            this.Paint += CustomizePathGradientBrush;
            IdIcono = idIcono;
        }

        //private void CustomizePathGradientBrush2(object? sender, PaintEventArgs e)
        //{
        //    throw new NotImplementedException();
        //}

        public void CustomizePathGradientBrush(object? sender, PaintEventArgs e)
        {
            // Create a path that consists of a single ellipse.
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new Rectangle(0, 0, this.Width, this.Height));

            // Create a path gradient brush based on the elliptical path.
            SolidBrush? brush = null;

            // Set the color along the entire boundary to blue.
            //Color[] color = null;
            if (IdIcono == 1)
            {
                brush = new SolidBrush(Color.LightGreen);
            }
            else if (IdIcono == 2)
            {
                brush = new SolidBrush(Color.LightSalmon);
            }
            else if (IdIcono == 3)
            {
                brush = new SolidBrush(Color.LightBlue);
            }
            else if (IdIcono == 4)
            {
                brush = new SolidBrush(Color.LightPink);
            }

            Bitmap? icon = null;
            if (IdIcono == 1)
            {
                icon = Properties.Resources.Success;
            }
            else if (IdIcono == 2)
            {
                icon = Properties.Resources.Warning;
            }
            else if (IdIcono == 3)
            {
                icon = Properties.Resources.Info;
            }
            else if (IdIcono == 4)
            {
                icon = Properties.Resources.Danger;
            }


            StringFormat format = new()
            {
                FormatFlags = StringFormatFlags.NoClip,
                Trimming = StringTrimming.None
            };

            e.Graphics.FillPath(brush, path);// = Color.LightGreen;
            e.Graphics.DrawImage(icon, new Rectangle(0, 0, 35, 35));
            e.Graphics.DrawString(Content, new Font("SansSerif", 12), new SolidBrush(Color.Black), new Rectangle(37, 1, this.Width - 35, this.Height), format);

        }
        private void Close_Click(object? sender, EventArgs e) => this.Hide2();

        private void Toasts_Load(object sender, EventArgs e)
        {
            if (IdIcono == 1)
            {
                this.Text = Title.EsNulo() ? "Exito" : Title;
            }
            else if (IdIcono == 2)
            {
                this.Text = Title.EsNulo() ? "Advertencia" : Title;
            }
            else if (IdIcono == 3)
            {
                this.Text = Title.EsNulo() ? "Información" : Title;
            }
            else if (IdIcono == 4)
            {
                this.Text = Title.EsNulo() ? "Peligro" : Title;
            }

            tmr = new System.Windows.Forms.Timer();
            tmr.Tick += delegate
            {
                this.Hide2();
            };
            tmr.Interval = (int)TimeSpan.FromSeconds(5).TotalMilliseconds;
            tmr.Start();
        }
    }
}
