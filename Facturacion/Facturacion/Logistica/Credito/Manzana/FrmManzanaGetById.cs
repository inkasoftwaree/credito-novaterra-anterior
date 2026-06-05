using Logistica.Credito.Lote;
using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.Manzana
{
    public partial class FrmManzana : Form
    {
        public ManzanaModel Model { get; set; }
        public event EventHandler eRefresh;
        public FrmManzana(ManzanaModel model)
        {
            InitializeComponent();
            Model = model;
            GrdLote.Visible = false;
            GetById();
        }


        private void GetById()
        {
            ManzanaBusiness bManzana = new();
            ManzanaModel model = bManzana.GetById(Model);
            if (model != null)
            {
                Model = model;
                NoManzana.Text = Model.NoManzana;
                CoTipoManzana.SelectedValue = Model.CoTipoManzana.Text();

                Model.Plano = model.BlPlano.Deserializa<PlanoModel>() ?? new();
                //PlanoManzana.Carga(Model.Plano);
                GrdLote.Visible = true;
            }
            else
            {


                //PlanoManzana.Carga(Model.Plano = new());
            }


        }

        private void BtnGraba_Click(object sender, EventArgs e)
        {


            ManzanaBusiness bManzana = new();

            Model.NoManzana = NoManzana.Text;
            Model.CoTipoManzana = CoTipoManzana.SelectedValue.Text().Num();
            //Model.BlPlano = PlanoManzana.Graba().Serializa();

            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoManzana = bManzana.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bManzana.Update(Model);
            }

            eRefresh(Model, null);
            this.Success("Se actualizo el registro.");
            this.Hide2();
        }

        private void BtnSale_Click(object sender, EventArgs e) => this.Hide2();
        private void FrmManzanaGetById_Load(object sender, EventArgs e)
        {
            ControlLoad.CboTipoGeneral(CoTipoManzana, EnuTipoGeneral.Urbano.TipoManzana_, ".:Seleccionar:.", true, false);
            GrdLoteSetting();

            GetAll();
        }

        private void GrdLoteSetting()
        {
            MasterDetailSettingModel masterDetailSetting = new();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += BtnLote_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            masterDetailSetting.SettingMaster.ButtonLst.Add(BtnNuevo);

            masterDetailSetting.SettingMaster.HeaderLst = new List<HeaderModel> {
               new HeaderModel() {Name = "CoEstReg", TypeData= eGrid.TypeData.Number, TypeControl = eGrid.TypeControl.EstRegButton},
               //new HeaderModel() { Title="Manzana", Name= "NoManzana", Col=1 },
               new HeaderModel() { Title="Lote", Name= "NuLote", TypeData = eGrid.TypeData.Number, Col=1 },
               new HeaderModel() { Title="Área", Name= "Plano.SsArea", TypeData = eGrid.TypeData.Decimal, Col=1 },
               new HeaderModel() { Title="Construida", Name= "NuAreaTechada", TypeData = eGrid.TypeData.Decimal, Col=1 },
               new HeaderModel() { Title="Perimetro", Name= "Plano.SsPerimeter", TypeData = eGrid.TypeData.Decimal, Col=1 },
             
               new HeaderModel() { Title="Precio", Name= "SsCosto", TypeData = eGrid.TypeData.Decimal, Col=1 },
               new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = Delete_Click },
               new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Edit_Click }
            };
            masterDetailSetting.SettingMaster.Title = "Listado de Lotes";
            GrdLote.Setting(masterDetailSetting);
        }



        private void BtnLote_Nuevo_Click(object? sender, EventArgs e)
        {
            LoteModel model = new();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoProyecto = Model.CoProyecto;
            model.CoEtapa = Model.CoEtapa;
            model.CoManzana = Model.CoManzana;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmLoteGetById frm = new(model);
            frm.eRefresh += new EventHandler(OnRefreshLote);
            Formu.Show(frm, this.MdiParent);
        }

        public void OnRefreshLote(object? sender, EventArgs e) => GetAll();
        private void GetAll()
        {
            LoteBusiness bLote = new();

            IEnumerable<LoteModel> lst = bLote.GetAll(new LoteModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoProyecto = Model.CoProyecto,
                CoEtapa = Model.CoEtapa,
                CoManzana = Model.CoManzana ?? 0
            }).ToList();

            lst = lst.OrderBy(x => x.NoManzana).ThenBy(y => y.NuLote).ToList();

            foreach (LoteModel lote in lst)
            {
                lote.Plano = lote.BlPlano.Deserializa<PlanoModel>();
            }

            GrdLote.Bind(lst);
        }

        public void Delete_Click(object sender, EventArgs e)
        {
            LoteModel? model = sender as LoteModel;
            LoteBusiness bLote = new();
            bLote.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }

        public void Edit_Click(object? sender, EventArgs e)
        {
            LoteModel? model = sender as LoteModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmLoteGetById frm = new(model);
            frm.eRefresh += new EventHandler(OnRefreshLote);
            Formu.Show(frm, this.MdiParent);
        }


    }
}
