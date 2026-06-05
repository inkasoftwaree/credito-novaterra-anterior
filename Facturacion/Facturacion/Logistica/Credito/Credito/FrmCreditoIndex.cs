using Logistica.Credito.Plano;
using Logistica.Credito.Reporte.Credito;
using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.Credito
{
    public partial class FrmCreditoIndex : Form
    {
        public FrmCreditoIndex()
        {
            InitializeComponent();
        }


        // //  private void ButtonDynamic_Click(object sender, EventArgs e)
        public void Credito_Nuevo_Click(object? sender, EventArgs e)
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

            SettingDvModel st = new();
            st.Font = new Font("Verdana", 10);
            st.ButtonLst = new List<Button>();

            Button BtnNuevo = new Button();
            BtnNuevo.Click += Credito_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            Button BtnExporta = new Button();
            BtnExporta.Click += Credito_Exporta_Click;
            BtnExporta.Text = "Exportar";
            st.ButtonLst.Add(BtnExporta);

            st.ShowSearch = true;

            st.HeaderLst = new List<HeaderModel> {
                       new HeaderModel() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click=Credito_EstReg_Click },
                    new HeaderModel() { Title="Modo", Name= "NoModoPago", Col=1 },
                    new HeaderModel() { Title="Fecha", Name= "FeCredito",Col=1, TypeData = eGrid.TypeData.Date },
                    new HeaderModel() { Title="Cliente", Name= "Cliente.NoNombreCompleto", Col=2, },
                    new HeaderModel() { Title="Documento", Name= "Cliente.NoDocumento", Col=1 },
                    new HeaderModel() { Title="Manzana", Name= "Lote.NoManzana",Col=1  },
                    new HeaderModel() { Title="Lote", Name= "Lote.NuLote", TypeData = eGrid.TypeData.Number,Col=1 },
                    new HeaderModel() { Title="Financiamiento", Name= "SsFinanciamento", TypeData = eGrid.TypeData.Decimal,Col=1},
                    new HeaderModel() { Title="Cancelado", Name= "CreditoResumen.SsAmortizacionPagoCredito", TypeData = eGrid.TypeData.Decimal,Col=1},
                    new HeaderModel() { Title="Debe", Name= "SsAmorizacionDeuda", TypeData = eGrid.TypeData.Decimal,Col=1 },
                    new HeaderModel() { Title="# Cuota Vencida", Name= "CreditoResumen.QtCuotaVencio", TypeData = eGrid.TypeData.Number,Col=1 },
                    new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton,Event_Click=CreditoDelete_Click },
                    new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton,Event_Click=Credito_Edit_Click }
            };

            GrdCredito.Titulo = "Listado de Creditos";


            GrdCredito.Row_Paint -= Credito_Row_Paint;
            GrdCredito.Row_Paint += Credito_Row_Paint;

            GrdCredito.Search_KeyPress -= Credito_Search_KeyPress;
            GrdCredito.Search_KeyPress += Credito_Search_KeyPress;

            GrdCredito.Config(st);

        }
        private void GetAll()
        {
            string? noInputSearch = GrdCredito.SearchText;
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
                CoEstReg = CoEstReg.SelectedValue.Text().Num(),
                CoMotivoAnulacion = CoMotivoAnulacion.SelectedValue.Text().Num(),
                CoCredito = coCredito
            }).ToList();
            lst = lst.OrderBy(x => x.Lote.NoManzana).ThenBy(y => y.Lote.NuLote).ToList();

            if (ChkVencido.Checked == true)
            {
                lst = lst.FindAll(x => x.CreditoResumen?.QtCuotaVencio > 0);
            }
            if (ChkComisión.Checked == true)
            {
                lst = lst.FindAll(x => x.Comision?.FlPagaEstadoBono2 == 1 || x.Comision?.FlPagaEstadoBono3 == 1);
            }
            GrdCredito.Bind(lst);
        }
        private void Credito_Search_KeyPress(object? sender, EventArgs e) => GetAll();


        public void Credito_Row_Paint(object? sender, GridEventArgs e)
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
        public void Credito_EstReg_Click(object? sender, EventArgs e)
        {
            CreditoModel? model = sender as CreditoModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmCreditoEstReg frm = new(model);
            frm.Refresh += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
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
            GetAll();
        }
        public void Refresh(object? sender, EventArgs e)
        {
            //ProyectoModel? model = sender as ProyectoModel;
            GetAll();
        }

        private void BtnSale_Click(object? sender, EventArgs e)
        {
            this.Hide();
        }



        private void BtnCreditoBusca_Click(object? sender, EventArgs e)
        {
            GetAll();
        }


        private void FrmCreditoIndex_Load(object? sender, EventArgs e)
        {
            CreditoControl.PopulateProyecto(CoProyecto);
            CreditoControl.PopulateEtapa(CoEtapa);
            ControlLoad.CboTipoGeneral(CoModoPago, EnuTipoGeneral.Contabilidad.ModoPago_, ".:Todos:.", false);
            ControlLoad.CboTipoGeneral(CoEstReg, EnuTipoGeneral.EstadoRegistro_, ".:Todos:.", false);
            ControlLoad.CboTipoGeneral(CoMotivoAnulacion, EnuTipoGeneral.Urbano.MotivoAnulacionCredito_, ".:Todos:.", false);


            MnuCreditoResumen.Click += MnuCreditoResumen_Click;
            MnuCreditoDetalle.Click += MnuCreditoDetalle_Click;
            MnuCreditoDetalleComprobante.Click += MnuCreditoDetalleComprobante_Click;
            MnuCreditoDetalleRecibo.Click += MnuCreditoDetalleRecibo_Click;
            MnuCreditoComision.Click += MnuCreditoComision_Click;
            MnuCreditoContrato.Click += MnuCreditoContrato_Click;
            GrdCreditoSetting();

        }

        private void MnuCreditoContrato_Click(object? sender, EventArgs e)
        {
            if (CoEtapa.SelectedValue == null) { MessageBox.Show("Seleccione la Etapa"); return; }
            RptCredito rpt = new();

            rpt.XlsContrato(new CreditoModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoProyecto = CoProyecto.SelectedValue.Text().Num(),
                CoEtapa = CoEtapa.SelectedValue.Text().Num(),
                NoInputSearch = GrdCredito.SearchText,
                Lote = new() { CoManzana = CoManzana.SelectedValue.Text().Num(), CoLote = CoLote.SelectedValue.Text().Num() },
                CoModoPago = CoModoPago.SelectedValue.Text().Num(),
                CoEstReg = CoEstReg.SelectedValue.Text().Num(),
                CoMotivoAnulacion = CoMotivoAnulacion.SelectedValue.Text().Num()
            });
        }

        private void MnuCreditoDetalleRecibo_Click(object? sender, EventArgs e)
        {
            CreditoDetalle(false, true);
        }

        private void MnuCreditoDetalleComprobante_Click(object? sender, EventArgs e)
        {
            CreditoDetalle(true, false);
        }
        private void CreditoDetalle(bool flComprobateOnly = false, bool flReciboOnly = false)
        {
            if (CoEtapa.SelectedValue == null) { MessageBox.Show("Seleccione la Etapa"); return; }
            RptCuota rpt = new();
            rpt.Xlsx(new CreditoModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoProyecto = CoProyecto.SelectedValue.Text().Num(),
                CoEtapa = CoEtapa.SelectedValue.Text().Num(),
                NoInputSearch = GrdCredito.SearchText,
                Lote = new() { CoManzana = CoManzana.SelectedValue.Text().Num(), CoLote = CoLote.SelectedValue.Text().Num() },
                CoModoPago = CoModoPago.SelectedValue.Text().Num(),
                CoEstReg = CoEstReg.SelectedValue.Text().Num(),
                CoMotivoAnulacion = CoMotivoAnulacion.SelectedValue.Text().Num()
            }, flComprobateOnly, flReciboOnly);
        }
        private void MnuCreditoDetalle_Click(object? sender, EventArgs e)
        {
            CreditoDetalle();
        }

        private void MnuCreditoResumen_Click(object? sender, EventArgs e)
        {
            if (CoEtapa.SelectedValue == null) { MessageBox.Show("Seleccione la Etapa"); return; }
            RptCredito rpt = new();

            int flVencido = ChkVencido.Checked == true ? 1 : 0;
            int flComision = ChkComisión.Checked == true ? 1 : 0;

            rpt.GetAll(new CreditoModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoProyecto = CoProyecto.SelectedValue.Text().Num(),
                CoEtapa = CoEtapa.SelectedValue.Text().Num(),
                NoInputSearch = GrdCredito.SearchText,
                Lote = new() { CoManzana = CoManzana.SelectedValue.Text().Num(), CoLote = CoLote.SelectedValue.Text().Num() },
                CoModoPago = CoModoPago.SelectedValue.Text().Num(),
                CoEstReg = CoEstReg.SelectedValue.Text().Num(),
                CoMotivoAnulacion = CoMotivoAnulacion.SelectedValue.Text().Num()
            }, flVencido, flComision);
        }
        private void MnuCreditoComision_Click(object? sender, EventArgs e)
        {
            if (CoEtapa.SelectedValue == null) { MessageBox.Show("Seleccione la Etapa"); return; }
            RptComision rpt = new();
            int flVencido = ChkVencido.Checked == true ? 1 : 0;
            int flComision = ChkComisión.Checked == true ? 1 : 0;
            rpt.GetAll(new CreditoModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoProyecto = CoProyecto.SelectedValue.Text().Num(),
                CoEtapa = CoEtapa.SelectedValue.Text().Num(),
                NoInputSearch = GrdCredito.SearchText,
                Lote = new() { CoManzana = CoManzana.SelectedValue.Text().Num(), CoLote = CoLote.SelectedValue.Text().Num() },
                CoModoPago = CoModoPago.SelectedValue.Text().Num(),
                CoEstReg = CoEstReg.SelectedValue.Text().Num(),
                CoMotivoAnulacion = CoMotivoAnulacion.SelectedValue.Text().Num()
            }, flVencido, flComision);
        }


        private void CoEtapa_SelectedIndexChanged(object sender, EventArgs e)
        {
            CreditoControl.PopulateManzana(CoManzana, CoEtapa.SelectedValue.Text().Num());
        }


        private void CoManzana_SelectedIndexChanged(object sender, EventArgs e)
        {
            CreditoControl.PopulateLote(CoLote, CoEtapa.SelectedValue.Text().Num(), CoManzana.SelectedValue.Text().Num(), null, false, false);
        }
        private void Credito_Exporta_Click(object? sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            Point ptLowerLeft = new Point(0, btnSender.Height);
            ptLowerLeft = btnSender.PointToScreen(ptLowerLeft);
            MnuExporta.Show(ptLowerLeft);
        }

        private void BtnCreditoPlano_Click(object sender, EventArgs e)
        {
            FrmPlano frm = new(new EtapaModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoProyecto = CoProyecto.SelectedValue.Text().Num(), CoEtapa = CoEtapa.SelectedValue.Text().Num() });
            //frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
    }


}
