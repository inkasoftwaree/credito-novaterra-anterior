using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;

namespace Mozo.Model;


public static class TelCorUtil
{

    private static Func<int, List<TelCorModel>, bool, string> TelCorConcat = (CoClasificacion, lst, first) =>
    {
        if (lst == null) return null;
        if (lst.Count() == 0) return null;
        List<TelCorModel> r = lst.FindAll(x => x.CoClasificacion == CoClasificacion);
        string s = null;
        if (first == false)
        {
            if (r.Count() > 0)
            {
                foreach (var item in r) s = s + item.NoTelCor + ", ";
                s = s.Text();
                if (s.Substring(s.Length - 1, 1) == ",") s = s.Substring(0, s.Length - 1);
            }
            return s;
        }

        if (r.Count() > 0)
            return r.First()?.NoTelCor;

        return null;
    };

    private static Func<int, int?, int?, List<TelCorModel>, List<TelCorModel>> TelCorAll = (CoClasificacion, flWhatsapp, flTelegram, lst) =>
    {
        if (lst == null) return new List<TelCorModel>();
        if (lst.Count() == 0) return new List<TelCorModel>();
        List<TelCorModel> r = null;
        if (flWhatsapp == null && flTelegram == null)
        {
            r = lst.FindAll(x => x.CoClasificacion == CoClasificacion);
        }
        else if (flWhatsapp == 1 && flTelegram == null)
        {
            r = lst.FindAll(x => x.CoClasificacion == CoClasificacion && x.FlWhatsapp == 1);
        }
        else if (flWhatsapp == null && flTelegram == 1)
        {
            r = lst.FindAll(x => x.CoClasificacion == CoClasificacion && x.FlTelegram == 1);
        }
        return r;
    };

    public static string NoCorreoElectronicoAll(this List<TelCorModel> lst) => TelCorConcat(EnuMaestro.TelCor.Clasificacion.CorreoElectronico, lst, false);
    public static string NoTelefonoMovilAl(this List<TelCorModel> lst) => TelCorConcat(EnuMaestro.TelCor.Clasificacion.TelefonoMovil, lst, false);
    public static string NoTelefonoFijoAll(this List<TelCorModel> lst) => TelCorConcat(EnuMaestro.TelCor.Clasificacion.TelefonoFijo, lst, false);

    public static string NoCorreoElectronicoFirst(this List<TelCorModel> lst) => TelCorConcat(EnuMaestro.TelCor.Clasificacion.CorreoElectronico, lst, true);
    public static string NoTelefonoMovilFirst(this List<TelCorModel> lst) => TelCorConcat(EnuMaestro.TelCor.Clasificacion.TelefonoMovil, lst, true);
    public static string NoTelefonoFijoFirst(this List<TelCorModel> lst) => TelCorConcat(EnuMaestro.TelCor.Clasificacion.TelefonoFijo, lst, true);

    public static List<TelCorModel> CorreoElectronicoAll(this List<TelCorModel> lst) => TelCorAll(EnuMaestro.TelCor.Clasificacion.CorreoElectronico, null, null, lst);
    public static List<TelCorModel> TelefonoMovilAll(this List<TelCorModel> lst) => TelCorAll(EnuMaestro.TelCor.Clasificacion.TelefonoMovil, null, null, lst);
    public static List<TelCorModel> TelefonoFijoAll(this List<TelCorModel> lst) => TelCorAll(EnuMaestro.TelCor.Clasificacion.TelefonoFijo, null, null, lst);

    public static List<TelCorModel> WhatsappAll(this List<TelCorModel> lst) => TelCorAll(EnuMaestro.TelCor.Clasificacion.TelefonoMovil, 1, null, lst);

    public static List<TelCorModel> TelegramAll(this List<TelCorModel> lst) => TelCorAll(EnuMaestro.TelCor.Clasificacion.TelefonoMovil, null, 1, lst);
}