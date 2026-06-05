using Logistica.Helper;

using Mozo.Control;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness;

using static Mozo.Control.GridModel;

namespace Logistica.Seguridad.Empresa
{
    partial class FrmEmpresaGetById
    {
        private void GrdModuloConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.BtnActualizar = false;
            st.ButtonLst = new List<Button>();
            st.ShowSearch = false;
            st.HeaderLst = new List<HeaderModel> {
                            new HeaderModel() { Title="", Name= "CoEstReg2", TypeControl = eGrid.TypeControl.CheckBox },
                            new HeaderModel() { Title="Módulo", Name= "NoModulo", Col=1 },
                            new HeaderModel() { Title = "Descripción", Name = "NoModuloDescripcion", Col = 2},
                        };

            GrdModulo.Titulo = "Lista de Módulos";
            GrdModulo.Config(st);
        }
        private void GetModuloAll()
        {
            ModuloBusiness bModulo = new();
            EmpresaModuloBusiness bEmpresaModulo = new();

            List<ModuloModel> ModuloLst = bModulo.GetAllActivo().ToList();
            List<EmpresaModuloModel> EmpresaModuloLst = bEmpresaModulo.GetAll(new EmpresaModuloModel() { CoEmpresa = Model.CoEmpresa }).ToList();

            foreach (ModuloModel Item in ModuloLst)
            {
                EmpresaModuloModel? EmpresaModulo = EmpresaModuloLst.Find(x => x.CoModulo == Item.CoModulo);
                if (EmpresaModulo != null)
                {
                    Item.CoEstReg2 = true;
                    //Item.CoEstReg = 1;
                    Item.FlOnlyTypeMasterTable = EmpresaModulo.FlOnlyTypeMasterTable;
                }
                else
                {
                    Item.CoEstReg2 = false;
                    Item.FlOnlyTypeMasterTable = 0;
                }
            }

            GrdModulo.Bind(ModuloLst);

        }
        //private void GetAllTipoPersona()
        //{
        //    if (Model.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
        //    {
        //        TipoGeneralBusiness bTipoGeneral = new();
        //        TipoGeneralModel tipo = bTipoGeneral.GetById(new TipoGeneralModel() { CoGrupo = EnuTipoGeneral.TipoPersona_, CoTipo = Model.CoTipoPersona });

        //        if (tipo != null)
        //        {
        //            LblTipoPersona.Text = tipo.NoTipo;
        //        }
        //    }
        //    else
        //    {

        //        //LsvCoTipoPersona.Columns.Add("Columna 1", 200, HorizontalAlignment.Left);

        //        TipoPersonaBusiness bTipoPersona = new();
        //        List<TipoPersonaModel> TipoPersonaAllByEmpresa = null;
        //        TipoPersonaAllByEmpresa = bTipoPersona.GetAllActiveByEmpresa(new TipoPersonaModel()
        //        {
        //            CoEmpresa = GlobalWin.Credential.CoEmpresa
        //        }).ToList();

        //        TipoPersonaAllByEmpresa.ToList().ForEach(x => x.CoPersona = Model.CoPersona);
        //        List<TipoPersonaModel> TipoPersonaAllByEmpresaActive = bTipoPersona.GetAllActiveByEmpresaAndPersona(new TipoPersonaModel()
        //        {
        //            CoEmpresa = GlobalWin.Credential.CoEmpresa,
        //            CoPersona = Model.CoPersona
        //        }).ToList();

        //        foreach (TipoPersonaModel ItemTipoPersona in TipoPersonaAllByEmpresa)
        //        {
        //            TipoPersonaModel TipoPersona = TipoPersonaAllByEmpresaActive.Find(x => x.CoTipoPersona == ItemTipoPersona.CoTipoPersona);
        //            if (TipoPersona != null)
        //            {
        //                ItemTipoPersona.CoEstReg = 1;
        //            }
        //        }


        //    }
        //}
        //       @CoEmpresa INT,
        //   @CoModulo  INT ,
        //@CoEstReg INT,
        //   @CoUsuMod INT
        private void BtnEmpresaModuloSale_Click(object sender, EventArgs e)
        {
            EmpresaModuloBusiness bEmpresaModulo = new();
            foreach (DataGridViewRow row in GrdModulo.Rows)
            {
                DataGridViewCheckBoxCell chk = (DataGridViewCheckBoxCell)row.Cells["CoEstReg2"];
                ModuloModel model = (ModuloModel)row.DataBoundItem;
                EmpresaModuloModel empresaModulo = new();

                empresaModulo.CoEmpresa = Model.CoEmpresa;
                empresaModulo.CoModulo = model.CoModulo;
                empresaModulo.CoEstReg = (bool)(chk.Value ?? false) == true ? 1 : 0;
                bEmpresaModulo.Update(empresaModulo);
            }
            this.Success("Se actualizo el registro.");
            GetModuloAll();
        }

    }
}
