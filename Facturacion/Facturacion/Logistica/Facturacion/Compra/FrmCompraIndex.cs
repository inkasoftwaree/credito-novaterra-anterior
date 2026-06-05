using System.Data;

using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.FacturacionBusiness;
using Mozo.Model.ConfigModule;
using Mozo.Model.Facturacion;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Facturacion.Compra
{
    public partial class FrmCompraIndex : Form
    {
        private static int? CoLocal = null;
        public FrmCompraIndex()
        {
            InitializeComponent();
        }
        private void FrmPersonaIndex_Load(object sender, EventArgs e)
        {
            GrdCompraConfig();
            ModuloUsuarioBusiness bModuloUsuario = new();

            //new("@CoEmpresa", c.CoEmpresa),
            //new("@CoModulo", c.CoModulo),
            //new("@CoPersona", c.CoPersona)

            ModuloUsuarioModel moduloUsuario = bModuloUsuario.SelByModuloAndPersona(new ModuloUsuarioModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoModulo = EnuSeguridad.Modulo.Facturacion.CoModulo, CoPersona = GlobalWin.Credential.CoPersona });
            if (moduloUsuario != null)
            {
                if (moduloUsuario.TxConfiguracion.NoNulo())
                {
                    FacturacionConfigModel facturacionConfig = moduloUsuario.TxConfiguracion.Deserializa<FacturacionConfigModel>();
                    CoLocal = facturacionConfig.CoLocal;
                }
                else
                {
                    this.Warning("Configure la ubicación de su local"); return;
                }

            }
            else
            {
                this.Warning("Configure la ubicación de su local"); return;
            }

            FeInicio.Format = DateTimePickerFormat.Custom;
            FeInicio.CustomFormat = "dd/MM/yyyy";
            FeInicio.Checked = false;
            FeFinal.Format = DateTimePickerFormat.Custom;
            FeFinal.CustomFormat = "dd/MM/yyyy";
            FeFinal.Checked = false;

            ControlLoad.CboTipoGeneral(CoEstReg, EnuTipoGeneral.EstadoRegistro_, ".:Todos:.", false);

            ControlLoad.CboTipoGeneral(CoTipoDocumento, EnuTipoGeneral.Contabilidad.DocumentoTributario_, ".:Todos:.", false);


            ControlLoad.CboTipoGeneral(CoModoPago, EnuTipoGeneral.Contabilidad.ModoPago_, ".:Todos:.", false);

        }

        public void BtnPersonaNuevo_Click(object? sender, EventArgs e)
        {
            if (CoTipoDocumento.SelectedValue is null)
            {
                MessageBox.Show("Seleccione el Proyecto");
                return;
            }

            CompraModel model = new();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            //model.CoModulo = CoTipoDocumento.SelectedValue.Text().Num();
            //model.CoTipoPersona = CoModoPago.SelectedValue.Text().Num();
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmCompraGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
        private void BtnLast_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnNext_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnPrevius_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnFirst_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);

        private void GrdCompraConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.Pagging = true;
            st.ShowSearch = false;
            st.ButtonLst = new List<Button>();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += Compra_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            GrdCompra.BtnFirst.Click -= BtnFirst_Click;
            GrdCompra.BtnFirst.Click += BtnFirst_Click;

            GrdCompra.BtnPrevius.Click -= BtnPrevius_Click;
            GrdCompra.BtnPrevius.Click += BtnPrevius_Click;

            GrdCompra.BtnNext.Click -= BtnNext_Click;
            GrdCompra.BtnNext.Click += BtnNext_Click;

            GrdCompra.BtnLast.Click -= BtnLast_Click;
            GrdCompra.BtnLast.Click += BtnLast_Click;

            st.HeaderLst = new List<HeaderModel> {
               new HeaderModel() { Title="Documento", Name= "NoDocumento", Col=1 },
               new HeaderModel() { Title="Fecha", Name= "FeCompra", Col=1, TypeData = eGrid.TypeData.Date },
               new HeaderModel() { Title="Proveedor", Name= "Proveedor.NoNombreCompleto", Col=1 },
                new HeaderModel() { Title="Moneda", Name= "NoMonedaSigla", Col=1 },
               new HeaderModel() { Title="Impuesto", Name= "SsImpuesto", Col=1,TypeData = eGrid.TypeData.Decimal },//SsTotal
               new HeaderModel() { Title="Total", Name= "SsTotal", Col=1,TypeData = eGrid.TypeData.Decimal },//
            new HeaderModel() { Title="Precio", Name= "SsPrecio", Col=1,TypeData = eGrid.TypeData.Decimal },
               new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click=Compra_Delete_Click },
               new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click=Compra_Edit_Click }
            };

            GrdCompra.Titulo = "Listado de Compras";
            GrdCompra.Row_Paint -= Compra_Row_Paint;
            GrdCompra.Row_Paint += Compra_Row_Paint;

            GrdCompra.Config(st);
        }

        private void GetAll(int? pageIndex = 0)
        {
            CompraBusiness bCompra = new();
            List<CompraModel> lst = bCompra.GetAll(new CompraModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential.CoEmpresa,
                    FeInicio = FeInicio.SetFecha(),
                    FeFinal = FeFinal.SetFecha(),
                    CoTipoDocumento = CoTipoDocumento.SelectedValue.Text().Num(),
                    CoModoPago = null,
                    CoProveedor = null,
                    NoInputSearch = null,
                    CoEstReg = CoEstReg.SelectedValue.Text().Num(),
                    PageIndex = pageIndex
                }
            }).ToList();
            lst = lst.OrderByDescending(x => x.FeCompra).ThenBy(y => y.CoTipoDocumento).ToList();

            GrdCompra.Bind(lst);

        }

        private void Compra_Nuevo_Click(object? sender, EventArgs e)
        {
            CompraModel model = new();
            model.CoLocal = CoLocal;
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmCompraGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        public void Compra_Row_Paint(object? sender, GridEventArgs e)
        {
            if (e.Row != null)
            {
                CompraModel? model = (CompraModel?)e.Model;

                //if (model.CoEstadoBono != null)
                //{
                //    Color color = System.Drawing.ColorTranslator.FromHtml(model.NoEstadoBonoColor);

                //    e.Row.Cells["NoModoPago"].Style.BackColor = color;
                //    e.Row.Cells["NoModoPago"].ToolTipText = model.NoEstadoBono;
                //}

            }
        }
        //public void Persona_EstReg_Click(object sender, EventArgs e)
        //{
        //    PersonaModel? model = (PersonaModel?)e.Model;
        //    model.CoEstadoPagina = CoEstadoPagina.Edicion;

        //    FrmPersonaEstReg frm = new(model);
        //    frm.Refresh += new EventHandler(Refresh);
        //    Formu.Show(frm, this.MdiParent);
        //}


        public void Compra_Edit_Click(object? sender, EventArgs e)
        {
            CompraModel? model = (CompraModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmCompraGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
        public void Compra_Delete_Click(object? sender, EventArgs e)
        {
            CompraModel? model = (CompraModel?)sender;
            CompraBusiness bCompra = new();
            bCompra.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }
        public void Refresh(object? sender, EventArgs e)
        {
            //ProyectoModel? model = sender as ProyectoModel;
            GetAll();
        }

        private void BtnSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }




        private void BtnPersonaBusca_Click(object sender, EventArgs e)
        {
            GetAll();
        }

        private void BtnPersonaSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

    }
}
