using System.Data;

using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.Model.Urbano;

namespace Logistica.Credito.Venta
{
    public partial class FrmVentaAdd : Form
    {
        private VentaModel? Venta { get; set; }

        private VentaModel? Model { get; set; }

        public event EventHandler? Refresh;
        public FrmVentaAdd(VentaModel? model)
        {
            InitializeComponent();
            Model = model;
            this.Text = "Seleccionar Boleta - Monto a pagar:" + Model.SsMonto.NumFormatExcel(2);
        }
        private void PopulateVenta()
        {
            VentaBusiness bVenta = new();
            List<VentaModel> lst = bVenta.GetAllBoletaByCreditoSinUso(new VentaModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito,
                CoTipoDocumentoTributario = EnuTipoGeneral.Contabilidad.DocumentoTributario.Boleta
            }).ToList();

            lst = lst.OrderBy(x => x.CoProyecto).ToList();
            lst.Insert(0, new VentaModel() { });
            CoVenta.DisplayMember = "NoVentaMonoSpace";
            CoVenta.ValueMember = "CoVenta";
            CoVenta.DataSource = lst;

            CoVenta.Refresh();


            CoVenta.DropDownStyle = ComboBoxStyle.DropDownList;
            //All the elements in the control are drawn manually and can differ in size.
            CoVenta.DrawMode = DrawMode.OwnerDrawFixed;
            CoVenta.DrawItem += CoVenta_DrawItem;
            //CoVenta.DropDownClosed += CoVenta_DropDownClosed;
        }



        private void CoVenta_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index >= 0)
            {
                VentaModel? model = CoVenta.Items[e.Index] as VentaModel;

                var txt = CoVenta.GetItemText(CoVenta.Items[e.Index]);
                // var color = (Color)CoEstadoBono.Items[e.Index];
                ///#f50202
                string Color = "#025bf5";
                if (model.CoEstReg == 0)
                {
                    Color = "#f50202";

                }
                else if (model.CoEstReg == 1)
                {
                    Color = "#025bf5";

                }
                else
                {
                    Color = "#fff";
                }
                System.Drawing.Color color = System.Drawing.ColorTranslator.FromHtml(Color);

                var r1 = new Rectangle(e.Bounds.Left + 1, e.Bounds.Top + 1,
                    2 * (e.Bounds.Height - 2), e.Bounds.Height - 2);
                var r2 = Rectangle.FromLTRB(r1.Right + 2, e.Bounds.Top,
                    e.Bounds.Right, e.Bounds.Bottom);
                using (var b = new SolidBrush(color))
                    e.Graphics.FillRectangle(b, r1);
                e.Graphics.DrawRectangle(Pens.Black, r1);
                TextRenderer.DrawText(e.Graphics, txt, CoVenta.Font, r2,
                    CoVenta.ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }


        private void FrmVentaAdd_Load(object sender, EventArgs e)
        {
            PopulateVenta();
            //BtnVentaNuevo.Click -= BtnVentaNuevo_Click;
            //BtnVentaNuevo.Click += BtnVentaNuevo_Click;

            BtnVentaSelecciona.Click -= BtnVentaSelecciona_Click;
            BtnVentaSelecciona.Click += BtnVentaSelecciona_Click;
        }



        private void BtnVentaSelecciona_Click(object sender, EventArgs e)
        {
            VentaModel model = CoVenta.SelectedItem as VentaModel;

            if (model == null)
            {
                "Seleccione el Documento".showWarning(); return;
            }

            if (Model == null)
            {
                "Seleccione el Documento".showWarning(); return;
            }

            decimal? ssMontoAsignar = SsMontoAsignar.Text.Deci();
            if (ssMontoAsignar <= 0)
            {
                //"El Monto debe se Mayo que Cero.".showWarning(); return;
            }

            if (Model.SsMontoDisponible < ssMontoAsignar)
            {
                "El monto ingresado debe ser menor o igual al monto disponible.".showWarning(); return;
            }

            if (ssMontoAsignar > Model.SsMonto)
            {
                "El monto ingresado es mayor a monto requerido.".showWarning(); return;
            }

            model.SsMontoDisponible = ssMontoAsignar;


            PopulateVenta();

            Refresh(model, null);



            //this.Hide();
        }

        private void CoVenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            VentaModel itemSelect = CoVenta.SelectedItem as VentaModel;
            VentaBusiness bVenta = new();
            CuotaVentaBusiness bCuotaVenta = new();

            CuotaBusiness bCuota = new();
            VentaModel? model = bVenta.GetById(itemSelect);

            if (model == null)
            {
                SsMontoAsignar.Text = null;
                SsMontoDisponible.Text = null;
                //SsMontoDisponible.Text = null;
            }
            else
            {
                //Model = model;
                //model.CoVenta = Model.CoVenta;
                //SsMonto.Text = model.SsMonto.NumFormatExcel(2);
                CuotaModel Cuota = bCuota.GetById(new CuotaModel() { CoEmpresa = Model.CoEmpresa, CoCuota = Model.CoCuota });


                List<CuotaVentaModel> CuotaVentaLst = bCuotaVenta.GetAllByVenta(new CuotaVentaModel()
                {
                    CoEmpresa = model.CoEmpresa,
                    CoVenta = model.CoVenta
                }).ToList();

                //CuotaVentaModel? CuotaVenta = CuotaVentaLst.FirstOrDefault(x => x.CoCuota == Cuota.CoCuota);

                if (CuotaVentaLst != null)
                {
                    model.SsMontoDisponible = (model.SsMonto ?? 0) - (CuotaVentaLst.Sum(x => x.SsMonto) ?? 0);
                }
                else
                {
                    model.SsMontoDisponible = model.SsMonto ?? 0;
                }

                //if (Model.ss)

                SsMontoDisponible.Text = (model.SsMontoDisponible ?? 0).NumFormatExcel(2);

                if (model.SsMontoDisponible <= Cuota.SsCuotaDebe)
                {
                    SsMontoAsignar.Text = (model.SsMontoDisponible ?? 0).NumFormatExcel(2);
                }
                else
                {
                    SsMontoAsignar.Text = Cuota.SsCuotaDebe.NumFormatExcel(2);
                }

            }
        }

        private void BtnVentaNuevo_Click(object sender, EventArgs e)
        {
            //VentaModel model = new()
            //{
            //    CoEmpresa = Model.CoEmpresa,
            //    CoProyecto = Model.CoProyecto,
            //    CoEtapa = Model.CoEtapa,
            //    CoCredito = Model.CoCredito,
            //    CoTipoDocumentoTributario = EnuTipoGeneral.Contabilidad.DocumentoTributario.Boleta,
            //    CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo
            //};
            VentaModel model = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoProyecto = Model.CoProyecto,
                CoEtapa = Model.CoEtapa,
                CoCredito = Model.CoCredito,
                CoTipoDocumentoTributario = EnuTipoGeneral.Contabilidad.DocumentoTributario.Boleta,
                CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo
            };

            FrmVentaGetById frm = new(model);
            frm.Refresh += new EventHandler(OnVentaRefresh);
            Formu.Show(frm, this.ParentForm.MdiParent);
        }

        private void OnVentaRefresh(object sender, EventArgs e) => PopulateVenta();

        private void SsMontoAsignar_DoubleClick(object sender, EventArgs e)
        {
            SsMontoAsignar.ReadOnly = false;
        }


    }
}
