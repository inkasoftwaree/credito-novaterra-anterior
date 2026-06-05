using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;
using Mozo.SeguridadBusiness;

namespace Logistica.Helper
{
    public static class CreditoControl
    {
        //private void PopulateManzana(int? coEtapa)
        //{
        //    ManzanaBusiness bManzana = new();
        //    List<ManzanaModel> Lst = bManzana.GetAllActive(new ManzanaModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoEtapa = coEtapa }).ToList();
        //    Lst = Lst.OrderBy(x => x.NoManzana).ToList();
        //    Lst.Insert(0, new ManzanaModel() { NoManzana = ".:Todos:." });
        //    CoManzana.DisplayMember = "NoManzana";
        //    CoManzana.ValueMember = "CoManzana";
        //    CoManzana.DataSource = Lst;
        //    CoManzana.Refresh();
        //}
        //private void PopulateLote(int? coEtapa, int? coManzana)
        //{
        //    LoteBusiness bLote = new();
        //    List<LoteModel> LoteLst = bLote.GetAllByManzanaActive(new LoteModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoProyecto = EnuCommon.PROYECTO_DEFAULT, CoEtapa = coEtapa, CoManzana = coManzana }).ToList();
        //    LoteLst = LoteLst.OrderBy(x => x.NuLote).ToList();
        //    LoteLst.Insert(0, new LoteModel() { NuLote = null });
        //    CoLote.DisplayMember = "NuLote";
        //    CoLote.ValueMember = "CoLote";
        //    CoLote.DataSource = LoteLst;
        //    CoLote.Refresh();
        //}

        public static void PopulateEmpresaModulo(ComboBox CoModulo)
        {
            EmpresaModuloBusiness bEmpresaModulo = new();
            List<EmpresaModuloModel> lst = bEmpresaModulo.GetAllActivo(new EmpresaModuloModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa }).ToList();
            lst.Insert(0, new EmpresaModuloModel() { NoModulo = ".:Todos:." });
            CoModulo.DisplayMember = "NoModulo";
            CoModulo.ValueMember = "CoModulo";
            CoModulo.DataSource = lst;
            CoModulo.Refresh();
        }
        public static void PopulateProyecto(ComboBox coProyecto)
        {
            ProyectoBusiness bProyecto = new();
            List<ProyectoModel> Lst = bProyecto.GetAllActive(new ProyectoModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa }).ToList();
            Lst = Lst.OrderBy(x => x.CoProyecto).ToList();
            Lst.Insert(0, new ProyectoModel() { NoProyecto = ".:Todos:." });
            coProyecto.DisplayMember = "NoProyecto";
            coProyecto.ValueMember = "CoProyecto";
            coProyecto.DataSource = Lst;

