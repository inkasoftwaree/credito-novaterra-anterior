using System.Data;

using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Credito.Lote
{
    public partial class FrmLoteGetById : Form
    {
        public LoteModel Model { get; set; }
        public event EventHandler eRefresh;
        public FrmLoteGetById(LoteModel? model)
        {
            InitializeComponent();
            Model = model;
        }



        private void GetById()
        {
            LoteBusiness bLote = new();
            LoteModel model = bLote.GetById(Model);
            if (model != null)
            {
                Model = model;
                CoEtapa.SelectedValue = model.CoEtapa;
                PopulateManzana(Model.CoEtapa);
                CoManzana.SelectedValue = model.CoManzana;
                NuLote.Text = model.NuLote.NumFormatExcel(0).Text();
                SsCosto.Text = model.SsCosto.NumFormatExcel().Text();
                TxDescripcion.Text = model.TxDescripcion;
                NuAreaTechada.Text = model.NuAreaTechada.NumFormatExcel(2).Text();

                Model.Plano = model.BlPlano.Deserializa<PlanoModel>() ?? new();

            }
            else
            {

                CoEtapa.SelectedValue = Model.CoEtapa ?? -1;
                PopulateManzana(Model.CoEtapa);
                CoManzana.SelVal(Model.CoManzana);
                if (Model.CoManzana > 0)
                {
                    CoEtapa.Enabled = false;
                    CoManzana.Enabled = false;
                }
                //PlanoLote.Carga(Model.Plano = new());

            }

            // CoEtapa.Enabled = false;
        }
        private void BtnLoteGraba_Click(object sender, EventArgs e)
        {

            LoteBusiness bLote = new();

            Model.CoProyecto = CoProyecto.SelectedValue.Text().Num();
            Model.CoEtapa = CoEtapa.SelectedValue.Text().Num();
            Model.CoManzana = CoManzana.SelectedValue.Text().Num();
            Model.NuLote = NuLote.Text.Num();
            Model.SsCosto = SsCosto.Text.Deci();
            Model.NuAreaTechada = NuAreaTechada.Text.Deci();
            Model.TxDescripcion = TxDescripcion.Text;
            Model.FlCostoManual = 1;

            //Model.BlPlano = PlanoLote.Graba().Serializa();

            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoLote = bLote.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bLote.Update(Model);
            }

            eRefresh(Model, null);
            this.Success("Se actualizo el registro.");
            this.Hide2();

        }
        private void PopulateProyecto()
        {
            ProyectoBusiness bProyecto = new();
            List<ProyectoModel> Lst = bProyecto.GetAllActive(new ProyectoModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa }).ToList();
            Lst = Lst.OrderBy(x => x.CoProyecto).ToList();
            Lst.Insert(0, new ProyectoModel() { NoProyecto = ".:Seleccionar:." });
            CoProyecto.DisplayMember = "NoProyecto";
            CoProyecto.ValueMember = "CoProyecto";
            CoProyecto.DataSource = Lst;

            CoProyecto.Refresh();
            CoProyecto.SelectedValue = GlobalWin.CreditoConfig.CoProyecto;
            CoProyecto.Enabled = false;
        }

        private void PopulateEtapa()
        {
            EtapaBusiness etapaBusiness = new();
            List<EtapaModel> Lst = etapaBusiness.GetAllActive(new EtapaModel()
            {
                CoProyecto = GlobalWin.CreditoConfig.CoProyecto
            }).ToList();
            Lst = Lst.OrderBy(x => x.CoEtapa).ToList();
            Lst.Insert(0, new EtapaModel() { NoEtapa = ".:Seleccionar:." });
            CoEtapa.DisplayMember = "NoEtapa";
            CoEtapa.ValueMember = "CoEtapa";
            CoEtapa.DataSource = Lst;
            CoEtapa.Refresh();
        }
        private void PopulateManzana(int? coEtapa)
        {
            ManzanaBusiness bManzana = new();
            List<ManzanaModel> Lst = bManzana.GetAllActive(new ManzanaModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoEtapa = coEtapa }).ToList();
            Lst = Lst.OrderBy(x => x.NoManzana).ToList();
            Lst.Insert(0, new ManzanaModel() { NoManzana = ".:Seleccionar:." });
            CoManzana.DisplayMember = "NoManzana";
            CoManzana.ValueMember = "CoManzana";
            CoManzana.DataSource = Lst;
            CoManzana.Refresh();
        }
        private void BtnLoteSale_Click(object sender, EventArgs e) => Close();

        private void FrmLoteGetById_Load(object sender, EventArgs e)
        {
            NuLote.KeyPress += Numeric.ValidateNumeric;
            //NuArea.KeyPress += Numeric.ValidateDecimal;
            //NuArea.ReadOnly = true;
            //NuPerimetro.ReadOnly = true;
            SsCosto.KeyPress += Numeric.ValidateDecimal;
            NuAreaTechada.KeyPress += Numeric.ValidateDecimal;

            PopulateProyecto();
            PopulateEtapa();

            GetById();
        }

        private void CoEtapa_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateManzana(CoEtapa.SelectedValue.Text().Num());
        }




    }
}
