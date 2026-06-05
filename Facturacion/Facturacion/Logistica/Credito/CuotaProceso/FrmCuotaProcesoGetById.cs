using Logistica.Helper;

using Microsoft.VisualBasic;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

namespace Logistica.Credito.CuotaProceso
{
    public partial class FrmCuotaProcesoGetById : Form
    {
        private CreditoModel? Credito { get; set; }
        private EtapaModel? Etapa { get; set; }
        private CuotaProcesoModel? Model { get; set; }

        public event EventHandler? Refresh;

        private void GetEtapa()
        {
            EtapaBusiness bEtapa = new();
            Etapa = bEtapa.GetById(new EtapaModel() { CoEmpresa = Credito.CoEmpresa, CoEtapa = Credito.CoEtapa });
        }

        private decimal SsSeparacionMasInicial_And_CuotaAndBonoAndCuotaAutomaticoPagado()
        {
            decimal result = 0;
            CuotaProcesoBusiness bCuotaProceso = new();
            List<CuotaProcesoModel> lst = bCuotaProceso.GetAll(new CuotaProcesoModel() { CoEmpresa = Credito.CoEmpresa, CoCredito = Credito.CoCredito }).ToList();
            foreach (CuotaProcesoModel item in lst)
            {
                ResumenCuotaProcesoModel Resumen = item.ResumenCuotaProceso;
                if (Resumen != null)
                {
                    result = result + (Resumen.SsSeparacion ?? 0) + (Resumen.SsInicial ?? 0) + (Resumen.SsAmortizacionCuotaPagado ?? 0) + (Resumen.SsAmortizacionAbonoPagado ?? 0) + (Resumen.SsAmortizacionCuotaAutomaticoPagado ?? 0) + (Resumen.SsAmortizacionCuotaPagado ?? 0);
                }
            }
            return result;
        }

        public FrmCuotaProcesoGetById(CreditoModel? credito)
        {
            InitializeComponent();
            Credito = credito;
            Model = credito.CuotaProceso;
        }

        public void GetById()
        {
            SsFinanciamiento.Text = (Credito.SsFinanciamento - SsSeparacionMasInicial_And_CuotaAndBonoAndCuotaAutomaticoPagado()).NumFormatExcel(2);

            CuotaProcesoBusiness bCuotaProceso = new();
            Model = bCuotaProceso.GetById(new CuotaProcesoModel() { CoEmpresa = Credito.CoEmpresa, CoCuotaProceso = Credito.CoCuotaProceso });

            if (Model != null)
            {
                SsMontoCuota.Text = Model?.SsMontoCuota.NumFormatExcel(2);
                PqInteresMensual.Text = ((Model?.PqInteresMensual ?? 0) * 100).NumFormatExcel(2);
                PqInteresAnual.Text = ((Model?.PqInteresAnual ?? 0) * 100).NumFormatExcel(2);
                QtPeriodo.Text = Model?.QtPeriodo.NumFormatExcel(0);
                Model.FePrimeraCuota.GetFecha(FePrimeraCuota);
            }
            else
            {
                QtPeriodo.Text = "1";
                PqInteresMensual.Text = Etapa.PqTEM.NumFormatExcel(2);
                PqInteresAnual.Text = Etapa.PqTEA.NumFormatExcel(2);
                Model = new();
                Model.CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo;
            }
            PqITF.Text = Etapa.PqITF.NumFormatExcel(4);

            //return Model;
            //TxDescripcion.Text = model.TxDescripcion;
        }
        private void BtnCuotaProcesoSale_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Dispose();
        }


        //private void ProcesaFinanciamiento()
        //{
        //    CuotaProceso.PqInteresAnual = Calculos.PqInteresAnual(CuotaProceso.PqInteresAnual);
        //    CuotaProceso.PqInteresMensual = Calculos.PqInteresMensual(CuotaProceso.PqInteresAnual);
        //    CuotaProceso.QtPeriodo = QtPeriodo.Text.Num();


        //    decimal? SsFinanciado = Credito.SsCostoTotal - (Credito.SsDescuento ?? 0);
        //    CuotaProceso.SsMontoCuota = (decimal)Financial.Pmt((double)CuotaProceso.PqInteresMensual, (double)CuotaProceso.QtPeriodo, (double)-SsFinanciado);


        //    /*Obtener Financimiento total*/
        //    //c.SsTotalFinanciadoInicio = c.SsCuota * c.QtPeriodo;

        //    /*Obtener Interes Total*/
        //    //c.SsInteres = c.SsTotalFinanciadoInicio - c.SsFinanciado;
        //}


