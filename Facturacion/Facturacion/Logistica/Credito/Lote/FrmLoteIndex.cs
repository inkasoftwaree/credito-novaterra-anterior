using System.Data;

using Logistica.Credito.Lote.Reporte;
using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.Lote
{
    public partial class FrmLoteIndex : Form
    {
        public FrmLoteIndex()
        {
            InitializeComponent();
        }


        private void PopulateProyecto()
        {
            ProyectoBusiness bProyecto = new();
            List<ProyectoModel> Lst = bProyecto.GetAllActive(new ProyectoModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa }).ToList();
            Lst = Lst.OrderBy(x => x.CoProyecto).ToList();
            Lst.Insert(0, new ProyectoModel() { NoProyecto = ".:Todos:." });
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
            List<EtapaModel> Lst = etapaBusiness.GetAllActive(new EtapaModel() { CoProyecto = GlobalWin.CreditoConfig.CoProyecto }).ToList();
            Lst = Lst.OrderBy(x => x.CoEtapa).ToList();
            Lst.Insert(0, new EtapaModel() { NoEtapa = ".:Todos:." });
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
            Lst.Insert(0, new ManzanaModel() { NoManzana = ".:Todos:." });
            CoManzana.DisplayMember = "NoManzana";
            CoManzana.ValueMember = "CoManzana";
            CoManzana.DataSource = Lst;
            CoManzana.Refresh();
        }


        private void BtnLoteNuevo_Click(object sender, EventArgs e)
        {
            LoteModel model = new();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoProyecto = CoProyecto.SelectedValue.Text().Num();
            model.CoEtapa = CoEtapa.SelectedValue.Text().Num();
            model.NoManzana = CoManzana.SelectedValue.Text();
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;


            FrmLoteGetById frm = new(model);
            frm.eRefresh += new EventHandler(OnRefresh);
            Formu.Show(frm, this.MdiParent);
        }


        private void GrdLoteSetting()
        {
            MasterDetailSettingModel masterDetailSetting = new();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += BtnLoteNuevo_Click;
            BtnNuevo.Text = "Nuevo";
            masterDetailSetting.SettingMaster.ButtonLst.Add(BtnNuevo);

            Button BtnImporta = new Button();
            BtnImporta.Click += BtnLoteImporta_Click;
            BtnImporta.Text = "Importar";
            masterDetailSetting.SettingMaster.ButtonLst.Add(BtnImporta);

            Button BtnExporta = new Button();
            BtnExporta.Click += BtnLoteExporta_Click;
            BtnExporta.Text = "Exportar";
            masterDetailSetting.SettingMaster.ButtonLst.Add(BtnExporta);

            Button BtnFormato = new Button();
            BtnFormato.Click += BtnLoteFormato_Click;
            BtnFormato.Text = "Formato archivo";
            masterDetailSetting.SettingMaster.ButtonLst.Add(BtnFormato);

            masterDetailSetting.SettingMaster.HeaderLst = new List<HeaderModel> {
               new HeaderModel() {Name = "CoEstReg", TypeData= eGrid.TypeData.Number, TypeControl = eGrid.TypeControl.EstRegButton},
               new HeaderModel() { Title="Manzana", Name= "NoManzana", Col=1 },
               new HeaderModel() { Title="Lote", Name= "NuLote", TypeData = eGrid.TypeData.Number, Col=1 },
               new HeaderModel() { Title="Área", Name= "Plano.SsArea", TypeData = eGrid.TypeData.Decimal, Col=1 },
               new HeaderModel() { Title="Construida", Name= "NuAreaTechada", TypeData = eGrid.TypeData.Decimal, Col=1 },
               new HeaderModel() { Title="Perimetro", Name= "Plano.SsPerimeter", TypeData = eGrid.TypeData.Decimal, Col=1 },
               new HeaderModel() { Title="Precio", Name= "SsCosto", TypeData = eGrid.TypeData.Decimal, Col=1 },
               new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = Delete_Click },
               new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Edit_Click }
            };
            masterDetailSetting.SettingMaster.Title = "Listado de Lotes";
            GrdLote2.Setting(masterDetailSetting);
        }

        private void GetAll()
        {
            LoteBusiness bLote = new();

            IEnumerable<LoteModel> lst = bLote.GetAll(new LoteModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoProyecto = CoProyecto.SelectedValue.Text().Num(),
                CoEtapa = CoEtapa.SelectedValue.Text().Num(),
                CoManzana = CoManzana.SelectedValue.Text().Num()
            }).ToList();

            lst = lst.OrderBy(x => x.NoManzana).ThenBy(y => y.NuLote).ToList();

            foreach (LoteModel lote in lst)
            {
                lote.Plano = lote.BlPlano.Deserializa<PlanoModel>();
            }

            GrdLote2.Bind(lst);

        }

        private void BtnLoteFormato_Click(object? sender, EventArgs e)
        {
            RptLote rptLote = new();
            rptLote.SaveFormatLote();
        }

        private void BtnLoteExporta_Click(object? sender, EventArgs e)
        {
            RptLote rptLote = new();
            rptLote.ExportaXls(new LoteModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoProyecto = CoProyecto.SelectedValue.Text().Num(), CoEtapa = CoEtapa.SelectedValue.Text().Num() });
        }

        private void BtnLoteImporta_Click(object? sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                //InitialDirectory = @"D:\",
                Title = "Buscar archivos Ms Excel",

                CheckFileExists = true,
                CheckPathExists = true,

                DefaultExt = "xlsx",
                Filter = "xlsx files (*.xlsx)|*.xlsx",
                FilterIndex = 2,
                RestoreDirectory = true,

                ReadOnlyChecked = true,
                ShowReadOnly = true
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                RptLote rptLote = new();
                rptLote.ImportaXls(openFileDialog.FileName, CoEtapa.SelectedValue.Text().Num());
            }

        }

        public void Edit_Click(object? sender, EventArgs e)
        {
            LoteModel? model = sender as LoteModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmLoteGetById frm = new(model);
            frm.eRefresh += new EventHandler(OnRefresh);
            Formu.Show(frm, this.MdiParent);
        }
        public void Delete_Click(object sender, EventArgs e)
        {
            LoteModel? model = sender as LoteModel;
            LoteBusiness bLote = new();
            bLote.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }
        public void OnRefresh(object? sender, EventArgs e) => GetAll();
        private void FrmLoteIndex_Load(object sender, EventArgs e)
        {

            if (GlobalWin.CreditoConfig == null)
            {
                MessageBox.Show("Seleccione el proyecto por defecto");
            }

            PopulateProyecto();
            PopulateEtapa();

            GrdLoteSetting();
        }

        private void CoEtapa_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateManzana(CoEtapa.SelectedValue.Text().Num());
        }

        private void BtnLoteBusca_Click(object sender, EventArgs e)
        {
            GetAll();
        }

        private void BtnSale_Click(object? sender, EventArgs e) => this.Hide2();

    }
}
