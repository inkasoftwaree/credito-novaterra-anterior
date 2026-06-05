using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Maestro.Tipo
{
    public partial class FrmTipoGetById : Form
    {
        public TipoModel? Model { get; set; }
        private TipoModel? GrupoHijo { get; set; }
        private TipoModel? GrupoPadre { get; set; }


        public event EventHandler? eRefresh;
        public FrmTipoGetById(TipoModel? model)
        {
            InitializeComponent();
            Model = model;
        }

        private void FrmTipoGetById_Load(object sender, EventArgs e)
        {
            NuOrden.KeyPress += Numeric.ValidateNumeric;
            GrdTipoHijo.Visible = false;
            GetById();
        }
        private void GetById()
        {
            TipoBusiness bTipo = new();
            TipoModel? model = bTipo.GetById(Model);

            GrupoPadre = bTipo.GetByIdGrupo(Model);
            if (GrupoPadre != null)
            {
                if (GrupoPadre.CoGrupoPadre > 0)
                {
                    GrupoHijo = bTipo.GetByIdGrupo(new TipoModel() { CoModulo = Model.CoModulo, CoGrupo = GrupoPadre.CoGrupoPadre });
                }
            }

            if (model != null)
            {
                Model = model;

                NuOrden.Text = Model.NuOrden.Text();
                NoTipo.Text = Model.NoTipo;
                NoSigla.Text = Model.NoSigla;
                NoValor.Text = Model.NoValor;
                TxDescripcion.Text = Model.TxDescripcion;
                NoColor.Text = Model.NoColor;
                if (Model.NoColor.NoNulo())
                {
                    NoColor.BackColor = HexColorUtil.HexToColor(Model.NoColor);
                }

                NoIcono.Text = Model.NoIcono;
                //FlDefault.Checked = Model.FlDefault == 1 ? true : false;

                if (GrupoHijo != null) { GrdTipoHijoConfig(); GetHijoAll(); }

            }
            else
            {
                TipoModel? tipoNext = bTipo.GetOrdenNext(Model);
                if (tipoNext != null)
                {
                    NuOrden.Text = tipoNext.NuOrden.Text();
                }
            }
        }

        private void BtnTipoGraba_Click(object sender, EventArgs e)
        {
            TipoBusiness bTipo = new();


            Model.NuOrden = NuOrden.Text.Num();
            Model.NoTipo = NoTipo.Text;
            Model.NoSigla = NoSigla.Text;
            Model.NoValor = NoValor.Text;
            Model.TxDescripcion = TxDescripcion.Text;
            Model.NoColor = NoColor.Text;
            Model.NoIcono = NoIcono.Text;

            //Model.FlDefault = FlDefault.Checked == true ? 1 : 0;

            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoTipo = bTipo.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bTipo.Update(Model);
            }

            this.Success("Se grabaron los cambios");

            //MessageBox.Show("Se grabaron los cambios");

            eRefresh(Model, null);
            this.Hide();
        }

        private void BtnSale_Click(object sender, EventArgs e) => this.Hide2();

        private void NoColor_Click(object sender, EventArgs e)
        {
            ColorDialog MyDialog = new ColorDialog();
            // Keeps the user from selecting a custom color.
            MyDialog.AllowFullOpen = false;
            // Allows the user to get help. (The default is false.)
            MyDialog.ShowHelp = true;
            // Sets the initial color select to the current text color.


            // Update the text box color if the user clicks OK 
            if (MyDialog.ShowDialog() == DialogResult.OK)
            {


                //Dim h As String = Hex(c.ToArgb)

                NoColor.BackColor = MyDialog.Color;

                NoColor.Text = HexColorUtil.ColorToHex(MyDialog.Color);
            }

        }
    }
}
