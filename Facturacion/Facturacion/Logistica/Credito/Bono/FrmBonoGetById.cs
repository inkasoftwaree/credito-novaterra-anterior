using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.Model.Maestro;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Credito.Bono
{
    public partial class FrmBonoGetById : Form
    {
        public BonoModel? Model { get; set; }
        public event EventHandler? Refresh;
        public FrmBonoGetById(BonoModel? model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            CoEntidad.TipoPersona = EnuTipoGeneral.TipoPersona.Urbano.Entidad;

            ControlLoad.CboTipo(CoTipoBono, EnuTipo.Urbano.TipoBono);


            BonoBusiness bBono = new();
            BonoModel model = bBono.GetById(Model);
            if (model != null)
            {
                Model = model;
                //PersonaModel? entidad = CoEntidad.GetPersona;
                CoEntidad.SetPersona(model.CoEntidad);

                CoTipoBono.SelectedValue = model.CoTipoBono;
                model.FeBono.GetFecha(FeBono);
                SsBono.Text = model.SsBono.NumFormatExcel(2);

                FlBonoActual.Checked = model.FlBonoActual == 1 ? true : false;
            }
            else
            {
                FeBono.Value = DateTime.Now;
            }

        }
        private void FrmBonoGetById_Load(object sender, EventArgs e)
        {
            GetById();
        }

        private void BtnBonoGraba_Click(object sender, EventArgs e)
        {
            BonoBusiness bBono = new();

            PersonaModel? Entidad = CoEntidad.GetPersona;

            Model.CoEntidad = Entidad?.CoPersona;
            Model.CoTipoBono = CoTipoBono.SelectedValue.Text().Num();
            Model.FeBono = FeBono.SetFecha();
            Model.SsBono = SsBono.Text.Deci();

            Model.FlBonoActual = FlBonoActual.Checked == true ? 1 : 0;


            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoBono = bBono.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bBono.Update(Model);
            }


            Refresh(Model, null);
            this.Success("Se actualizo el registro.");
            this.Hide2();
        }



        private void BtnSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }
    }
}
