using Mozo.Comun.Helper.Enu;
using Mozo.InventarioBusiness;
using Mozo.MaestroBusiness;
using Mozo.Model.Inventario;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;

namespace Logistica.Helper
{
    public static class InventarioControl
    {

        public static void PopulateArticuloNorma(ComboBox CoArticuloNorma, int? CoSegmentoGrupo, int? CoSegmento, int? CoFamilia, int? CoClase, string? msgSelect = ".:Todos:.")
        {
            //new Parameter("@CoEmpresa", c.CoEmpresa),
            //    new Parameter("@CoSegmentoGrupo", c.Filter.CoSegmentoGrupo),
            //    new Parameter("@CoSegmento", c.Filter.CoSegmento),
            //    new Parameter("@CoFamilia", c.Filter.CoFamilia),
            //    new Parameter("@CoClase", c.Filter.CoClase),
            //    new Parameter("@NoInputSearch", c.Filter.NoInputSearch)
            ArticuloNormaBusiness bArticuloNorma = new();
            List<ArticuloNormaModel> Lst = bArticuloNorma.GetAllActivo(new ArticuloNormaModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential?.CoEmpresa,
                    CoSegmentoGrupo = CoSegmentoGrupo,
                    CoSegmento = CoSegmento,
                    CoFamilia = CoFamilia,
                    CoClase = CoClase
                }
            }).ToList();
            //Lst = Lst.OrderByDescending(x => x.FeBono).ToList();
            Lst.Insert(0, new ArticuloNormaModel() { NoArticuloNorma = msgSelect });
            CoArticuloNorma.DisplayMember = "NoArticuloNorma";
            CoArticuloNorma.ValueMember = "CoArticuloNorma";
            CoArticuloNorma.DataSource = Lst;
        }

        public static void PopulateClase(ComboBox CoClase, int? CoSegmentoGrupo, int? CoSegmento, int? CoFamilia, string? msgSelect = ".:Todos:.")
        {
            ClaseBusiness bClase = new();
            List<ClaseModel> Lst = bClase.GetAllActivo(new ClaseModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential?.CoEmpresa,
                    CoSegmentoGrupo = CoSegmentoGrupo,
                    CoSegmento = CoSegmento,
                    CoFamilia = CoFamilia
                }
            }).ToList();
            //Lst = Lst.OrderByDescending(x => x.FeBono).ToList();
            Lst.Insert(0, new ClaseModel() { NoClase = msgSelect });
            CoClase.DisplayMember = "NoClase";
            CoClase.ValueMember = "CoClase";
            CoClase.DataSource = Lst;
        }
        public static void PopulateSegmento(ComboBox CoSegmento, int? CoSegmentoGrupo, string? msgSelect = ".:Todos:.")
        {
            TipoBusiness bTipo = new();
            List<TipoModel> Lst = bTipo.GetAllHijoActivo(new TipoModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential?.CoEmpresa,
                    CoGrupo = EnuTipo.Inventario.ArticuloSegmento.CoGrupo,
                    CoTipoPadre = CoSegmentoGrupo
                }
            }).ToList();
            //Lst = Lst.OrderByDescending(x => x.FeBono).ToList();
            Lst.Insert(0, new TipoModel() { NoTipo = msgSelect });
            CoSegmento.DisplayMember = "NoTipo";
            CoSegmento.ValueMember = "CoTipo";
            CoSegmento.DataSource = Lst;
        }


        public static void PopulateFamilia(ComboBox CoFamilia, int? CoSegmentoGrupo, int? CoSegmento, string? msgSelect = ".:Todos:.")
        {
            FamiliaBusiness bFamilia = new();
            List<FamiliaModel> Lst = bFamilia.GetAllActivo(new FamiliaModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential?.CoEmpresa,
                    CoSegmentoGrupo = CoSegmentoGrupo,
                    CoSegmento = CoSegmento
                }
            }).ToList();
            //Lst = Lst.OrderByDescending(x => x.FeBono).ToList();
            Lst.Insert(0, new FamiliaModel() { NoFamilia = msgSelect });
            CoFamilia.DisplayMember = "NoFamilia";
            CoFamilia.ValueMember = "CoFamilia";
            CoFamilia.DataSource = Lst;
        }
    }
}
