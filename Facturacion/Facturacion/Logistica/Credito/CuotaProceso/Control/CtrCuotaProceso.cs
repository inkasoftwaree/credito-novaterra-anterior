using Logistica.Helper;

using Microsoft.VisualBasic;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Credito.CuotaProceso.Control
{
    public partial class CtrCuotaProceso : UserControl
    {


   
      

        public void OnRefreshModoPago(int? coModoPago)
        {
            if (CuotaProceso == null) { return; }
            _Credito.CoModoPago = coModoPago; ;
            SetControl();
        }
        private void SetControl()
        {

            if (CuotaProceso.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                if (_Credito.CoModoPago == EnuTipoGeneral.Contabilidad.ModoPago.Contado)
                {
                    //QtPeriodo.ReadOnly = true;
                    //PqInteresAnual.ReadOnly = true;

                    QtPeriodo.Text = "1";
                    PqInteresAnual.Text = "0.0";
                    PqInteresMensual.Text = "0.0";
                }
                else if (_Credito.CoModoPago == EnuTipoGeneral.Contabilidad.ModoPago.Credito)
                {
                    //QtPeriodo.ReadOnly = false;
                    //PqInteresAnual.ReadOnly = false;

                    if (CuotaProceso.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
                    {
                        QtPeriodo.Text = "1";
                        PqInteresAnual.Text = Etapa.NuTEA.NumFormatExcel(2);
                        PqInteresMensual.Text = Etapa.NuTEM.NumFormatExcel(2);
                    }
                }
            }
            else
            {

            }



        }



        public CtrCuotaProceso()
        {
            InitializeComponent();
        }

        private void GrpCuota_Enter(object sender, EventArgs e)
        {

        }


        private void CtrCuotaProceso_Load(object sender, EventArgs e)
        {
         


        }

       
     

       


       


  

    }
}