            coProyecto.Refresh();
            coProyecto.SelectedValue = GlobalWin.CreditoConfig.CoProyecto;
            coProyecto.Enabled = false;
        }

        public static void PopulateEtapa(ComboBox CoEtapa)
        {
            EtapaBusiness etapaBusiness = new();
            List<EtapaModel> Lst = etapaBusiness.GetAllActive(new EtapaModel() { CoProyecto = GlobalWin.CreditoConfig.CoProyecto }).ToList();
            Lst = Lst.OrderBy(x => x.CoEtapa).ToList();
            Lst.Insert(0, new EtapaModel() { NoEtapa = ".:Todos:." });
            CoEtapa.DisplayMember = "NoEtapa";
            CoEtapa.ValueMember = "CoEtapa";
            CoEtapa.DataSource = Lst;
            CoEtapa.Refresh();
        }
        public static void PopulateManzana(ComboBox CoManzana, int? coEtapa)
        {
            ManzanaBusiness bManzana = new();
            List<ManzanaModel> Lst = bManzana.GetAllActive(new ManzanaModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoEtapa = coEtapa }).ToList();
            Lst = Lst.OrderBy(x => x.NoManzana).ToList();
            Lst.Insert(0, new ManzanaModel() { NoManzana = ".:Todos:." });
            CoManzana.DisplayMember = "NoManzana";
            CoManzana.ValueMember = "CoManzana";
            CoManzana.DataSource = Lst;
            CoManzana.Refresh();
        }

        public static void PopulateLote(ComboBox CoLote, int? coEtapa, int? coManzana, int? CoLoteFind = null, bool flUnUse = true, bool flTooltip = true)
        {
            LoteBusiness bLote = new();
            List<LoteModel> lst = null;
            if (flUnUse)
            {
                lst = bLote.GetAllByManzanaActiveUnUse(new LoteModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoProyecto = GlobalWin.CreditoConfig.CoProyecto, CoEtapa = coEtapa, CoManzana = coManzana }).ToList();
            }
            else
            {
                lst = bLote.GetAllByManzanaActive(new LoteModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoProyecto = GlobalWin.CreditoConfig.CoProyecto, CoEtapa = coEtapa, CoManzana = coManzana }).ToList();
            }


            if (CoLoteFind != null)
            {
                LoteModel? itemFind = lst.Where(x => x.CoLote == CoLoteFind).FirstOrDefault();
                if (itemFind == null)
                {
                    itemFind = bLote.GetById(new LoteModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoLote = CoLoteFind });
                    lst.Add(itemFind);
                }
            }
            lst = lst.OrderBy(x => x.NuLote).ToList();
            lst.Insert(0, new LoteModel() { NuLote = null });


            if (flTooltip)
            {
                TlpLoteItem.ToolTipIcon = ToolTipIcon.Info;
                TlpLoteItem.IsBalloon = true;
                TlpLoteItem.ShowAlways = true;

                CoLote.DrawMode = DrawMode.OwnerDrawFixed;
                CoLote.DrawItem += CboLote_DrawItem;
                CoLote.DropDownClosed += CboLote_DropDownClosed;
            }




            CoLote.DisplayMember = "NuLote";
            CoLote.ValueMember = "CoLote";
            CoLote.DataSource = lst;
            CoLote.Refresh();
        }

        //private static void ccccccccccccccc(object? sender, PopupEventArgs e)
        //{
        //    throw new NotImplementedException();
        //}

        private static ToolTip TlpLoteItem = new();

        //private static void TlpLoteItem_Popup(object sender, PopupEventArgs e)
        //{
        //    // on popip set the size of tool tip
        //    e.ToolTipSize = TextRenderer.MeasureText(TlpLoteItem.GetToolTip(e.AssociatedControl), new Font("Arial", 16.0f));
        //}
        private static void CboLote_DropDownClosed(object sender, EventArgs e)
        {
            ComboBox comboBox1 = (ComboBox)sender;
            TlpLoteItem.Hide(comboBox1);
        }
        //private static void TlpLoteItem_Draw(object sender, DrawToolTipEventArgs e)
        //{
        //    Font tooltipFont = new Font("calibri", 15.0f);
        //    e.DrawBackground();
        //    e.DrawBorder();
        //    //temptooltiptext = e.ToolTipText;
        //    e.Graphics.DrawString(e.ToolTipText, tooltipFont, Brushes.Black, new PointF(2, 2));
        //}

        private static void CboLote_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox comboBox1 = (ComboBox)sender;
            if (e.Index < 0) { return; }
            //string text = comboBox1.GetItemText(comboBox1.Items[e.Index]);
            LoteModel? model = comboBox1.Items[e.Index] as LoteModel;

            PlanoModel plano = model.BlPlano.Deserializa<PlanoModel>();
            //Font f = new Font("Arial", 16.0f);
            //e.DrawBackground();
            //e.DrawBorder();
            //buttontooltip = e.ToolTipText;
            //e.Graphics.DrawString(e.ToolTipText, f, Brushes.Black, new PointF(2, 2));

            e.DrawBackground();
            using (SolidBrush br = new SolidBrush(e.ForeColor))
            { e.Graphics.DrawString(model.NuLote.Text(), e.Font, br, e.Bounds); }
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                TlpLoteItem.ToolTipTitle = "Lote: " + model.NuLote + " - Mz: " + model.NoManzana;

                TlpLoteItem.Show(model.TxDescripcionPlano, comboBox1, e.Bounds.Right, e.Bounds.Bottom);
            }
            e.DrawFocusRectangle();
        }
        public static void PopulateBono(ComboBox CoBono)
        {
            BonoBusiness bBono = new();
            List<BonoModel> Lst = bBono.GetActiveAll(new BonoModel() { CoEmpresa = GlobalWin.Credential?.CoEmpresa }).ToList();
            BonoModel? Default = Lst.FirstOrDefault(x => x.FlBonoActual == 1);
            Lst = Lst.OrderByDescending(x => x.FeBono).ToList();
            Lst.Insert(0, new BonoModel() { SsBono = 0 });
            CoBono.DisplayMember = "NoBonoDescripcion";
            CoBono.ValueMember = "CoBono";
            CoBono.DataSource = Lst;
            if (Default != null)
            {
                CoBono.SelectedValue = Default.CoBono;
            }
            CoBono.Refresh();
        }

        public static void PopulateVendedor(ComboBox CoVendedor)
        {

            PersonaBusiness bPersona = new();
            List<PersonaModel> Lst = bPersona.GetAllActivo(new PersonaModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential?.CoEmpresa,
                    //CoModulo = 
                    CoTipoPersona = EnuTipoGeneral.TipoPersona.Urbano.Vendedor.CoTipoPersona
                }
            }).ToList();
            //Lst = Lst.OrderByDescending(x => x.FeBono).ToList();
            Lst.Insert(0, new PersonaModel() { NoPersona = ".:Seleccionar:." });
            CoVendedor.DisplayMember = "NoNombreCompleto";
            CoVendedor.ValueMember = "CoPersona";
            CoVendedor.DataSource = Lst;
            //if (Default != null)
            //{
            //    CoLote.SelectedValue = Default.CoBono;
            //}
            CoVendedor.Refresh();
        }
    }
}
