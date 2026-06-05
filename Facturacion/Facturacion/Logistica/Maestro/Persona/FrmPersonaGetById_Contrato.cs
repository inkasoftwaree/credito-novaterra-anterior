using Logistica.Helper;
using Logistica.Rrhh.Contrato;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.Model;
using Mozo.Model.Rrhh;
using Mozo.Mozo.RrhhBusiness;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Maestro.Persona
{
    partial class FrmPersonaGetById
    {
        public void BtnContratoActualiza_Click(object? sender, EventArgs e) => GetAllContrato();



        private void GrdContratoConfig()
        {


            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);

            ContratoModel Contrato = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoPersona = Model.CoPersona
            };

            st.ButtonLst = new List<Button>();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += BtnContratoNuevo_Clik;
            BtnNuevo.Text = "Nuevo";
            BtnNuevo.Tag = Contrato;
            st.ButtonLst.Add(BtnNuevo);

            st.HeaderLst = new List<HeaderModel> {
                  new HeaderModel() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton },
                  new HeaderModel() { Title="Perfil", Name= "NoPerfil", Col=1, TypeControl=eGrid.TypeControl.ColumnTooltip  },
              new HeaderModel() { Title="Fe Contrato", Name= "FeContrato", Col=1, TypeData = eGrid.TypeData.Date},
              new HeaderModel() { Title="Fe Inicio", Name= "FeInicio", Col=1, TypeData = eGrid.TypeData.Date },
              new HeaderModel() { Title="Fe Final", Name= "FeFinal", Col=1, TypeData = eGrid.TypeData.Date },
              new HeaderModel() { Title="Monto", Name= "SsMontoBruto", Col=1,TypeData = eGrid.TypeData.Decimal },
                new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click=Contrato_Delete_Clik  },
                new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click=Contrato_Edit_Click  }

            };
            GrdContrato.Titulo = "Listado de Contratos";

            GrdContrato.Tooltip_Paint -= Contrato_Tooltip_Paint;
            GrdContrato.Tooltip_Paint += Contrato_Tooltip_Paint;

            GrdContrato.Actualiza_Click -= BtnContratoActualiza_Click;
            GrdContrato.Actualiza_Click += BtnContratoActualiza_Click;

            GrdContrato.Config(st);
        }
        private void GetAllContrato()
        {
            ContratoModel Contrato = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoPersona = Model.CoPersona
            };
            ContratoBusiness bContrato = new();
            List<ContratoModel> lst = bContrato.GetAll(Contrato).ToList();
            lst = lst.OrderByDescending(x => x.FeContrato).ToList();
            DataGridView dgv = GrdContrato.Bind(lst);
        }

        private void Contrato_Tooltip_Paint(object? sender, GridEventArgs e)
        {
            DataGridViewCell cell = e.Cell;
            if (cell != null)
            {
                ContratoModel model = (ContratoModel)e.Model;
                if (e.ColName == "NoPerfil")
                {
                    if (model.TxDescripcion.NoNulo())
                    {
                        ((TextAndImageCell)cell).Image = Properties.Resources.Tooltip;
                        cell.ToolTipText = model.TxDescripcion;
                    }
                }
            }
        }
        private void Contrato_EstReg_Click(object? sender, EventArgs e)
        {
            ContratoModel? model = (ContratoModel?)sender;

            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                Id = model.CoContrato,
                CoEstReg = model.CoEstReg
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnContratoRefreshState;
            Formu.Show(frm, this.MdiParent);
        }
        private void OnContratoRefreshState(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
            ContratoBusiness bContrato = new();

            //Parameter[] parm =  {
            //    new ("@CoEmpresa", c.CoEmpresa),
            //    new ("@CoTipo", c.CoTipo),
            //    new ("@CoGrupo", c.CoGrupo ),
            //    new ("@CoEstReg", c.CoEstReg ),
            //    new ("@CoUsuMod", c.CoUsuarioLogin )
            //};

            bContrato.UpdateState(new ContratoModel() { CoEmpresa = model.CoEmpresa, CoContrato = model.Id, CoEstReg = model.CoEstReg });
            "Se actualizo el estado.".Answer();
            GetAllContrato();
        }

        public void Contrato_Edit_Click(object? sender, EventArgs e)
        {
            ContratoModel? model = (ContratoModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmContratoGetById frm = new(model);
            frm.Refresh += new EventHandler(OnRefresContrato);
            Formu.Show(frm, this.MdiParent);
        }

        public void Contrato_Delete_Clik(object? sender, EventArgs e)
        {
            ContratoModel? model = (ContratoModel?)sender;
            ContratoBusiness bContrato = new();
            bContrato.Delete(model);
            GetById();
            this.Info("Se elimino el Documento.");
        }


        private void BtnContratoNuevo_Clik(object sender, EventArgs e)
        {
            ContratoModel model = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoPersona = Model.CoPersona,
                CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo
            };

            FrmContratoGetById frm = new(model);
            frm.Refresh += new EventHandler(OnRefresContrato);
            Formu.Show(frm, this.MdiParent);
        }

        public void OnRefresContrato(object? sender, EventArgs e) => GetById();

    }
}
