using Logistica.Credito.Comision;
using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;
using Mozo.Model.Rrhh;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;
using Mozo.Mozo.RrhhBusiness;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.Credito
{
    partial class FrmCreditoGetById
    {
        public void BtnComisionActualiza_Click(object? sender, EventArgs e) => GetAllComision();
        private void GrdComisionConfig()
        {
            SettingDvModel st = new();
            st.Font = new Font("Verdana", 10);
            st.ShowFooter = false;

            st.HeaderLst = new List<HeaderModel> {
                 new HeaderModel() { Title="", Name= "CoEstReg2", TypeData = eGrid.TypeData.Decimal,TypeControl = eGrid.TypeControl.CheckBox },
                 new HeaderModel() { Title="Estado Bono", Name= "NoEstadoBono", Col=2, TypeControl = eGrid.TypeControl.ColumnTooltip },
                 new HeaderModel() { Title = "Monto", Name = "SsMonto", Col = 1, TypeData = eGrid.TypeData.Decimal },
                 new HeaderModel() { Title = "Fecha pago", Name = "FePago", Col = 1, TypeData = eGrid.TypeData.Date },
                 new HeaderModel() { Title = "Debe", Name = "NoPagado", Col = 1 },
                 new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Comision_Edit_Click, Event_Paint = Comision_Edit_Paint }
            };

            GrdComision.Titulo = "Pagos de Comisión";
            GrdComision.Tooltip_Paint -= Comision_Tooltip_Paint;
            GrdComision.Tooltip_Paint += Comision_Tooltip_Paint;


            GrdComision.Checked_Changed -= Comision_Checked_Changed;
            GrdComision.Checked_Changed += Comision_Checked_Changed;

            GrdComision.Actualiza_Click -= BtnComisionActualiza_Click;
            GrdComision.Actualiza_Click += BtnComisionActualiza_Click;
            GrdComision.Config(st);
        }

        private void GetAllComision()
        {
            ComisionBusiness bComision = new();
            ComisionModel Comision = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito
            };
            List<ComisionModel> lst = bComision.GetAll(Comision).ToList();
            foreach (ComisionModel item in lst)
            {
                if (item.CoEstReg == 1)
                {
                    item.CoEstReg2 = true;
                }
                else
                {
                    item.CoEstReg2 = false;
                    item.FlPagado = 0;
                    item.FePago = null;
                    item.TxDescripcion = null;
                }
            }
            lst = lst.OrderByDescending(x => x.FePago).ToList();

            DataGridView dgv = GrdComision.Bind(lst);
        }

        private void Comision_Edit_Paint(object? sender, GridEventArgs e)
        {
            if (e.Button != null)
            {
                ComisionModel? model = (ComisionModel?)e.Model;
                if (model.CoEstReg == 0)
                {
                    e.Button.Blank();
                }

            }
        }

        private void Comision_Checked_Changed(object? sender, EventArgs e)
        {
            HeaderModel? header = (HeaderModel?)sender;
            if (header != null)
            {
                ComisionModel? comision = (ComisionModel?)header.Tag;
                bool? r = (bool?)header.Value;
                comision.CoEstReg = r == true ? 1 : 0;
                ComisionBusiness bComision = new();
                bComision.UpdateState(comision);

                /*Calculo*/
                List<ComisionModel> ComisionLst = bComision.GetAll(new()
                {
                    CoEmpresa = Model.CoEmpresa,
                    CoCredito = Model.CoCredito
                }).ToList();

                decimal? SsComision = Model.SsComision ?? 0;
                decimal? PqInactivo = ComisionLst.Where(x => x.CoEstReg == 0).Sum(y => y.PqComision) ?? 0;


                if (PqInactivo > 0)
                {
                    PqInactivo = (PqInactivo ?? 0) / ComisionLst.Where(x => x.CoEstReg == 0).Count();
                }
                foreach (ComisionModel item in ComisionLst)
                {
                    if (item.CoEstReg == 0)
                    {
                        item.SsMonto = 0;
                        bComision.Update(item);
                    }
                    else
                    {
                        item.SsMonto = SsComision * (PqInactivo + item.PqComision);
                        bComision.Update(item);
                    }
                }

                GetAllComision();
            }
        }

        private void Comision_Edit_Click(object? sender, EventArgs e)
        {
            ComisionModel? model = (ComisionModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmComisionGetById frm = new(model);
            frm.Refresh += new EventHandler(RefreshComision);
            Formu.Show(frm, this.MdiParent);
        }

        //private void BtnComisionNuevo_Click(object? sender, EventArgs e)
        //{
        //    ComisionModel model = new();
        //    model.CoEmpresa = Model.CoEmpresa;
        //    model.CoCredito = Model.CoCredito;
        //    model.CoEstadoPagina = CoEstadoPagina.Nuevo;


        //    FrmComisionGetById frm = new(model);
        //    frm.Refresh += new EventHandler(RefreshComision);
        //    Formu.Show(frm, this.MdiParent);
        //}

        private void Comision_Tooltip_Paint(object? sender, GridEventArgs e)
        {
            DataGridViewCell cell = e.Cell;
            if (cell != null)
            {
                ComisionModel? model = (ComisionModel?)e.Model;

                if (e.ColName == "NoEstadoBono")
                {
                    if (model.TxDescripcion.NoNulo())
                    {
                        ((TextAndImageCell)cell).Image = Properties.Resources.Tooltip;
                        cell.ToolTipText = model.TxDescripcion;
                    }
                }
            }
        }


        //public void Comision_Delete_Click(object? sender, EventArgs e)
        //{
        //    ComisionModel? model = (ComisionModel)sender;
        //    ComisionBusiness bComision = new();
        //    bComision.Delete(model);
        //    GetById();
        //    MessageBox.Show("Se grabaron los cambios");
        //}
        public void RefreshComision(object? sender, EventArgs e)
        {
            //ProyectoModel? model = sender as ProyectoModel;
            GetById();
        }

        private void GetContratoByVendedor(int? CoVendedor, int? CoModoPago)
        {
            if (CoVendedor == null) { return; }

            ContratoBusiness bContrato = new();
            ContratoModel Contrato = bContrato.GetByPersona(new ContratoModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoPersona = CoVendedor });
            if (Contrato != null)
            {
                if (CoModoPago == 1)
                {
                    SsComision.Text = Contrato.SsMonto1.NumFormatExcel();
                    Model.SsComision = Contrato.SsMonto1;
                }
                else
                {
                    SsComision.Text = Contrato.SsMonto2.NumFormatExcel();
                    Model.SsComision = Contrato.SsMonto2;
                }
                Model.CoContrato = Contrato.CoContrato;
            }
            else
            {
                SsComision.Text = null;
                Model.SsComision = null;
                Model.CoContrato = null;
                this.Warning("Falta seleccionar el Vendedor o registrar su contrato.");
            }
        }

        private void Comision_Graba()
        {
            ComisionBusiness bComision = new();
            TipoBusiness bTipo = new();

            List<ComisionModel> ComisionLst = bComision.GetAll(new ComisionModel
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito
            }).ToList();

            List<TipoModel> EstadoBonoLst = EstadoBonoLst = bTipo.GetAllActivo(new TipoModel(EnuTipo.Urbano.EstadoBono).With(x => x.CoEmpresa = GlobalWin.Credential.CoEmpresa)).ToList();

            EstadoBonoLst = EstadoBonoLst.FindAll(x => x.NoValor.Text().Deci() > 0);


            decimal? SsComision = Model.SsComision ?? 0;

            decimal? PqInactivo = ComisionLst.Where(x => x.CoEstReg == 0).Sum(y => y.PqComision) ?? 0;
            if (PqInactivo > 0)
            {
                PqInactivo = (PqInactivo ?? 0) / ComisionLst.Where(x => x.CoEstReg == 0).Count();
            }

            foreach (TipoModel tipo in EstadoBonoLst)
            {
                decimal Pq = tipo.NoValor.Deci();
                decimal? SsMonto = SsComision * Pq;

                ComisionModel comision = ComisionLst.FirstOrDefault(x => x.CoEstadoBono == tipo.CoTipo);
                if (comision == null)
                {
                    ComisionModel Comision = new()
                    {
                        CoEmpresa = GlobalWin.Credential.CoEmpresa,
                        CoCredito = Model.CoCredito,
                        CoEstadoBono = tipo.CoTipo,
                        SsMonto = SsMonto,
                        TxDescripcion = tipo.NoTipo + " " + (Pq * 100) + "%",
                        FlPagado = 0
                    };
                    bComision.Insert(Comision);
                }
                else
                {

                    if (comision.CoEstReg == 0)
                    {
                        comision.SsMonto = 0;
                        bComision.Update(comision);
                    }
                    else
                    {
                        comision.SsMonto = SsComision * (PqInactivo + comision.PqComision);
                        bComision.Update(comision);
                    }

                }
            }


        }

    }
}
