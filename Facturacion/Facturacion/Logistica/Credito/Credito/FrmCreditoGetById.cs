using Logistica.Credito.Reporte.Credito;
using Logistica.Helper;


using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Credito.Credito
{
    public partial class FrmCreditoGetById : Form
    {
        public CreditoModel? Model { get; set; }

        public event EventHandler? RefreshPadre;

        private EtapaModel? Etapa { get; set; }
        private bool FlLoad = false;
        public FrmCreditoGetById(CreditoModel? model)
        {
            InitializeComponent();

            this.Load += this.FrmCreditoGetById_Load;
            this.CoManzana.SelectedIndexChanged += this.CoManzana_SelectedIndexChanged;
            this.CoLote.SelectedIndexChanged += this.CoLote_SelectedIndexChanged;
            this.CoModoPago.SelectedIndexChanged += this.CoModoPago_SelectedIndexChanged;
            this.CoVendedor.SelectedIndexChanged += this.CoVendedor_SelectedIndexChanged;
            this.BtnCreditoGraba.Click += this.BtnCreditoGraba_Click;
            this.BtnCreditoSale.Click += this.BtnCreditoSale_Click;
            this.TabCredito.SelectedIndexChanged += this.TabCredito_SelectedIndexChanged;
            this.CoBono.SelectedValueChanged += CoBono_SelectedValueChanged;
            this.CoVendedor.SelectedIndexChanged += CoVendedor_SelectedIndexChanged;

            MnuCuotaNuevoPenalidad.Click += MnuCuotaNuevoPenalidad_Click;
            MnuCuotaNuevoInicial.Click += MnuCuotaNuevoInicial_Click;
            MnuCuotaNuevoSeparacion.Click += MnuCuotaNuevoSeparacion_Click;
            MnuCuotaNuevoAbono.Click += MnuCuotaNuevoAbono_Click;

            Model = model;
        }
        private void GetById()
        {
            ControlLoad.CboTipo(CoEstadoBono, EnuTipo.Urbano.EstadoBono, ".:Seleccionar:.");
            ControlLoad.CboTipoGeneral(CoModoPago, EnuTipoGeneral.Contabilidad.ModoPago_);
            CreditoControl.PopulateBono(CoBono);
            CreditoControl.PopulateVendedor(CoVendedor);

            EtapaBusiness bEtapa = new();
            CreditoBusiness bCredito = new();

            Etapa = bEtapa.GetById(new EtapaModel() { CoEmpresa = GlobalWin.Credential?.CoEmpresa, CoEtapa = Model.CoEtapa });
            this.Text = "Credito - Proyecto: " + Etapa.Proyecto.NoProyecto + " - Etapa: " + Etapa.NoEtapa;

            CreditoModel? model = bCredito.GetById(Model, true);

            if (model != null)
            {
                Model = model;
                CoModoPago.SelVal(Model.CoModoPago);
                PlanoModel plano = model.Lote.BlPlano.Deserializa<PlanoModel>();

                if (Model.Lote.TxDescripcionPlano.NoNulo())
                {
                    LblLote.Image = Properties.Resources.QuestionSmall;
                    LblLote.Click += (sender, e) =>
                    {
                        this.Info(Model.Lote?.TxDescripcionPlano, true);
                    };
                }
                else
                {
                    LblLote.Image = null;
                    LblLote.Click += null;
                }


                //this.Success(Model.Lote?.TxDescripcionPlano);

                CoCredito.Text = Model.CoCredito.Text();
                CoCreditoRef.Text = Model.CoCreditoRef.Text();
                CoCliente.SetPersona(Model.CoCliente);
                CreditoControl.PopulateManzana(CoManzana, Model.CoEtapa);

                if (Model.Lote?.CoManzana != null)
                {
                    CoManzana.SelVal(Model.Lote?.CoManzana);
                    CreditoControl.PopulateLote(CoLote, Model.CoEtapa, Model.Lote?.CoManzana, Model.Lote?.CoLote);
                    CoLote.SelVal(Model.Lote?.CoLote);
                }

                Lote_SsCosto.Text = Model.Lote?.SsCosto.NumFormatExcel();

                CoBono.SelVal(Model.CoBono);
                CoEstadoBono.SelVal(Model.CoEstadoBono);

                Action line = () => Console.WriteLine();

                Model.FeCredito.GetFecha(FeCredito);
                SsCostoTotal.Text = Model?.SsCostoTotal.NumFormatExcel(2);
                ToolTip TlpCostoTotal = new ToolTip();
                if (Model?.SsCostoTotal != (Model.Lote?.SsCosto - Model.Bono.SsBono))
                {
                    LblCostoTotal.Image = Properties.Resources.QuestionSmall;
                    SsCostoTotal.BackColor = Color.LightCoral;
                    LblCostoTotal.Click += (sender, e) =>
                    {
                        this.Info("El monto del lote es diferente al costo total registrado", true);
                    };


                }
                else
                {
                    LblCostoTotal.Image = null;
                    SsCostoTotal.BackColor = Color.White;
                    TlpCostoTotal.RemoveAll();
                    LblCostoTotal.Click += (sender, e) =>
                    {
                        LblCostoTotal.Click += null;
                    };
                }


                SsDescuento.Text = Model?.SsDescuento.NumFormatExcel(2);


                CoVendedor.SelVal(Model.CoVendedor);


                FlEntregado.Checked = Model.FlEntregado == 1 ? true : false;
                GpbContrato.Enabled = FlEntregado.Checked;
                FlContratoSeparacion.Checked = Model.FlContratoSeparacion == 1 ? true : false;
                FlContratoNovaterra.Checked = Model.FlContratoNovaterra == 1 ? true : false;
                FlFormularioSTP.Checked = Model.FlFormularioSTP == 1 ? true : false;
                FlCronograma.Checked = Model.FlCronograma == 1 ? true : false;
                FlVoucherPago.Checked = Model.FlVoucherPago == 1 ? true : false;
                FlDniPropietario.Checked = Model.FlDniPropietario == 1 ? true : false;
                FlDniCargaFamiliar.Checked = Model.FlDniCargaFamiliar == 1 ? true : false;



                if (Model.CoContrato == null)
                {
                    GetContratoByVendedor(Model.CoVendedor, Model.CoModoPago);
                }
                else
                {
                    SsComision.Text = Model.SsComision.NumFormatExcel();
                }

                GrpResumen.Visible = true;
                SsFinanciamiento.Text = Model.SsFinanciamento.NumFormatExcel(2);
                LblResumen_SsAmortizacionPagoCredito.Text = Model.CreditoResumen.SsAmortizacionPagoCredito.NumFormatExcel(2);

                LblResumen_SsInteresPagoCredito.Text = Model.CreditoResumen.SsInteresPagoCredito.NumFormatExcel(2);
                LblResumen_SsMoraPagoCredito.Text = Model.CreditoResumen.SsMoraPagoCredito.NumFormatExcel(2);

                LblResumen_TotalPagado.Text = (Model.CreditoResumen.SsAmortizacionPagoCredito + Model.CreditoResumen.SsInteresPagoCredito + Model.CreditoResumen.SsMoraPagoCredito).NumFormatExcel(2);

                LblResumen_QtCuotaVencio.Text = Model.CreditoResumen.QtCuotaVencio.NumFormatExcel(0);
                LblResumen_QtCuotaPago.Text = Model.CreditoResumen.QtCuotaPago.NumFormatExcel(0);

                LblResumen_TotalDeuda.Text = (Model.SsFinanciamento - Model.CreditoResumen.SsAmortizacionPagoCredito).NumFormatExcel(2);

                if (Model.CreditoResumen.QtCuotaPago > 0)
                {
                    CoLote.Enabled = false;
                    CoManzana.Enabled = false;
                    CoCliente.Enabled = false;
                }


                GetAllCuotaProceso();
                GetAllComision();
                GetAllCuota();
                GetAllBoleta();
                GetAllDocPago();
                GrdComision.Visible = true;
                //GetAllCambioTitulo();

                //int QtCuotaProceso = Model.CuotaProcesoLst.Count();

                //if (QtCuotaProceso == 1)
                //{
                MnuCuotaNuevoAbono.Enabled = Model.CreditoResumen.QtCuotaVencio > 0 ? false : true;




                CuotaProcesoModel? CuotaProceso = Model.CuotaProceso;
                if (CuotaProceso.ResumenCuotaProceso != null)
                {
                    //VErficar en q ue momento se puede hacer un nuevo cronograma
                    GrdCuotaProceso.GetButton("BtnCuotaProcesoNuevo").Enabled = CuotaProceso.ResumenCuotaProceso.QtCuotaAutomatico > 0 && (CuotaProceso.ResumenCuotaProceso.QtCuotaAutomatico == CuotaProceso.ResumenCuotaProceso.QtCuotaAutomaticoPagado) ? true : false;
                    CoModoPago.Enabled = CuotaProceso.ResumenCuotaProceso.QtCuotaAutomatico > 0 ? false : true;
                }
                else
                {
                    CoModoPago.Enabled = true;
                }
                //else
                //{
                //    CoModoPago.Enabled = true;

                //    MnuCuotaNuevoSeparacion.Enabled = true;
                //    MnuCuotaNuevoInicial.Enabled = true;

                //    MnuCuotaNuevoAbono.Enabled = false;
                //    GrdCuotaProceso.EnabledButton("BtnCuotaProcesoNuevo", false);
                //}

                //}
                //else if (QtCuotaProceso > 1)
                //{
                //    MnuCuotaNuevoInicial.Enabled = false;
                //    MnuCuotaNuevoSeparacion.Enabled = false;
                //    MnuCuotaNuevoAbono.Enabled = Model.CreditoResumen.QtCuotaVencio > 0 ? false : true;
                //    CoModoPago.Enabled = false;
                //}
            }
            else
            {
                CreditoControl.PopulateManzana(CoManzana, Model.CoEtapa);
                if (Model.Lote?.CoManzana != null)
                {
                    CoManzana.SelectedValue = Model.Lote?.CoManzana;
                    CreditoControl.PopulateLote(CoLote, Model.CoEtapa, Model.Lote?.CoManzana);
                }
                CoVendedor.SelectedValue = GlobalWin.Credential?.CoPersona;

            }

        }
        private void FrmCreditoGetById_Load(object? sender, EventArgs e)
        {
            GrdComisionConfig();
            GrdDocPagoConfig();
            GrdCuotaConfig();
            GrdCuotaProcesoConfig();
            GrdDocumentoConfig();

            SsCostoTotal.KeyPress += Numeric.ValidateDecimal;
            SsDescuento.KeyPress += Numeric.ValidateDecimal;

            CoCreditoRef.KeyPress += Numeric.ValidateNumeric;

            FeCredito.Value = DateTime.Now;
            SsCostoTotal.Text = 0.NumFormatExcel(2);
            SsDescuento.Text = 0.NumFormatExcel(2);

            GrpResumen.Visible = false;
            CoCliente.TipoPersona = EnuTipoGeneral.TipoPersona.Urbano.Cliente;

            TabCredito.SelectedIndexChanged -= TabCredito_SelectedIndexChanged;
            TabCredito.SelectedIndexChanged += TabCredito_SelectedIndexChanged;


            CoEstadoBono.MaxDropDownItems = 10;
            CoEstadoBono.IntegralHeight = false;
            CoEstadoBono.DrawMode = DrawMode.OwnerDrawFixed;
            CoEstadoBono.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEstadoBono.DrawItem += CoEstadoBono_DrawItem;


            CoBono.SelectionChangeCommitted -= CoBono_SelectedValueChanged;
            CoBono.SelectionChangeCommitted += CoBono_SelectedValueChanged;
            GrdComision.Visible = false;

            //GrdCuotaProceso.GetButton("BtnCuotaProcesoNuevo").Enabled=false;
            GetById();
            FlLoad = true;
        }




        private void CoEstadoBono_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index >= 0)
            {
                TipoModel? model = CoEstadoBono.Items[e.Index] as TipoModel;

                var txt = CoEstadoBono.GetItemText(CoEstadoBono.Items[e.Index]);
                // var color = (Color)CoEstadoBono.Items[e.Index];

                Color color = System.Drawing.ColorTranslator.FromHtml(model.NoColor);

                var r1 = new Rectangle(e.Bounds.Left + 1, e.Bounds.Top + 1,
                    2 * (e.Bounds.Height - 2), e.Bounds.Height - 2);
                var r2 = Rectangle.FromLTRB(r1.Right + 2, e.Bounds.Top,
                    e.Bounds.Right, e.Bounds.Bottom);
                using (var b = new SolidBrush(color))
                    e.Graphics.FillRectangle(b, r1);
                e.Graphics.DrawRectangle(Pens.Black, r1);
                TextRenderer.DrawText(e.Graphics, txt, CoEstadoBono.Font, r2,
                    CoEstadoBono.ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }
        private void CoManzana_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CreditoControl.PopulateLote(CoLote, Model.CoEtapa, CoManzana.SelectedValue.Text().Num());
        }
        private void CoLote_SelectedIndexChanged(object? sender, EventArgs e)
        {
            GetLote();
        }
        private void GetLote()
        {
            BonoModel? Bono = (BonoModel?)CoBono.SelectedItem;

            if (Bono == null)
            {
                "Seleccione el Bono.".Answer();
                return;
            }
            LoteBusiness bLote = new();
            LoteModel model = bLote.GetById(new LoteModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoLote = CoLote.SelectedValue.Text().Num() });
            if (model != null)
            {
                Lote_SsCosto.Text = model.SsCosto.NumFormatExcel(2);

                SsCostoTotal.Text = ((model.SsCosto ?? 0) - (Bono.SsBono ?? 0)).NumFormatExcel(2);

                if (Model.Lote?.SsCosto != null)
                {
                    if (Model.Lote?.SsCosto != model.SsCosto)
                    {
                        this.Warning("El costo del lote seleccionado es diferente al costo existente");
                    }
                }
            }
        }

        private void TabCredito_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (Model.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                TabCredito.SelectedTab = TabCreditoCredito;
            }
        }
        private void BtnCreditoSale_Click(object? sender, EventArgs e)
        {
            this.Hide();
            this.Dispose();
        }

        private void BtnCreditoGraba_Click(object? sender, EventArgs e)
        {
            CreditoBusiness bCredito = new();
            CuotaProcesoBusiness bCuotaProceso = new();

            PersonaModel? Cliente = CoCliente.GetPersona;
            Model.CoModoPago = CoModoPago.SelectedValue.Text().Num();

            Model.CoCreditoRef = CoCreditoRef.Text.Num();
            Model.CoCliente = Cliente?.CoPersona;
            Model.CoLote = CoLote.SelectedValue.Text().Num();

            Model.CoBono = CoBono.SelectedValue.Text().Num();
            if (Model.CoBono != null)
            {
                Model.CoEstadoBono = CoEstadoBono.SelectedValue.Text().Num();
            }
            else
            {
                Model.CoEstadoBono = null;
            }

            Model.FeCredito = FeCredito.SetFecha();
            Model.SsCostoTotal = SsCostoTotal.Text.Deci();
            Model.SsDescuento = SsDescuento.Text.Deci();

            Model.CoVendedor = CoVendedor.SelectedValue.Text().Num();

            Model.FlEntregado = FlEntregado.Checked == true ? 1 : 0;
            Model.FlContratoSeparacion = FlContratoSeparacion.Checked == true ? 1 : 0;
            Model.FlContratoNovaterra = FlContratoNovaterra.Checked == true ? 1 : 0;
            Model.FlFormularioSTP = FlFormularioSTP.Checked == true ? 1 : 0;
            Model.FlCronograma = FlCronograma.Checked == true ? 1 : 0;
            Model.FlVoucherPago = FlVoucherPago.Checked == true ? 1 : 0;
            Model.FlDniPropietario = FlDniPropietario.Checked == true ? 1 : 0;
            Model.FlDniCargaFamiliar = FlDniCargaFamiliar.Checked == true ? 1 : 0;


            if (!Formu.IsModelValid(Model)) { return; }

            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoCredito = bCredito.Insert(Model);
                GrabaCuotaProceso();
                Comision_Graba();
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bCredito.Update(Model);
                GrabaCuotaProceso();
                Comision_Graba();
            }
            this.Success("Se grabaron los cambios");
            GetById();
            if (RefreshPadre != null)
                RefreshPadre(Model, null);

        }
        private void CoModoPago_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (CoModoPago.SelectedValue == null) { return; }
            GetContratoByVendedor(CoVendedor.SelectedValue.Text().Num(), CoModoPago.SelectedValue.Text().Num());
            // ctrCuotaProceso.OnRefreshModoPago(CoModoPago.SelectedValue.Text().Num());
        }


        private void BtnCuotaExporta_Click(object? sender, EventArgs e)
        {
            RptCuota rpt = new();
            rpt.Xlsx(Model);
        }

        private void BtnCambioLote_Click(object? sender, EventArgs e)
        {
            CoLote.Enabled = true;
            CoManzana.Enabled = true;
        }

        private void CoBono_SelectedValueChanged(object? sender, EventArgs e)
        {
            if (!FlLoad) return;
            BonoModel? Bono = (BonoModel?)CoBono.SelectedItem;
            if (Bono == null)
            {
                "Seleccione el Bono.".Answer();
                return;
            }

            SsCostoTotal.Text = (Lote_SsCosto.Text.Deci() - (Bono.SsBono ?? 0)).NumFormatExcel(2);

            //if (Bono.CoBono == null)
            //{
            //    CoEstadoBono.SelectedIndex= 0;   
            //}
        }

        private void CoVendedor_SelectedIndexChanged(object? sender, EventArgs e)
        {
            GetContratoByVendedor(CoVendedor.SelectedValue.Text().Num(), CoModoPago.SelectedValue.Text().Num());
        }

        private void FlEntregado_CheckedChanged(object sender, EventArgs e) => GpbContrato.Enabled = FlEntregado.Checked;

      
    }
}