        public string Graba(bool FlCredito = false)
        {
            string? mensaje = null;

            CuotaProcesoBusiness bCuotaProceso = new();
            CuotaBusiness bCuota = new();

            if (FlCredito)
            {
                CreditoBusiness bCredito = new();
                Credito = bCredito.GetById(Credito, true);
                Model = Credito.CuotaProceso;
                bCredito.Dispose(); bCredito = null;

                GetEtapa();

                if (Model == null)
                {
                    Model = new();
                    Model.CoEmpresa = Credito.CoEmpresa;
                    Model.CoCredito = Credito.CoCredito;
                    Model.FePrimeraCuota = null;
                    Model.QtPeriodo = 0;
                    Model.PqITF = Credito.CoModoPago == EnuTipoGeneral.Contabilidad.ModoPago.Credito ? Calculos.PqITF(Etapa.PqITF) : 0;
                    Model.PqInteresAnual = Credito.CoModoPago == EnuTipoGeneral.Contabilidad.ModoPago.Credito ? Calculos.PqInteresAnual(Etapa.PqTEA) : 0;
                    Model.PqInteresMensual = Credito.CoModoPago == EnuTipoGeneral.Contabilidad.ModoPago.Credito ? Calculos.PqInteresMensual(Model.PqInteresAnual) : 0;
                    Model.SsMontoCuota = 0;
                    Model.CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo;
                }
                else
                {
                    //cuotaProceso.CoCuotaProceso = modelFind.CoCuotaProceso;
                    Model.FePrimeraCuota = Model.FePrimeraCuota.FechaHtml5();


                    //cuotaProceso.QtPeriodo = modelFind.QtPeriodo;
                    //cuotaProceso.PqInteresAnual = modelFind.PqInteresAnual;
                    //cuotaProceso.PqInteresMensual = modelFind.PqInteresMensual;
                    //cuotaProceso.SsMontoCuota = modelFind.SsMontoCuota;
                    //Model.CoCuotaProceso = bCuotaProceso.Update(Model);
                    Model.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;


                }
            }
            else
            {
                //Model.SsFinanciamiento = Credito.SsFinanciamento - (Credito.CreditoResumen.SsAmortizacionPagoCredito ?? 0);
                Model.CoEmpresa = Credito.CoEmpresa;
                Model.CoCredito = Credito.CoCredito;
                Model.PqITF = Calculos.PqITF(PqITF.Text.Deci());
                Model.PqInteresAnual = Calculos.PqInteresAnual(PqInteresAnual.Text.Deci());
                Model.PqInteresMensual = Calculos.PqInteresMensual(Model.PqInteresAnual);
                Model.FePrimeraCuota = FePrimeraCuota.SetFecha();
                Model.QtPeriodo = QtPeriodo.Text.Num();
            }
            //Model.SsFinanciamiento = Credito.SsFinanciamento - (Credito.CreditoResumen.SsAmortizacionPagoCredito ?? 0);
            Model.SsFinanciamiento = Credito.SsFinanciamento - SsSeparacionMasInicial_And_CuotaAndBonoAndCuotaAutomaticoPagado();


            if (Model.QtPeriodo > 0)
            {
                if (Model.FePrimeraCuota == null) { return "Ingrese la Fecha de la Primera Cuota"; }
                Model.SsMontoCuota = (decimal)Financial.Pmt((double)Model.PqInteresMensual, (double)Model.QtPeriodo, (double)-(Model.SsFinanciamiento * (1 + (Model.PqITF ?? 0))));
            }
            else
            {
                Model.SsMontoCuota = 0;
            }

            if (!Formu.IsModelValid(Model)) { return "false"; }

            if (Model.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                Model.CoCuotaProceso = bCuotaProceso.Insert(Model);
                bCuota.Cronograma(new CuotaModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoProyecto = Credito.CoProyecto, CoCredito = Credito.CoCredito });
            }
            else if (Model.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
            {
                if ((Model.ResumenCuotaProceso?.QtCuotaAutomaticoPagado??0) <= 0 && (Model.ResumenCuotaProceso?.QtCuotaAutomaticoPagadoMenorMonto??0) <=0)
                {
                    bCuotaProceso.Update(Model);
                    bCuota.DeleteTipo5ByCredito(new CuotaModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoCredito = Credito.CoCredito, CoCuotaProceso = Model.CoCuotaProceso });
                    bCuota.Cronograma(new CuotaModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoProyecto = Credito.CoProyecto, CoCredito = Credito.CoCredito });
                }
                else
                {
                    return "Existen cuotas pagadas, por tal motivo no se puede editar el cronograma.";
                }
            }

            return mensaje;
        }


        private void BtnCuotaProcesoGraba_Click(object sender, EventArgs e)
        {
            string? mensaje = Graba();
            if (mensaje != null)
            {
                if (mensaje != "false")
                {
                    this.Warning(mensaje);
                }
            }
            else
            {
                Refresh(Model, null);
                this.Hide();
            }
        }

        private void FrmCuotaProcesoGetById_Load(object sender, EventArgs e)
        {
            PqInteresMensual.KeyPress += Numeric.ValidateDecimal;

            PqInteresAnual.KeyPress += Numeric.ValidateDecimal;
            PqInteresAnual.TextChanged += PqInteresAnual_TextChanged;

            QtPeriodo.KeyPress += Numeric.ValidateNumeric;

            FePrimeraCuota.Format = DateTimePickerFormat.Custom;
            FePrimeraCuota.CustomFormat = "dd/MM/yyyy";
            FePrimeraCuota.Checked = false;

            FePrimeraCuota.Value = DateTime.Today;
            QtPeriodo.Text = "1";
            PqInteresAnual.Text = "0.0";
            PqInteresMensual.Text = "0.0";
            GetEtapa();
            GetById();
        }

        private void PqInteresAnual_TextChanged(object? sender, EventArgs e)
        {
            SetInteresMensual();
        }
        private void SetInteresMensual()
        {
            double pqInteresAnual = (double)PqInteresAnual.Text.Deci();
            pqInteresAnual = pqInteresAnual / 100;
            double pqInteresMensual = Math.Pow((1 + (double)pqInteresAnual), (double)1 / 12) - 1;
            pqInteresMensual = pqInteresMensual * 100;
            PqInteresMensual.Text = pqInteresMensual.NumFormatExcel(2);
        }
    }
}
