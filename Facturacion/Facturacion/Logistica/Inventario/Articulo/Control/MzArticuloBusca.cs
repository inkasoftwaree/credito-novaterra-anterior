using Mozo.InventarioBusiness;
using Mozo.Model.Inventario;
using Mozo.Model.Seguridad;

namespace Logistica.Inventario.Articulo.Control
{
    public partial class MzArticuloBusca : UserControl
    {
        //public delegate void AfterSelectEventHandler();
        //public event AfterSelectEventHandler AfterSelectEvent;
        public int CoProceso { get; set; }
        public int? CoCompra { get; set; }
        public ArticuloModel? GetArticulo
        {
            get
            {
                ArticuloModel? articulo = (ArticuloModel?)CoArticulo.Tag;
                return articulo;
            }
        }

        public MzArticuloBusca()
        {
            InitializeComponent();
        }

        private void BtnArticuloBusca_Click(object sender, EventArgs e)
        {
            Form parent = this.FindForm();

            FrmArticuloSearch popup = new FrmArticuloSearch(1, CoCompra);
            //popup.AfterRowSelectEvent += new AfterRowSelectEventHandler(MultiColumnComboBox_AfterSelectEvent);
            popup.Location = new Point(parent.Left + this.Left + 4, parent.Top + this.Bottom + this.Height);
            popup.Show();
            //if (popup.SelectedRow != null)
            //{
            //    try
            //    {
            //        this.selectedRow = popup.SelectedRow;
            //        this.displayValue = popup.SelectedRow[this.displayMember].ToString();
            //        this.Text = this.displayValue;
            //    }
            //    catch (Exception e2)
            //    {
            //        MessageBox.Show(e2.Message, "Error");
            //    }
            //}
            //if (AfterSelectEvent != null)
            //    AfterSelectEvent();

            base.OnClick(e);


            //FrmArticuloSearch frm = new(CoProceso);
            //frm.StartPosition = FormStartPosition.CenterScreen;
            //frm.SetSelectArticulo += new EventHandler(this.SetSelectArticulo);
            //frm.MdiParent = this.ParentForm.MdiParent;
            //frm.Show();
        }
        public void SetSelectArticulo(object sender, EventArgs e)
        {
            ArticuloModel? model = (ArticuloModel)sender;
            CoArticulo.Text = model.NoArticuloCompletoCorto;
            CoArticulo.Tag = model;
        }

        public void SetArticulo(int? coArticulo)
        {
            ArticuloBusiness bArticulo = new();
            ArticuloModel model = new()
            {
                CoEmpresa = GlobalWin.Credential?.CoEmpresa,
                CoArticulo = coArticulo
            };
            model = bArticulo.GetById(model);
            if (model != null)
            {
                CoArticulo.Text = model.NoArticuloCompletoCorto;
                CoArticulo.Tag = model;
            }
            else
            {
                CoArticulo.Text = null;
                CoArticulo.Tag = null;
            }
        }


    }
}
