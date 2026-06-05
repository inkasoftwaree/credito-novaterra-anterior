using Logistica.Credito.DocPagoAbogado;
using Logistica.Credito.Reporte.Credito;
using Logistica.Credito.Reporte.CreditoAbogado;
using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.CreditoAbogado
{
    public partial class FrmCreditoGetById : Form
    {
        public CreditoModel? Model { get; set; }

        public event EventHandler? RefreshPadre;

        private EtapaModel? Etapa { get; set; }

        public FrmCreditoGetById(CreditoModel? model)
        {
            InitializeComponent();
            GrdDocPago.Visible = false;
            Model = model;
        }

        private void GetById()
        {
            ControlLoad.CboTipoGeneral(CoModoPago, EnuTipoGeneral.Contabilidad.ModoPago_);

            EtapaBusiness bEtapa = new();
            CreditoBusiness bCredito = new();

            Etapa = bEtapa.GetById(new EtapaModel() { CoEmpresa = GlobalWin.Credential?.CoEmpresa, CoEtapa = Model.CoEtapa });
            this.Text = "Credito - Proyecto: " + Etapa.Proyecto.NoProyecto + " - Etapa: " + Etapa.NoEtapa;

            CreditoModel? model = bCredito.GetById(Model, true);

            if (model != null)
            {
                Model = model;
                CoModoPago.SelVal(Model.CoModoPago);


                CoCliente.SetPersona(Model.CoCliente);
                LblDNI.Text = Model.Cliente.NuDocumento;
                CreditoControl.PopulateManzana(CoManzana, Model.CoEtapa);

                if (Model.Lote?.CoManzana != null)
                {
                    CoManzana.SelVal(Model.Lote?.CoManzana);
                    CreditoControl.PopulateLote(CoLote, Model.CoEtapa, Model.Lote?.CoManzana, Model.Lote?.CoLote, true, false);
                    CoLote.SelVal(Model.Lote?.CoLote);
                }

                //Lote_SsCosto.Text = Model.Lote?.SsCosto.NumFormatExcel();

                Model.FeCredito = "00000000";
                //Model.FeCredito.GetFecha(FeCredito);
                SsCostoTotal.Text = Model?.SsCostoTotal.NumFormatExcel(2);



                if (Model.CreditoResumen.QtCuotaPago > 0)
                {
                    CoLote.Enabled = false;
                    CoManzana.Enabled = false;
                    CoCliente.Enabled = false;
                }

                GetDocPagoAll();

            }
            else
            {
                CreditoControl.PopulateManzana(CoManzana, Model.CoEtapa);
                if (Model.Lote?.CoManzana != null)
                {
                    CoManzana.SelectedValue = Model.Lote?.CoManzana;
                    CreditoControl.PopulateLote(CoLote, Model.CoEtapa, Model.Lote?.CoManzana);
                }
            }

        }

        private void FrmCreditoGetById_Load(object sender, EventArgs e)
        {
            GrdDocPagoSetting();
            SsCostoTotal.KeyPress += Numeric.ValidateDecimal;

            //FeCredito.Value = DateTime.Now;
            SsCostoTotal.Text = 0.NumFormatExcel(2);

            CoCliente.TipoPersona = EnuTipoGeneral.TipoPersona.Urbano.Cliente;
            CoCliente.eSelectPersona += OnSelectCliente;

            //GrdCuotaProceso.GetButton("BtnCuotaProcesoNuevo").Enabled=false;
            GetById();
        }

        private void GetDocPagoAll()
        {
            GrdDocPago.Visible = true;
            DocPagoBusiness bDocPago = new();
            DocPagoModel DocPago = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito,
                CoCreditoRef = Model.CoCreditoRef
            };
            List<DocPagoModel> lst = bDocPago.GetAllByCredito(DocPago).ToList();
            lst = lst.OrderByDescending(x => x.FeOperacion).ToList();
            if (lst.Count() > 0)
            {
                DocPagoModel footer = new()
                {
                    SsMonto = lst.Sum(x => x.SsMonto),
                    FlFooter = 1
                };
                footer.NuOperacion = "Totales";

                lst.Add(footer);
            }
            GrdDocPago.Bind(lst);
        }

        private void OnSelectCliente(object? arg1, EventArgs arg2)
        {
            PersonaModel? persona = (PersonaModel?)arg1;
            LblDNI.Text = persona.NoDocumento;
        }

        private void CoManzana_SelectedIndexChanged(object sender, EventArgs e)
        {
            CreditoControl.PopulateLote(CoLote, Model.CoEtapa, CoManzana.SelectedValue.Text().Num(), null, true, false);
        }

        private void CoLote_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetLote();
        }

        private void GetLote()
        {
            LoteBusiness bLote = new();
            LoteModel model = bLote.GetById(new LoteModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoLote = CoLote.SelectedValue.Text().Num() });
            
            if (model != null)
            {
               
                SsCostoTotal.Text = model.SsCosto.NumFormatExcel(2);

                PlanoModel plano = model.BlPlano.Deserializa<PlanoModel>();
                if (plano != null) {
                    LblArea.Text = plano.SsArea.NumFormatExcel(2);
                }
                
            }
        }


        private void BtnSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

        private void BtnCreditoGraba_Click(object sender, EventArgs e)
        {
            CreditoBusiness bCredito = new();
            CuotaProcesoBusiness bCuotaProceso = new();

            PersonaModel? Cliente = CoCliente.GetPersona;
            Model.CoModoPago = CoModoPago.SelectedValue.Text().Num();


            Model.CoCliente = Cliente?.CoPersona;
            Model.CoLote = CoLote.SelectedValue.Text().Num();


            Model.CoEstadoBono = null;

            Model.FeCredito = "00000000";
            //Model.FeCredito = FeCredito.SetFecha();
            Model.SsCostoTotal = SsCostoTotal.Text.Deci();
            Model.SsDescuento = 0;

            Model.CoVendedor = null;


            if (!Formu.IsModelValid(Model)) { return; }

            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoCredito = bCredito.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bCredito.Update(Model);
            }
            this.Success("Se actualizo el registro.");
            GetById();
            RefreshPadre(Model, null);
        }

        private void BtnCambioTitularidadSale_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Dispose();
        }
        private void BtnCuotaExporta_Click(object sender, EventArgs e)
        {
            RptCuota rpt = new();
            rpt.Xlsx(Model);
        }

        private void BtnCambioLote_Click(object sender, EventArgs e)
        {
            CoLote.Enabled = true;
            CoManzana.Enabled = true;
        }





        private void GrdDocPagoSetting()
        {
            MasterDetailSettingModel Ms = new();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += BtnDocPagoNuevo_Click;
            BtnNuevo.Text = "Nuevo";
            Ms.SettingMaster.ButtonLst.Add(BtnNuevo);

            Button BtnExporta = new Button();
            BtnExporta.Click += BtnDocPagoExporta_Click;
            BtnExporta.Text = "Exportar";
            Ms.SettingMaster.ButtonLst.Add(BtnExporta);

            Ms.SettingMaster.HeaderLst = new List<HeaderModel> {
               new() { Title="Fecha", Name= "FeOperacion", Col=1,TypeData = eGrid.TypeData.Date, TypeControl=eGrid.TypeControl.ColumnTooltip},
               new() { Title="Banco", Name= "NoBancoSigla", Col=1},
               new() { Title="Operación", Name= "NuOperacion", Col=1},
               new() { Title="POS-Autorización", Name= "NuOperacion2", Col=1},
               new() { Title="Monto", Name= "SsMonto", Col=1,TypeData = eGrid.TypeData.Decimal},
               new() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = DocPagoDelete_Click },
                new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click=DocPagoEdit_Click }
            };
            Ms.SettingMaster.Title = "Listado de Comprobantes";
            Ms.SettingMaster.FlDetails = 0;
            GrdDocPago.Setting(Ms);
        }


        private void DocPagoEdit_Click(object? sender, EventArgs e)
        {
            DocPagoModel? model = (DocPagoModel)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmDocPagoGetById frm = new(model);
            frm.eRefresh += new EventHandler(OnRefreshDocPago);
            Formu.Show(frm, this.MdiParent);
        }

        private void DocPagoDelete_Click(object? sender, EventArgs e)
        {
            DocPagoModel? model = sender as DocPagoModel;
            DocPagoBusiness bDocPago = new();
            bDocPago.Delete(model);
            this.Info("Se elimino el registro.");
            GetById();
        }

        private void BtnDocPagoExporta_Click(object? sender, EventArgs e)
        {
            RptDocPago rpt = new();
            rpt.Xlsx(new CreditoModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoProyecto = Model.CoProyecto,
                CoEtapa = Model.CoEtapa,
                CoCredito = Model.CoCredito
            });
        }

        private void BtnDocPagoNuevo_Click(object? sender, EventArgs e)
        {
            DocPagoModel DocPago = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoProyecto = Model.CoProyecto,
                CoCredito = Model.CoCredito,
                CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo
            };
            FrmDocPagoGetById frm = new(DocPago);
            frm.eRefresh += OnRefreshDocPago;
            Formu.Show(frm, this.MdiParent);
        }


        public void OnRefreshDocPago(object? sender, EventArgs e) => GetDocPagoAll();

    }


}
