using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Maestro.Tipo.Control
{
    public partial class MzTipo : UserControl
    {
        //public object? SelectValue()
        //{
        //    return Cbo.SelectedValue;
        //}
        // public static void SelVal(this ComboBox cbo, object? value)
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

        public TipoSeleccionModel? TipoSeleccion { get; set; }
        public MzTipo()
        {
            InitializeComponent();
        }

        private void BtnTipoNuevo_Click(object? sender, EventArgs e)
        {
            TipoModel? model = new();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoModulo = TipoSeleccion.CoModulo;
            model.CoGrupo = TipoSeleccion.CoGrupo;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmTipoGetById frm = new(model);
            frm.StartPosition = FormStartPosition.CenterScreen;

            frm.eRefresh += new EventHandler(OnRefresh);
            frm.MdiParent = this.ParentForm.MdiParent;
            frm.Show();

        }

        private void OnRefresh(object? sender, EventArgs e)
        {
            Bind();
        }


        public void Bind()
        {
            Cbo.DropDownStyle = ComboBoxStyle.DropDownList;
            //Cbo.AutoCompleteSource = AutoCompleteSource.;
            //Cbo.AutoCompleteMode = AutoCompleteMode.Suggest;



            //((ComboBox)e.Control).DropDownStyle = ComboBoxStyle.DropDown;
            //((ComboBox)e.Control).AutoCompleteSource = AutoCompleteSource.ListItems;
            //((ComboBox)e.Control).AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;

            TipoSeleccion.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            //EnuTipo.Urbano.EstadoBono
            ControlLoad.CboTipo(Cbo, TipoSeleccion, ".:Seleccionar:.");

        }



    }
}
