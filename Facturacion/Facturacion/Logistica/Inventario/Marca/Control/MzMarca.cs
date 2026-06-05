using Logistica.Helper;

using Mozo.InventarioBusiness;
using Mozo.Model.Inventario;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Inventario.Marca.Control
{
    public partial class MzMarca : UserControl
    {
        public object? SelectedValue
        {
            get
            {
                return Cbo.SelectedValue;
            }
            set
            {
                Cbo.SelVal(value);
            }
        }

        public MzMarca()
        {
            InitializeComponent();
        }

        private void BtnTipoNuevo_Click(object? sender, EventArgs e)
        {
            MarcaModel? model = new();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmMarcaGetById frm = new(model);
            frm.StartPosition = FormStartPosition.CenterScreen;

            frm.RefreshPadre += new EventHandler(OnRefresh);
            frm.MdiParent = this.ParentForm.MdiParent;
            frm.Show();

        }

        private void OnRefresh(object? sender, EventArgs e)
        {
            Bind();
        }

        public void PopulateMarca()
        {
            MarcaBusiness bMarca = new();
            List<MarcaModel> lst = bMarca.GetAllActive(new MarcaModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa }).ToList();
            lst.Insert(0, new MarcaModel() { NoMarca = ".:Seleccionar:." });
            Cbo.DisplayMember = "NoMarca";
            Cbo.ValueMember = "CoMarca";
            Cbo.DataSource = lst;
            Cbo.Refresh();
        }
        public void Bind()
        {
            Cbo.DropDownStyle = ComboBoxStyle.DropDownList;
            //Cbo.AutoCompleteSource = AutoCompleteSource.;
            //Cbo.AutoCompleteMode = AutoCompleteMode.Suggest;



            //((ComboBox)e.Control).DropDownStyle = ComboBoxStyle.DropDown;
            //((ComboBox)e.Control).AutoCompleteSource = AutoCompleteSource.ListItems;
            //((ComboBox)e.Control).AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;


            PopulateMarca();

        }



    }
}
