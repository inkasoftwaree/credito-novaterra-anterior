using Logistica.Credito.Lote;
using Logistica.Credito.Lote.Reporte;
using Logistica.Credito.Manzana;
using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.Etapa
{
    public partial class FrmEtapaGetById : Form
    {
        public EtapaModel Model { get; set; }
        public event EventHandler Refresh;
        private void GetById()
        {
            GrdManzana.Visible = false;
            EtapaBusiness bEtapa = new();
            EtapaModel model = bEtapa.GetById(Model);
            if (model != null)
            {
                Model = model;
                NoEtapa.Text = model.NoEtapa;
                PqTEA.Text = Model.PqTEA.NumFormatExcel(2);
                PqITF.Text = Model.PqITF.NumFormatExcel(10);

                GetAllManzana();
                GrdManzana.Visible = true;
            }
        }

        public FrmEtapaGetById(EtapaModel model)
        {
            InitializeComponent();
            Model = model;
        }

        private void FrmEtapaGetById_Load(object sender, EventArgs e)
        {
            GrdManzanaSetting();
            // GrdEtapaPlanoSetting();
            PqTEA.KeyPress += Numeric.ValidateDecimal;
            PqITF.KeyPress += Numeric.ValidateDecimal;
            GetById();
        }

        private void BtnGraba_Click(object sender, EventArgs e)
        {
            EtapaBusiness bEtapa = new();
            Model.NoEtapa = NoEtapa.Text;
            Model.PqTEA = PqTEA.Text.Deci();
            Model.PqITF = PqITF.Text.Deci();

            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                Model.CoEtapa = bEtapa.Insert(Model);
            }
            else if (Model.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
            {
                bEtapa.Update(Model);
            }

            Refresh(Model, null);
            this.Success("Se actualizo el registro.");
            GetById();
        }

        private void BtnSale_Click(object sender, EventArgs e) => this.Hide();

        private void BtnManzanaNuevo_Click(object? sender, EventArgs e)
        {
            ManzanaModel model = new ManzanaModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoProyecto = Model.CoProyecto,
                CoEtapa = Model.CoEtapa,
                CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo
            };

            FrmManzana frm = new(model);
            frm.eRefresh += new EventHandler(OnRefreshManzana);
            Formu.Show(frm, this.MdiParent);
        }

        private void GrdManzanaSetting()
        {
            MasterDetailSettingModel mDS = new();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += BtnManzanaNuevo_Click;
            BtnNuevo.Text = "Nuevo";
            mDS.SettingMaster.ButtonLst.Add(BtnNuevo);

            Button BtnImporta = new Button();
            BtnImporta.Click += BtnLote_Importa_Click;
            BtnImporta.Text = "Importar";
            mDS.SettingMaster.ButtonLst.Add(BtnImporta);

            Button BtnExporta = new Button();
            BtnExporta.Click += BtnLote_Exporta_Click;
            BtnExporta.Text = "Exportar";
            mDS.SettingMaster.ButtonLst.Add(BtnExporta);

            Button BtnFormato = new Button();
            BtnFormato.Click += BtnLote_Formato_Click;
            BtnFormato.Text = "Formato archivo";
            mDS.SettingMaster.ButtonLst.Add(BtnFormato);

            mDS.SettingMaster.HeaderLst = new() {
                new() {Name = "CoEstReg", TypeData= eGrid.TypeData.Number, TypeControl = eGrid.TypeControl.EstRegButton, Event_Click= Manzana_EstReg_Click },
                new() { Title="Manzana", Name= "NoManzana", Col=1 },
                new() { Title="Área M2", Name= "Plano.SsArea", TypeData = eGrid.TypeData.Decimal, Col=1 },
                new() { Title="Perimetro", Name= "Plano.SsPerimeter", TypeData = eGrid.TypeData.Decimal, Col=1 },
                new() { Title="Tipo", Name= "NoTipoManzana", Col=1 },
               new () { Title="# lote", Name= "QtLote", TypeData = eGrid.TypeData.Number, Col=0.5 },
                new() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = Delete_Manzana_Click },
                new() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Edit_Manzana_Click }
            };

            mDS.SettingMaster.FlDetails = 1;
            mDS.SettingMaster.ShowRefresh = true;
            mDS.SettingMaster.Title = "Listado de Manzanas";

            GrdManzana.Actualiza_Click += Manzana_Actualiza_Click;

            mDS.SettingDetailList.Add(
                new GridSettingModel()
                {
                    HeaderLst = new() {
                        new() {Name = "CoEstReg", TypeData= eGrid.TypeData.Number, TypeControl = eGrid.TypeControl.EstRegButton , Event_Click= Lote_EstReg_Click},
                        new() { Title="Lote", Name= "NuLote", TypeData = eGrid.TypeData.Number, Col=1 },
                        new() { Title="Área", Name= "Plano.SsArea", TypeData = eGrid.TypeData.Decimal, Col=1 },
                        new() { Title="Construida", Name= "NuAreaTechada", TypeData = eGrid.TypeData.Decimal, Col=1 },
                        new() { Title="Perimetro", Name= "Plano.SsPerimeter", TypeData = eGrid.TypeData.Decimal, Col=1 },
                        new() { Title="Precio", Name= "SsCosto", TypeData = eGrid.TypeData.Decimal, Col=1 },
                        new() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = Delete_Lote_Click },
                        new() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Edit_Lote_Click }
                    },
                    NameSource = "LoteLst",
                    Title = "Lotes",
                    //Event = new() { Row_Paint = Venta_Row_Paint, Tooltip_Paint = Venta_Tooltip_Paint }
                }
             );

            GrdManzana.Setting(mDS);
        }
        private void BtnLote_Importa_Click(object? sender, EventArgs e)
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
                rptLote.ImportaXls(openFileDialog.FileName, Model.CoEtapa);
            }

        }

        private void BtnLote_Exporta_Click(object? sender, EventArgs e)
        {
            RptLote rptLote = new();
            rptLote.ExportaXls(new LoteModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoProyecto = Model.CoProyecto, CoEtapa = Model.CoEtapa });
        }


        private void BtnLote_Formato_Click(object? sender, EventArgs e)
        {
            RptLote rptLote = new();
            rptLote.SaveFormatLote();
        }


        private void Edit_Lote_Click(object? sender, EventArgs e)
        {
            LoteModel? model = sender as LoteModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmLoteGetById frm = new(model);
            frm.eRefresh += new EventHandler(Manzana_Actualiza_Click);
            Formu.Show(frm, this.MdiParent);
        }

        private void Delete_Lote_Click(object? sender, EventArgs e)
        {
            LoteModel? model = sender as LoteModel;
            LoteBusiness bLote = new();
            bLote.Delete(model);
            this.Info("Se elimino el registro.");
            GetAllManzana();
        }

        private void Manzana_Actualiza_Click(object? sender, EventArgs e) => GetAllManzana();

        private void Lote_EstReg_Click(object? sender, EventArgs e)
        {
            LoteModel? model = (LoteModel?)sender;
            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                Id = model.CoLote,
                CoEstReg = model.CoEstReg
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshStateLote;
            Formu.Show(frm, this.MdiParent);
        }

        private void Manzana_EstReg_Click(object? sender, EventArgs e)
        {
            ManzanaModel? model = (ManzanaModel?)sender;
            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                Id = model.CoManzana,
                CoEstReg = model.CoEstReg
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshStateManzana;
            Formu.Show(frm, this.MdiParent);
        }

        private void OnRefreshStateManzana(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
            ManzanaBusiness bManzana = new();
            bManzana.UpdateState(new ManzanaModel() { CoEmpresa = model.CoEmpresa, CoManzana = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");
            GetAllManzana();
        }

        private void OnRefreshStateLote(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
            LoteBusiness bLote = new();
            bLote.UpdateState(new LoteModel() { CoEmpresa = model.CoEmpresa, CoLote = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");
            GetAllManzana();
        }
        private void GetAllManzana()
        {
            ManzanaBusiness bManzana = new();
            LoteBusiness bLote = new();

            List<ManzanaModel> ManzanaLst = bManzana.GetAll(new ManzanaModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoEtapa = Model.CoEtapa }).ToList();
            ManzanaLst = ManzanaLst.OrderBy(x => x.NoManzana).ToList();

            IEnumerable<LoteModel> LoteLst = bLote.GetAll(new LoteModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoProyecto = Model.CoProyecto,
                CoEtapa = Model.CoEtapa,
                //CoManzana = CoManzana.SelectedValue.Text().Num()
            }).ToList();

            foreach (ManzanaModel manzana in ManzanaLst)
            {
                manzana.Plano = manzana.BlPlano.Deserializa<PlanoModel>();
                manzana.LoteLst = LoteLst.Where(x => x.CoManzana == manzana.CoManzana).ToList();
                manzana.LoteLst = manzana.LoteLst.OrderBy(x => x.NuLote).ToList();
                foreach (LoteModel lote in manzana.LoteLst)
                {
                    lote.Plano = lote.BlPlano.Deserializa<PlanoModel>();
                }
            }
            GrdManzana.Bind(ManzanaLst);
        }


        public void Edit_Manzana_Click(object? sender, EventArgs e)
        {
            ManzanaModel? model = sender as ManzanaModel;
            model.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;


            FrmManzana frm = new(model);
            frm.eRefresh += new EventHandler(OnRefreshManzana);
            Formu.Show(frm, this.MdiParent);

        }
        public void Delete_Manzana_Click(object? sender, EventArgs e)
        {
            ManzanaModel? model = sender as ManzanaModel;
            ManzanaBusiness bManzana = new();
            bManzana.Delete(model);
            this.Info("Se elimino el registro.");
            GetAllManzana();
        }
        public void OnRefreshManzana(object? sender, EventArgs e) => GetAllManzana();



        //public void OnRefreshEtapaPredio(object? sender, EventArgs e) => GetAllEtapaPredio();
        private void NuTEA_KeyPress(object sender, KeyPressEventArgs e)
        {
            Numeric.ValidateDecimal(sender, e);
        }


    }
}
