using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;
using static Mozo.Comun.Helper.Enu.EnuSoporte;

namespace Recaudacion.Helper
{
    public static class ControlLoad
    {

        public static void CboTipoGeneral(ComboBox cbo, int coGrupo, string txMessage = null, bool flDefault = true )
        {
            TipoGeneralBusiness tipoBusiness = new();
            List<TipoGeneralModel> lst = tipoBusiness.GetAllActive(new TipoGeneralModel() { CoGrupo = coGrupo });
            lst = lst.OrderBy(x => x.NuOrden).ToList();
            if (txMessage.NoNulo())
            {
                lst.Insert(0, new TipoGeneralModel() { NoTipo = txMessage });
            }            
            TipoGeneralModel Default = null;
            if (flDefault)
            {
                Default = lst.Find(x => x.FlDefault == 1);
            }
            
            cbo.DisplayMember = "NoTipo";
            cbo.ValueMember = "CoTipo";
            cbo.DataSource = lst;
            if (Default != null && flDefault==true)
            {
                cbo.SelectedValue= Default.CoTipo;
            }
            cbo.Refresh();
        }

        public static void CboTipo(ComboBox cbo, int coGrupo, string txMessage = null, bool flDefault = true)
        {
            TipoBusiness loteBusiness = new();
            List<TipoModel> lst = loteBusiness.GetAllActive(new TipoModel() { CoGrupo = coGrupo });
            lst = lst.OrderBy(x => x.NuOrden).ToList();
            if (txMessage.NoNulo())
            {
                lst.Insert(0, new TipoModel() { NoTipo = txMessage });
            }
            TipoModel Default = null;
            if (flDefault)
            {
                Default = lst.Find(x => x.FlDefault == 1);
            }

            cbo.DisplayMember = "NoTipo";
            cbo.ValueMember = "CoTipo";
            cbo.DataSource = lst;
            if (Default != null && flDefault == true)
            {
                cbo.SelectedValue = Default.CoTipo;
            }
            cbo.Refresh();
        }
    }
}
