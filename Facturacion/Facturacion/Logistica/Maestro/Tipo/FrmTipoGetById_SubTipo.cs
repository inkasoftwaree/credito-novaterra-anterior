using Logistica.Helper;

using Mozo.Control;
using Mozo.MaestroBusiness;
using Mozo.Model;
using Mozo.Model.Maestro;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Maestro.Tipo
{
    public partial class FrmTipoGetById : Form
    {
        private void GrdTipoHijoConfig()
        {
            SettingDvModel st = new(); ;
            st.Pagging = true;
            GrdTipoHijo.BtnFirst.Click -= SubTipo_First_Click;
            GrdTipoHijo.BtnFirst.Click += SubTipo_First_Click;

            GrdTipoHijo.BtnPrevius.Click -= SubTipo_Previus_Click;
            GrdTipoHijo.BtnPrevius.Click += SubTipo_Previus_Click;

            GrdTipoHijo.BtnNext.Click -= SubTipo_Next_Click;
            GrdTipoHijo.BtnNext.Click += SubTipo_Next_Click;

            GrdTipoHijo.BtnLast.Click -= SubTipo_Last_Click;
            GrdTipoHijo.BtnLast.Click += SubTipo_Last_Click;

            st.ButtonLst = new List<Button>();

            Button BtnNuevo = new Button();
            BtnNuevo.Click += SubTipo_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);
            st.ShowSearch = true;

            st.HeaderLst = new List<HeaderModel> {
                   new HeaderModel() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click=SubTipo_EstReg_Click },
                new HeaderModel() { Title="Orden", Name= "NuOrden",TypeData = eGrid.TypeData.Number,Col=0.3 },
                new HeaderModel() { Title="Nombre", Name= "NoTipo", Col=2  } ,
                new HeaderModel() { Title="Sigla", Name= "NoSigla", Col=1  },
                new HeaderModel() { Title="Valor", Name= "NoValor", Col=1  },
                 // new HeaderModel() { Title="#", Name= "QtHijo", Col=1  },
                  new HeaderModel() { Title="", Name= "FlDefault", TypeControl = eGrid.TypeControl.CheckBox },
                     new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click=SubTipo_Delete_Click },
                new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click=SubTipo_Edit_Click }
            };

            GrdTipoHijo.Actualiza_Click -= SubTipo_Actualiza_Click;
            GrdTipoHijo.Actualiza_Click += SubTipo_Actualiza_Click;

            GrdTipoHijo.Checked_Changed -= SubTipo_Checked_Changed;
            GrdTipoHijo.Checked_Changed += SubTipo_Checked_Changed;
            GrdTipoHijo.Search_KeyPress -= SubTipo_Search_KeyPress;
            GrdTipoHijo.Search_KeyPress += SubTipo_Search_KeyPress;

            GrdTipoHijo.Titulo = "Listado de " + GrupoHijo.TxDescripcion;

            GrdTipoHijo.Config(st);
        }

        private void GetHijoAll(int? pageIndex = 0, string? noInputSearch = null)
        {

            TipoBusiness bTipo = new();

            GrdTipoHijo.Visible = true;

            IEnumerable<TipoModel> lst = bTipo.GetAllHijo(new TipoModel()
            {
                Filter = new()
                {
                    CoEmpresa = Model.CoEmpresa,
                    CoGrupoPadre = Model.CoGrupo,
                    CoTipoPadre = Model.CoTipo,
                    NoInputSearch = null,//NoInputSearch.Text,
                    CoEstReg = null,// CoEstReg.SelectedValue.Text().Num(),                   
                    PageIndex = pageIndex
                }
            }).ToList();
            GrdTipoHijo.Bind(lst);
        }

        private void SubTipo_Actualiza_Click(object? sender, EventArgs e) => GetHijoAll();

        private void SubTipo_Search_KeyPress(object? sender, EventArgs e)
        {
            GetHijoAll(null, (string?)sender);
        }

        private void SubTipo_Checked_Changed(object? sender, EventArgs e)
        {
            HeaderModel? header = (HeaderModel?)sender;
            if (header != null)
            {
                TipoModel? tipo = (TipoModel?)header.Tag;
                tipo.FlDefault = (int?)header.Value ?? 0;
                TipoBusiness bTipo = new();
                bTipo.UpdateDefault(tipo);
                this.Success("Se actualizo el estado.");
                GetHijoAll();
            }
        }

        private void SubTipo_Last_Click(object? sender, EventArgs e) => GetHijoAll((int?)((Button?)sender).Tag);
        private void SubTipo_Next_Click(object? sender, EventArgs e) => GetHijoAll((int?)((Button?)sender).Tag);
        private void SubTipo_Previus_Click(object? sender, EventArgs e) => GetHijoAll((int?)((Button?)sender).Tag);
        private void SubTipo_First_Click(object? sender, EventArgs e) => GetHijoAll((int?)((Button?)sender).Tag);

        private void SubTipo_Nuevo_Click(object? sender, EventArgs e)
        {

            TipoBusiness bTipo = new();
            TipoModel Grupo = bTipo.GetByIdGrupo(new TipoModel() { CoModulo = Model.CoModulo, CoGrupo = Model.CoGrupo });

            //Tipo.CoEmpresa, Tipo.CoModulo, Tipo.CoGrupo, Tipo.CoTipo, Tipo.CoGrupoPadre, Tipo.CoTipoPadre, Tipo.CoEstadoPagina
            //Tipo.CoEmpresa, Tipo.CoModulo, Tipo.CoGrupo, Tipo.CoTipo, Tipo.CoGrupoPadre, Tipo.CoTipoPadre, Tipo.CoEstadoPagina

            //Tipo.CoEmpresa, Tipo.CoModulo, Tipo.CoGrupo, Tipo.CoTipo, Tipo.CoGrupoPadre, Tipo.CoTipoPadre, Tipo.CoEstadoPagina
            TipoModel? model = new();
            model.CoEmpresa = Model.CoEmpresa;
            model.CoModulo = Model.CoModulo;
            model.CoGrupoPadre = Model.CoGrupo;
            model.CoGrupo = Grupo.CoGrupoPadre;
            model.CoTipoPadre = Model.CoTipo;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmSubTipoGetById frm = new(model);
            frm.eRefresh += new EventHandler(OnRefresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void OnRefresh(object? sender, EventArgs e)
        {
            GetHijoAll();
        }

        private void SubTipo_Edit_Click(object? sender, EventArgs e)
        {
            TipoModel? model = sender as TipoModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmSubTipoGetById frm = new(model);
            frm.eRefresh += new EventHandler(OnRefresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void SubTipo_Delete_Click(object? sender, EventArgs e)
        {
            TipoModel? model = sender as TipoModel;
            TipoBusiness bTipo = new();
            bTipo.Delete(model);
            this.Info("Se elimino el registro.");
            GetHijoAll();
        }

        private void SubTipo_EstReg_Click(object? sender, EventArgs e)
        {
            TipoModel? model = (TipoModel?)sender;

            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                Id = model.CoTipo,
                CoEstReg = model.CoEstReg,
                CoGrupo = model.CoGrupo
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshState;
            Formu.Show(frm, this.MdiParent);
        }

        private void OnRefreshState(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
            TipoBusiness bTipo = new();
            bTipo.UpdateState(new TipoModel() { CoEmpresa = model.CoEmpresa, CoTipo = model.Id, CoEstReg = model.CoEstReg, CoGrupo = model.CoGrupo });
            this.Success("Se actualizo el estado.");
            GetHijoAll();
        }



    }
}
