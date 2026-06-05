using Logistica.Credito.CuotaProceso;
using Logistica.Credito.Reporte.Credito;
using Logistica.Helper;

using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.Credito
{
    partial class FrmCreditoGetById
    {
        private void GrdCuotaProcesoConfig()
        {
            GrdCuotaProceso.Visible = true;

            SettingDvModel st = new();
            st.Font = new Font("Verdana", 10);
            st.ShowFooter = false;
            st.ButtonLst = new List<Button>();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += BtnCuotaProcesoNuevo_Click;
            BtnNuevo.Text = "Nuevo";
            BtnNuevo.Name = "BtnCuotaProcesoNuevo";
            st.ButtonLst.Add(BtnNuevo);

            st.HeaderLst = new List<HeaderModel> {
               new() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton },
               new() { Title="Modo", Name= "NoFuncion", Col=1 },
               new() { Title="Financia", Name= "SsFinanciamiento", Col=1,TypeData = eGrid.TypeData.Decimal  },
               new() { Title="1° Cuota", Name= "FePrimeraCuota", Col=1,TypeData = eGrid.TypeData.Date },
               new() { Title="# Cuotas", Name= "QtPeriodo",TypeData = eGrid.TypeData.Number, Col=1 },
               new() { Title="TEA (%)", Name= "PqInteresAnual", Col=1,TypeData = eGrid.TypeData.Decimal  },
               new() { Title="TEM (%)", Name= "PqInteresMensual", Col=1,TypeData = eGrid.TypeData.Decimal  },
               new() { Title="Cuota", Name= "SsMontoCuota", Col=1,TypeData = eGrid.TypeData.Decimal },
               new() { Title="Pagado", Name= "ResumenCuotaProceso.SsTotalPagado", Col=1,TypeData = eGrid.TypeData.Decimal },
               new() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = CuotaProceso_Edit_Click, Event_Paint = OnCuotaProcesoEdit_Paint },
               new() {Name = "Download",  TypeControl = eGrid.TypeControl.DownloadButton, Event_Click=OnCuotaProcesoDownload_Click }
            };

            GrdCuotaProceso.Titulo = "Listado de Cronogramas";
            GrdCuotaProceso.Config(st);
        }

        private void GetAllCuotaProceso()
        {
            CuotaProcesoBusiness bCuotaProceso = new();
            List<CuotaProcesoModel> lst = bCuotaProceso.GetAll(new CuotaProcesoModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoCredito = Model.CoCredito
            }).ToList();
            lst = lst.OrderByDescending(x => x.CoCuotaProceso).ToList();
            foreach (var item in lst)
            {
                if (item.QtPeriodo == 0)
                {
                    item.NoFuncion = "Manual";
                }
                else
                {
                    item.NoFuncion = "Cronograma " + item.NuOrden;
                }
            }
            lst.ForEach(s => s.PqInteresAnual = s.PqInteresAnual * 100);
            lst.ForEach(s => s.PqInteresMensual = s.PqInteresMensual * 100);

            DataGridView dgv = GrdCuotaProceso.Bind(lst);
        }

        public void OnCuotaProcesoDownload_Click(object sender, EventArgs e)
        {
            CuotaProcesoModel? model = sender as CuotaProcesoModel;
            RptCronograma cronograma = new RptCronograma();
            cronograma.Xlsx(Model, model);

        }
        public void OnCuotaProcesoEdit_Paint(object? sender, GridEventArgs e)
        {
            if (e.Button != null)
            {
                CuotaProcesoModel? model = e.Model as CuotaProcesoModel;
                if (model.ResumenCuotaProceso?.QtCuotaAutomaticoPagado > 0)
                {
                    e.Button.Blank();
                }
            }
        }

        public void CuotaProceso_Edit_Click(object? sender, EventArgs e)
        {
            CuotaProcesoModel? model = sender as CuotaProcesoModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmCuotaProcesoGetById frm = new(Model);
            frm.Refresh += new EventHandler(RefreshCuotaProceso);
            Formu.Show(frm, this.MdiParent);
        }

        public void RefreshCuotaProceso(object? sender, EventArgs e)
        {
            //ProyectoModel? model = sender as ProyectoModel;
            GetById();
        }

        private void GrabaCuotaProceso()
        {
            FrmCuotaProcesoGetById frm = new(Model);
            frm.Graba(true);
            frm.Dispose(); frm = null;

            //CuotaProcesoBusiness bCuotaProceso = new();
            //CuotaBusiness bCuota = new();
            //CuotaProcesoModel? modelFind = GetCuotaProceso();

            //CuotaProcesoModel? cuotaProceso = new();
            //cuotaProceso.CoEmpresa = Model.CoEmpresa;
            //cuotaProceso.CoCredito = Model.CoCredito;

            //cuotaProceso.SsFinanciamiento = Model.SsFinanciamento - (Model.CreditoResumen.SsAmortizacionPagoCredito ?? 0);


            //if (modelFind == null)
            //{
            //    cuotaProceso.FePrimeraCuota = null;
            //    cuotaProceso.QtPeriodo = 0;
            //    cuotaProceso.PqInteresAnual = CoModoPago.SelectedValue.Text().Num() == EnuTipoGeneral.Contabilidad.ModoPago.Credito ? Calculos.PqInteresAnual(Etapa.NuTEA) : 0; 
            //    cuotaProceso.PqInteresMensual = CoModoPago.SelectedValue.Text().Num() == EnuTipoGeneral.Contabilidad.ModoPago.Credito ? Calculos.PqInteresMensual(cuotaProceso.PqInteresAnual) : 0;
            //    cuotaProceso.SsMontoCuota = 0;
            //    cuotaProceso.CoCuotaProceso = bCuotaProceso.Insert(cuotaProceso);
            //}
            //else
            //{
            //    cuotaProceso.CoCuotaProceso = modelFind.CoCuotaProceso;                               
            //    cuotaProceso.FePrimeraCuota = modelFind.FePrimeraCuota.FechaHtml5();


            //    cuotaProceso.QtPeriodo = modelFind.QtPeriodo;
            //    cuotaProceso.PqInteresAnual = modelFind.PqInteresAnual;
            //    cuotaProceso.PqInteresMensual = modelFind.PqInteresMensual;
            //    cuotaProceso.SsMontoCuota = modelFind.SsMontoCuota;
            //    cuotaProceso.CoCuotaProceso = bCuotaProceso.Update(cuotaProceso);

            //    if (modelFind.ResumenCuotaProceso?.QtCuotaAutomaticoPagado <= 0 || modelFind.ResumenCuotaProceso?.QtCuotaAutomaticoPagado == null)
            //    {
            //        bCuotaProceso.Update(cuotaProceso);
            //        bCuota.DeleteTipo5ByCredito(new CuotaModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoCredito = cuotaProceso.CoCredito, CoCuotaProceso = cuotaProceso.CoCuotaProceso });
            //        bCuota.Cronograma(new CuotaModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoProyecto = Model.CoProyecto, CoCredito = cuotaProceso.CoCredito });
            //    }
            //}
        }
        private void BtnCuotaProcesoNuevo_Click(object sender, EventArgs e)
        {
            //CuotaProcesoModel? model = new();
            //model.CoEmpresa = Model.CoEmpresa;
            //model.CoCredito= Model.CoCredito;
            //model.CoCuotaProceso = -100;

            //model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            //CreditoModel model = (CreditoModel)Model.Clone();
            //model.CuotaProceso.CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo;
            //model.CuotaProceso.CoCuotaProceso = -100;


            CreditoModel model = (CreditoModel)Model.Clone();
            model.CoCuotaProceso = null;
            FrmCuotaProcesoGetById frm = new(model);
            frm.Refresh += new EventHandler(RefreshCuotaProceso);
            Formu.Show(frm, this.MdiParent);
        }

    }
}
