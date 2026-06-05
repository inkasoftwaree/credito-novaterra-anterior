using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.EmpresaBusiness;
using Mozo.FacturacionBusiness;
using Mozo.Model.Empresa;
using Mozo.Model.Facturacion;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Facturacion.Correlativo
{
    public partial class FrmCorrelativoGetById : Form
    {
        public CorrelativoModel? Model { get; set; }
        public event EventHandler? eRefreshPadre;
        public FrmCorrelativoGetById(CorrelativoModel? model)
        {
            InitializeComponent();
            Load += FrmCorrelativoGetById_Load;
            BtnCorrelativoSale.Click += BtnCorrelativoSale_Click;
            BtnCorrelativoGraba.Click += BtnCorrelativoGraba_Click;
            NuDocumento.KeyPress += Numeric.ValidateNumeric;
            NuDocumento.TextAlign = HorizontalAlignment.Right;
            Model = model;
        }



        public void PopulateLocal()
        {
            LocalBusiness bLocal = new();
            List<LocalModel> lst = bLocal.GetAllActivo(new LocalModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa }).ToList();
            lst.Insert(0, new LocalModel() { NoLocal = ".:Seleccionar:." });
            CoLocal.DisplayMember = "NoLocal";
            CoLocal.ValueMember = "CoLocal";
            CoLocal.DataSource = lst;
            CoLocal.Refresh();
        }
        private void GetById()
        {
            CorrelativoBusiness bCorrelativo = new();
            CorrelativoModel? model = bCorrelativo.GetById(Model);
            if (model != null)
            {
                Model = model;
                CoLocal.SelectedValue = Model.CoLocal;
                CoTipoDocumento.SelectedValue = Model.CoTipoDocumento;
                NuSerie.Text = Model.NuSerie;
                NuDocumento.Text = Model.NuDocumento.Text();
            }
            else
            {

            }
        }

        private void FrmCorrelativoGetById_Load(object? sender, EventArgs e)
        {
            PopulateLocal();
            ControlLoad.CboTipoGeneral(CoTipoDocumento, EnuTipoGeneral.Contabilidad.DocumentoTributario_, ".:Seleccionar:.", false);
            GetById();
        }

        private void BtnCorrelativoGraba_Click(object? sender, EventArgs e)
        {

            CorrelativoBusiness bCorrelativo = new();

            Model.CoLocal = CoLocal.SelectedValue.Text().Num();
            Model.CoTipoDocumento = CoTipoDocumento.SelectedValue.Text().Num();
            Model.NuSerie = NuSerie.Text;
            Model.NuDocumento = NuDocumento.Text.Num();


            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoCorrelativo = bCorrelativo.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bCorrelativo.Update(Model);
            }
            this.Success("Se grabo el Correlativo");
            if (eRefreshPadre != null) eRefreshPadre(Model, e);
            this.Hide2();
        }

        private void BtnCorrelativoSale_Click(object? sender, EventArgs e)
        {
            this.Hide2();
        }


    }
}
