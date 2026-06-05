using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.ContabilidadBusiness;
using Mozo.Control;
using Mozo.Model.Contabilidad;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Contabilidad.TipoCambio
{
    public partial class FrmTipoCambioIndex : Form
    {
        public FrmTipoCambioIndex()
        {
            InitializeComponent();
        }



        private void FrmTipoCambioIndex_Load(object sender, EventArgs e)
        {
            GrdTipoCambioConfig();
            FeTipoCambioMes.Format = DateTimePickerFormat.Custom;
            FeTipoCambioMes.CustomFormat = "dd/MM/yyyy";
        }
        private void BtnLast_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnNext_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnPrevius_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnFirst_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void GrdTipoCambioConfig()
        {
            SettingDvModel st = new();
            st.Pagging = true;
            GrdTipoCambio.BtnFirst.Click -= BtnFirst_Click;
            GrdTipoCambio.BtnFirst.Click += BtnFirst_Click;

            GrdTipoCambio.BtnPrevius.Click -= BtnPrevius_Click;
            GrdTipoCambio.BtnPrevius.Click += BtnPrevius_Click;

            GrdTipoCambio.BtnNext.Click -= BtnNext_Click;
            GrdTipoCambio.BtnNext.Click += BtnNext_Click;

            GrdTipoCambio.BtnLast.Click -= BtnLast_Click;
            GrdTipoCambio.BtnLast.Click += BtnLast_Click;

            st.ButtonLst = new List<Button>();

            Button BtnNuevo = new Button();
            BtnNuevo.Click += TipoCambio_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            st.ShowSearch = false;

            st.HeaderLst = new List<HeaderModel> {
                new HeaderModel() { Title="Fecha", Name= "FeTipoCambio",TypeData = eGrid.TypeData.Date,Col=1 },
                new HeaderModel() { Title="Compra", Name= "SsTipoCambioCompra",TypeData = eGrid.TypeData.Decimal,Col=1 },
                new HeaderModel() { Title="Venta", Name= "SsTipoCambioVEnta",TypeData = eGrid.TypeData.Decimal, Col=1  } ,
                new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click=TipoCambio_Delete_Click },
                new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click=TipoCambio_Edit_Click }
            };

            GrdTipoCambio.Titulo = "Tipo Cambio";

            GrdTipoCambio.Row_Paint -= TipoCambio_Row_Paint;
            GrdTipoCambio.Row_Paint += TipoCambio_Row_Paint;

            GrdTipoCambio.Search_KeyPress -= TipoCambio_Search_KeyPress;
            GrdTipoCambio.Search_KeyPress += TipoCambio_Search_KeyPress;


            GrdTipoCambio.Actualiza_Click -= TipoCambio_Actualiza_Click;
            GrdTipoCambio.Actualiza_Click += TipoCambio_Actualiza_Click;
            GrdTipoCambio.Config(st);
        }

        private void GetAll(int? pageIndex = 0, string? noInputSearch = null)
        {
            TipoCambioBusiness bTipoCambio = new();
            IEnumerable<TipoCambioModel> lst = bTipoCambio.GetAll(new TipoCambioModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                FeTipoCambioMes = FeTipoCambioMes.Value.ToString("yyyyMM"),
                PageIndex = pageIndex
            });
            GrdTipoCambio.Titulo = "Mes de " + FeTipoCambioMes.Value.ToString("dd/yyyy");

            GrdTipoCambio.Bind(lst);
        }

        private void TipoCambio_Row_Paint(object? sender, GridEventArgs e)
        {
            if (e.Row != null)
            {
                TipoCambioModel? model = (TipoCambioModel)e.Model;

                if (model.FlAutomatico == 1)
                {

                    e.Row.Cells["FeTipoCambio"].Style.ForeColor = Color.Red;
                    e.Row.Cells["SsTipoCambioCompra"].Style.ForeColor = Color.Red;
                    e.Row.Cells["SsTipoCambioVenta"].Style.ForeColor = Color.Red;
                }

            }
        }

        private void TipoCambio_Actualiza_Click(object? sender, EventArgs e) => GetAll();

        private void TipoCambio_Search_KeyPress(object? sender, EventArgs e) => GetAll(null, (string?)sender);

        private void TipoCambio_Nuevo_Click(object? sender, EventArgs e)
        {
            TipoCambioModel? model = new();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoMoneda = EnuTipoGeneral.Contabilidad.Moneda.Dolar;
            model.FlAutomatico = 0;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmTipoCambioGetById frm = new(model);
            frm.eRefresh += new EventHandler(OnRefresh);
            Formu.Show(frm, this.MdiParent);
        }


        //private void RefreshState(object? sender, EventArgs e)
        //{
        //    BaseModel? model = (BaseModel)sender;
        //    TipoBusiness bTipo = new();
        //    bTipo.UpdateState(new TipoModel() { CoEmpresa = model.CoEmpresa, CoTipo = model.Id, CoEstReg = model.CoEstReg, CoGrupo = model.CoGrupo });
        //    "Se actualizo el estado.".showInformation();
        //    GetAll();
        //}


        public void TipoCambio_Edit_Click(object? sender, EventArgs e)
        {
            TipoCambioModel? model = sender as TipoCambioModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmTipoCambioGetById frm = new(model);
            frm.eRefresh += new EventHandler(OnRefresh);
            Formu.Show(frm, this.MdiParent);
        }
        public void TipoCambio_Delete_Click(object? sender, EventArgs e)
        {
            TipoCambioModel? model = sender as TipoCambioModel;
            TipoCambioBusiness bTipoCambio = new();
            bTipoCambio.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }
        private void BtnTipoSale_Click(object? sender, EventArgs e)
        {
            this.Hide2();
        }
        public void OnRefresh(object? sender, EventArgs e)
        {
            //ProyectoModel? model = sender as ProyectoModel;
            GetAll();
        }
        private void BtnTipoBusca_Click(object sender, EventArgs e)
        {
            GetAll();
        }


    }
}
