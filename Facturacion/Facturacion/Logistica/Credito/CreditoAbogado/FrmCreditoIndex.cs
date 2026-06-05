using Logistica.Credito.Reporte.CreditoAbogado;
using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.CreditoAbogado
{
    public partial class FrmCreditoIndex : Form
    {
        public FrmCreditoIndex()
        {
            InitializeComponent();
        }


        // //  private void ButtonDynamic_Click(object sender, EventArgs e)
        public void BtnCreditoNuevo_Click(object sender, EventArgs e)
        {
            if (CoProyecto.SelectedValue.Text().Num() is null)
            {
                MessageBox.Show("Seleccione el Proyecto");
                return;
            }

            if (CoEtapa.SelectedValue.Text().Num() is null)
            {
                MessageBox.Show("Seleccione la Etapa");
                return;
            }

            CreditoModel model = new();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoProyecto = CoProyecto.SelectedValue.Text().Num();
            model.CoEtapa = CoEtapa.SelectedValue.Text().Num();
            model.Lote = new() { CoLote = CoLote.SelectedValue.Text().Num(), CoManzana = CoManzana.SelectedValue.Text().Num() };
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmCreditoGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
        private void GrdCreditoSetting()
        {
            MasterDetailSettingModel Ms = new();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += BtnCreditoNuevo_Click;
            BtnNuevo.Text = "Nuevo";
            Ms.SettingMaster.ButtonLst.Add(BtnNuevo);

            Button BtnExporta = new Button();
            BtnExporta.Click += BtnCreditoExporta_Click;
            BtnExporta.Text = "Exportar";
            Ms.SettingMaster.ButtonLst.Add(BtnExporta);

            Ms.SettingMaster.HeaderLst = new List<HeaderModel> {
                new() { Title="Modo", Name= "NoModoPago", Col=1 },
                new() { Title="Cliente", Name= "Cliente.NoNombreCompleto", Col=2, },
                new() { Title="Documento", Name= "Cliente.NoDocumento", Col=1 },
                new() { Title="Manzana", Name= "Lote.NoManzana",Col=1  },
                new() { Title="Lote", Name= "Lote.NuLote", TypeData = eGrid.TypeData.Number,Col=1 },
                new() { Title="Monto", Name= "SsCostoTotal", TypeData = eGrid.TypeData.Decimal,Col=1},
                new() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton,Event_Click=CreditoDelete_Click },
                new() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton,Event_Click=Credito_Edit_Click }
            };
            Ms.SettingMaster.ShowSearch = true;
            GrdCredito.Search_KeyPress -= Credito_Search_KeyPress;
            GrdCredito.Search_KeyPress += Credito_Search_KeyPress;

            Ms.SettingMaster.Title = "Listado de Clientes";
            Ms.SettingMaster.FlDetails = 0;
            GrdCredito.Setting(Ms);
        }

        private void GetAll(string? noInputSearch = null)
        {
            if (CoEtapa.SelectedValue == null) { MessageBox.Show("Seleccione la Etapa"); return; }

            CreditoBusiness bCredito = new();
            int? coCredito = null;
            if (noInputSearch.EsNumero())
            {
                coCredito = noInputSearch.Num();
                noInputSearch = null;
            }

            List<CreditoModel> lst = bCredito.GetAll(new CreditoModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoProyecto = CoProyecto.SelectedValue.Text().Num(),
                CoEtapa = CoEtapa.SelectedValue.Text().Num(),
                NoInputSearch = noInputSearch,
                Lote = new() { CoManzana = CoManzana.SelectedValue.Text().Num(), CoLote = CoLote.SelectedValue.Text().Num() },
                CoModoPago = CoModoPago.SelectedValue.Text().Num(),
                CoEstReg = null,
                CoMotivoAnulacion = null,
                CoCredito = coCredito
            }).ToList();
            lst = lst.OrderBy(x => x.Lote.NoManzana).ThenBy(y => y.Lote.NuLote).ToList();


            GrdCredito.Bind(lst);
        }
        private void Credito_Search_KeyPress(object? sender, EventArgs e) => GetAll((string?)sender);


        public void Credito_Row_Paint(object sender, GridEventArgs e)
        {
            if (e.Row != null)
            {
                CreditoModel? model = e.Model as CreditoModel;

                if (model.CoEstadoBono != null)
                {
                    Color color = System.Drawing.ColorTranslator.FromHtml(model.NoEstadoBonoColor);

                    e.Row.Cells["NoModoPago"].Style.BackColor = color;
                    e.Row.Cells["NoModoPago"].ToolTipText = model.NoEstadoBono;
                }

            }
        }



        public void Credito_Edit_Click(object? sender, EventArgs e)
        {
            CreditoModel? model = sender as CreditoModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmCreditoGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
        public void CreditoDelete_Click(object? sender, EventArgs e)
        {
            CreditoModel? model = sender as CreditoModel;
            CreditoBusiness bCredito = new();
            bCredito.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }
        public void Refresh(object? sender, EventArgs e)
        {
            //ProyectoModel? model = sender as ProyectoModel;
            GetAll();
        }

        private void BtnSale_Click(object? sender, EventArgs e)
        {
            this.Hide2();
        }

        private void BtnCreditoBusca_Click(object sender, EventArgs e)
        {
            GetAll();
        }

        private void FrmCreditoIndex_Load(object sender, EventArgs e)
        {
            GrdCreditoSetting();
            CreditoControl.PopulateProyecto(CoProyecto);
            CreditoControl.PopulateEtapa(CoEtapa);
            ControlLoad.CboTipoGeneral(CoModoPago, EnuTipoGeneral.Contabilidad.ModoPago_, ".:Todos:.", false);
            //ControlLoad.CboTipoGeneral(CoEstReg, EnuTipoGeneral.EstadoRegistro_, ".:Todos:.", false);

            GrdCreditoSetting();
        }

        private void CoEtapa_SelectedIndexChanged(object sender, EventArgs e)
        {
            CreditoControl.PopulateManzana(CoManzana, CoEtapa.SelectedValue.Text().Num());
        }


        private void CoManzana_SelectedIndexChanged(object sender, EventArgs e)
        {
            CreditoControl.PopulateLote(CoLote, CoEtapa.SelectedValue.Text().Num(), CoManzana.SelectedValue.Text().Num(), null, false, false);
        }
        private void BtnCreditoExporta_Click(object? sender, EventArgs e)
        {
            RptDocPago rpt = new();
            rpt.Xlsx(new CreditoModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoProyecto = CoProyecto.SelectedValue.Text().Num(),
                CoEtapa = CoEtapa.SelectedValue.Text().Num(),
                NoInputSearch = GrdCredito.SearchText,
                Lote = new() { CoManzana = CoManzana.SelectedValue.Text().Num(), CoLote = CoLote.SelectedValue.Text().Num() },
                CoModoPago = CoModoPago.SelectedValue.Text().Num()
            });
        }




    }


}
