using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Control;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;

using static Mozo.Control.GridModel;

namespace Logistica.Maestro.Persona
{
    partial class FrmPersonaGetById
    {
        private void GetAllTipoPersona()
        {
            if (Model.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                TipoGeneralBusiness bTipoGeneral = new();
                TipoGeneralModel tipo = bTipoGeneral.GetById(new TipoGeneralModel() { CoGrupo = EnuTipoGeneral.TipoPersona_, CoTipo = Model.CoTipoPersona });

                if (tipo != null)
                {
                    LblTipoPersona.Text = tipo.NoTipo;
                }
            }
            else
            {
                TipoPersonaBusiness bTipoPersona = new();
                List<TipoPersonaModel> TipoPersonaAllByEmpresa = bTipoPersona.GetAllActiveByEmpresa(new TipoPersonaModel()
                {
                    CoEmpresa = GlobalWin.Credential.CoEmpresa
                }).ToList();

                TipoPersonaAllByEmpresa.ToList().ForEach(x => x.CoPersona = Model.CoPersona);
                List<TipoPersonaModel> TipoPersonaAllByEmpresaActive = bTipoPersona.GetAllActiveByEmpresaAndPersona(new TipoPersonaModel()
                {
                    CoEmpresa = GlobalWin.Credential.CoEmpresa,
                    CoPersona = Model.CoPersona
                }).ToList();

                foreach (TipoPersonaModel ItemTipoPersona in TipoPersonaAllByEmpresa)
                {
                    TipoPersonaModel TipoPersona = TipoPersonaAllByEmpresaActive.Find(x => x.CoTipoPersona == ItemTipoPersona.CoTipoPersona);
                    if (TipoPersona != null)
                    {
                        ItemTipoPersona.CoEstReg2 = true;
                    }
                }

                TipoPersonaAllByEmpresa = TipoPersonaAllByEmpresa.OrderBy(x => x.CoModulo).ToList();
                //st.Source = TipoPersonaAllByEmpresa;
                GrdRol.Bind(TipoPersonaAllByEmpresa);

            }
        }
        private void GrdRolConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.ShowSearch = false;
            st.BtnActualizar = false;
            st.ButtonLst = new List<Button>();

            st.HeaderLst = new List<HeaderModel> {
                            new HeaderModel() { Title="", Name= "CoEstReg2", TypeControl = eGrid.TypeControl.CheckBoxAndHeader },
                            new HeaderModel() { Title="Módulo", Name= "NoModulo", Col=2 },
                            new HeaderModel() { Title = "Rol", Name = "NoTipoPersona", Col = 1},
            };

            GrdRol.Titulo = "Lista de Roles";
            GrdRol.Config(st);

        }

        private void BtnTipoPersonaGraba_Click(object sender, EventArgs e)
        {
            TipoPersonaBusiness bTipoPersona = new();
            foreach (DataGridViewRow row in GrdRol.Rows)
            {
                DataGridViewCheckBoxCell chk = (DataGridViewCheckBoxCell)row.Cells["CoEstReg2"];
                TipoPersonaModel model = (TipoPersonaModel)row.DataBoundItem;
                model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
                model.CoPersona = Model.CoPersona;
                model.CoEstReg = (bool)(chk.Value ?? false) == true ? 1 : 0;

                bTipoPersona.InsertAndUpdate(model);
            }
            this.Success("Se guardaron los cambios.");
        }

    }
}
