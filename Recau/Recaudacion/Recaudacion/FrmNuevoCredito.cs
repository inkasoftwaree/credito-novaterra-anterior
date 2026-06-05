using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;
using Mozo.Model.Urbano;
using Mozo.UrbanoBusiness;
using Recaudacion.Helper;
using Recaudacion.Report;
using System.Data;

namespace Recaudacion
{
    public partial class FrmNuevoCredito : Form
    {
        public int? CoCredito { get; set; }
        public int? CoCliente { get; set; }


        public FrmNuevoCredito(int? coCredito)
        {
            InitializeComponent();
            CoCredito = coCredito;
            //CoCredito = coCredito;
        }

        private void LoadCoEstReg()
        {
            ControlLoad.CboTipoGeneral(CboCoEstReg, EnuTipoGeneral.Urbano.EstadoCredito);
        }

        private void LoadVendedor()
        {
            PersonaBusiness personaBusiness = new();
            List<PersonaModel> PersonaLst = personaBusiness.GetAllActive(new PersonaModel() { CoTipoPersona = EnuTipoGeneral.TipoPersona.Urbano.Vendedor.CoTipoPersona });

            PersonaLst.Insert(0, new PersonaModel() { NoPersona = ".:Seleccionar:." });
            CboVendedor.DisplayMember = "NoNombreCompleto";
            CboVendedor.ValueMember = "CoPersona";
            CboVendedor.DataSource = PersonaLst;

            CboVendedor.Refresh();
        }
        private void LoadEtapa()
        {
            EtapaBusiness etapaBusiness = new();
            List<EtapaModel> EtapaLst = etapaBusiness.GetAllActive(new EtapaModel() { CoProyecto = EnuCommon.PROYECTO_DEFAULT });
            EtapaLst = EtapaLst.OrderBy(x => x.CoEtapa).ToList();
            EtapaLst.Insert(0, new EtapaModel() { NoEtapa = ".:Seleccionar:." });
            CboEtapa.DisplayMember = "NoEtapa";
            CboEtapa.ValueMember = "CoEtapa";
            CboEtapa.DataSource = EtapaLst;

            CboEtapa.Refresh();
        }

        private void LoadManzana(int? coEtapa)
        {
            ManzanaBusiness manzanaBusiness = new();
            List<ManzanaModel> ManzanaLst = manzanaBusiness.GetAllActive(new ManzanaModel() { CoEtapa = coEtapa });
            ManzanaLst = ManzanaLst.OrderBy(x => x.NoManzana).ToList();
            ManzanaLst.Insert(0, new ManzanaModel() { NoManzana = ".:Seleccionar:." });
            CboManzana.DisplayMember = "NoManzana";
            CboManzana.ValueMember = "NoManzana";
            CboManzana.DataSource = ManzanaLst;
            CboManzana.Refresh();
        }

        private void LoadLote(int? coEtapa, string? noManzana, LoteModel? lote)
        {
            LoteBusiness loteBusiness = new();
            List<LoteModel> LoteLst = loteBusiness.GetAllActiveByManzana(new LoteModel() { CoProyecto = EnuCommon.PROYECTO_DEFAULT, CoEtapa = coEtapa, NoManzana = noManzana });
            if (lote != null)
            {
                if (lote.CoLote != null && lote.CoLote > 0)
                {
                    LoteModel tmp = LoteLst.Find(x => x.CoLote == lote.CoLote);
                    if (tmp == null)
                    {
                        LoteLst.Add(lote);
                    }
                }
            }

            LoteLst = LoteLst.OrderBy(x => x.NuLote).ToList();
            LoteLst.Insert(0, new LoteModel() { NuLote = null });
            CboLote.DisplayMember = "NuLote";
            CboLote.ValueMember = "CoLote";
            CboLote.DataSource = LoteLst;
            CboLote.Refresh();
        }


        private void LoadPagos(int? coCredito)
        {
            DocPagoBusiness docPagoBusiness = new();
            List<DocPagoModel> docPagoLst = docPagoBusiness.GetAll(new DocPagoModel() { CoCredito = CoCredito });
            docPagoLst = docPagoLst.OrderByDescending(x => x.FeOperacion).ToList();



            DgvPagos.DataSource = null;
            //Set AutoGenerateColumns False
            DgvPagos.AutoGenerateColumns = false;
            DgvPagos.EnableHeadersVisualStyles = false;
            //Set Columns Count
            DgvPagos.ColumnCount = 10;

            //Add Columns

            DgvPagos.Columns[0].Name = "NoTipoPago2";
            DgvPagos.Columns[0].HeaderText = "Concepto";
            DgvPagos.Columns[0].DataPropertyName = "NoTipoPago2";
            DgvPagos.Columns[0].Width = 100;

            DgvPagos.Columns[1].Name = "NoBanco";
            DgvPagos.Columns[1].HeaderText = "Banco";
            DgvPagos.Columns[1].DataPropertyName = "NoBanco";
            DgvPagos.Columns[1].Width = 80;
            DgvPagos.Columns[1].HeaderCell.Style.BackColor = System.Drawing.Color.Aquamarine;

            DgvPagos.Columns[2].Name = "FeOperacion2";
            DgvPagos.Columns[2].HeaderText = "Fecha";
            DgvPagos.Columns[2].DataPropertyName = "FeOperacion2";
            DgvPagos.Columns[2].Width = 100;
            DgvPagos.Columns[2].HeaderCell.Style.BackColor = System.Drawing.Color.Aquamarine;

            DgvPagos.Columns[3].Name = "NuOperacion";
            DgvPagos.Columns[3].HeaderText = "Operación";
            DgvPagos.Columns[3].DataPropertyName = "NuOperacion";
            DgvPagos.Columns[3].Width = 80;
            DgvPagos.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter;
            DgvPagos.Columns[3].HeaderCell.Style.BackColor = System.Drawing.Color.Aquamarine;

            DgvPagos.Columns[4].Name = "SsMonto";
            DgvPagos.Columns[4].HeaderText = "Monto";
            DgvPagos.Columns[4].DataPropertyName = "SsMonto";
            DgvPagos.Columns[4].Width = 80;
            DgvPagos.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopRight;
            DgvPagos.Columns[4].DefaultCellStyle.Format = "0.00##";
            DgvPagos.Columns[4].HeaderCell.Style.BackColor = System.Drawing.Color.Aquamarine;


            DgvPagos.Columns[5].Name = "NuDocumento";
            DgvPagos.Columns[5].HeaderText = "Boleta Venta";
            DgvPagos.Columns[5].DataPropertyName = "NuDocumento";
            DgvPagos.Columns[5].Width = 80;

            DgvPagos.Columns[6].Name = "FeDocumento2";
            DgvPagos.Columns[6].HeaderText = "Fecha Venta";
            DgvPagos.Columns[6].DataPropertyName = "FeDocumento2";
            DgvPagos.Columns[6].Width = 80;

            DgvPagos.Columns[7].Name = "NuDocumentoCredito";
            DgvPagos.Columns[7].HeaderText = "Boleta Crédito";
            DgvPagos.Columns[7].DataPropertyName = "NuDocumentoCredito";
            DgvPagos.Columns[7].Width = 80;

            DgvPagos.Columns[8].Name = "FeDocumentoCredito2";
            DgvPagos.Columns[8].HeaderText = "Fecha Crédito";
            DgvPagos.Columns[8].DataPropertyName = "FeDocumentoCredito2";
            DgvPagos.Columns[8].Width = 80;

            DgvPagos.Columns[9].Name = "NoEstReg";
            DgvPagos.Columns[9].HeaderText = "Estado";
            DgvPagos.Columns[9].DataPropertyName = "NoEstReg";
            DgvPagos.Columns[9].Width = 80;

          

            if (docPagoLst.Count > 0)
            {
                LblNuRegistro.Text = docPagoLst.Count().Text() + " registros.";
                TxtTotalPago.Text = docPagoLst.Where(x => x.CoEstReg == 1).Sum(y => y.SsMonto).NumFormatExcel().Text();

                //docPagoLst.Add(new DocPagoModel() { SsMonto = docPagoLst.Sum(x => x.SsMonto), NuSubOperacion = "Total:" });

                DgvPagos.DataSource = docPagoLst;
                BtnBuscaCliente.Enabled = false;
            }

            foreach (DataGridViewRow row in DgvPagos.Rows)
            {
                DocPagoModel? docPago = row.DataBoundItem as DocPagoModel;
                if (docPago == null) return;

                DataGridViewCellStyle cellStyle1 = new();
                cellStyle1.Font = new System.Drawing.Font(this.Font, FontStyle.Regular);// { Style };


                //row.Cells[0].Style = cellStyle1;
                cellStyle1.ForeColor = System.Drawing.Color.Blue;

                if (docPago.CoEstReg > 1)
                {
                    cellStyle1.ForeColor = System.Drawing.Color.Red;
                }

                row.Cells[9].Style = cellStyle1;

            }
        }

        private void dgwPersona_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void GetById()
        {
            DgvPagos.Visible = false;
            BtnNuevoPago.Visible = false;
            LblTituloGrillaPago.Visible=false;
            LblNuRegistro.Visible = false;
            GpbCambioTitularidad.Visible = false;

            LoadEtapa();
            LoadVendedor();
            LoadCoEstReg();
            CreditoBusiness creditoBusiness = new();
            CreditoModel? Credito = null;
            if (CoCredito > 0)
            {
                DgvPagos.Visible = true;
                BtnNuevoPago.Visible = true;
                LblTituloGrillaPago.Visible = true;
                LblNuRegistro.Visible = true;
                GpbCambioTitularidad.Visible = true;

                Credito = creditoBusiness.GetById(new CreditoModel() { CoCredito = CoCredito });

                CoCliente = Credito.CoCliente;
                TxtCliente.Text = Credito.Cliente.NoNombreCompleto;


                CboEtapa.SelectedValue = Credito.CoEtapa;


                LoadManzana(Credito.CoEtapa);
                CboManzana.SelectedValue = Credito.Lote.NoManzana;

                LoadLote(Credito.CoEtapa, Credito.Lote.NoManzana, Credito.Lote);



                CboLote.SelectedValue = Credito.Lote.CoLote;

                CboCoEstReg.SelectedValue = Credito.CoEstReg??0;

                TxtSsMonto.Text = Credito.SsMonto.NumFormatExcel().Text();                

                CboVendedor.SelectedValue = Credito.CoVendedor;

               

                LoadPagos(CoCredito);
                LoadCambioTitularidadCliente();
            }
            else
            {



            }




        }

        private void FrmNuevoCredito_Load(object sender, EventArgs e)
        {
            GetById();

        }

        private void BtnBuscaCliente_Click(object sender, EventArgs e)
        {
            FrmSearchPersona frmSearchPersona = new();
            //frmSearchPersona.MdiParent = ActiveForm;
            frmSearchPersona.StartPosition = FormStartPosition.CenterScreen;
            frmSearchPersona.SetPersona += new EventHandler(this.SetCliente);
            frmSearchPersona.Show(this.MdiParent);
        }

        public void SetCliente(object sender, EventArgs e)
        {
            PersonaModel? Cliente = sender as PersonaModel;
            CoCliente = Cliente.CoPersona;
            TxtCliente.Text = Cliente.NoNombreCompleto;
        }
        private void CboEtapa_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadManzana(CboEtapa.SelectedValue.Text().Num());
        }

        private void BtnGraba_Click(object sender, EventArgs e)
        {
            if (CoCliente is null || CoCliente < 0)
            {
                MessageBox.Show("Seleccione el Cliente");
                return;
            }


            CreditoBusiness creditoBusiness = new();
            CreditoModel Credito = new();
            Credito.CoProyecto = EnuCommon.PROYECTO_DEFAULT;
            Credito.CoCredito = CoCredito;
            Credito.CoCliente = CoCliente;

            // CboVendedor.SelectedValue = Credito.CoVendedor;
            Credito.CoVendedor = CboVendedor.SelectedValue.Text().Num();
            Credito.CoEtapa = CboEtapa.SelectedValue.Text().Num();
            Credito.CoLote = CboLote.SelectedValue.Text().Num();
            Credito.FeCredito = "00000000";
            Credito.CoModoPago = 1;
            Credito.SsMonto = TxtSsMonto.Text.Deci();
            Credito.CoEstReg = CboCoEstReg.SelectedValue.Text().Num();


            if (Credito.CoEtapa is null || Credito.CoEtapa < 0)
            {
                MessageBox.Show("Seleccione la Etapa");
                return;
            }

            if (Credito.CoLote is null || Credito.CoLote < 0)
            {
                MessageBox.Show("Seleccione el Lote");
                return;
            }



            if (Credito.SsMonto is null || Credito.SsMonto <= 0)
            {
                MessageBox.Show("Ingrese el Precio");
                return;
            }

          

            if (Credito.CoVendedor is null || Credito.CoVendedor < 0)
            {
                MessageBox.Show("Seleccione el Vendedor");
                return;
            }

            if (Credito.CoEstReg is null || Credito.CoEstReg < 0)
            {
                MessageBox.Show("Seleccione el estado del registro");
                return;
            }

            if (Credito.CoCredito > 0)
            {
                creditoBusiness.Update(Credito);
            }
            else
            {
                Credito.CoCredito = creditoBusiness.Insert(Credito);
                CoCredito = Credito.CoCredito;
            }
            GetById();
            MessageBox.Show("Se grabo el registro");


        }

        private void TxtSsPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            Numeric.ValidateDecimal(sender, e);
        }



        private void CboManzana_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLote(CboEtapa.SelectedValue.Text().Num(), CboManzana.SelectedValue.Text(), null);
        }

        private void TxtSsPrecio_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtSsInicial_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtSsPrecioFinal_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtSsInicial_KeyPress(object sender, KeyPressEventArgs e)
        {
            Numeric.ValidateDecimal(sender, e);
        }

        private void TxtSsMontoAcordado_KeyPress(object sender, KeyPressEventArgs e)
        {
            Numeric.ValidateDecimal(sender, e);
        }

        private void TxtSsPrecioFinal_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void GpbPago_Enter(object sender, EventArgs e)
        {

        }

        private void BtnNuevoPago_Click(object sender, EventArgs e)
        {
            FrmPagoNuevo frmPagoNuevo = new FrmPagoNuevo(CoCredito, 0);
            //frmPagoNuevo.MdiParent = ActiveForm;
            frmPagoNuevo.StartPosition = FormStartPosition.CenterScreen;
            frmPagoNuevo.SetPago += new EventHandler(this.SetPago);
            frmPagoNuevo.Show(this.MdiParent);
        }

        public void SetPago(object sender, EventArgs e)
        {
            LoadPagos(CoCredito);
        }

        private void DgvPagos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtnSale_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void borarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void BtnDocPagoEdit_Click(object sender, EventArgs e)
        {
            if (DgvPagos.CurrentRow == null) return;
            DocPagoModel? DocPago = DgvPagos.CurrentRow.DataBoundItem as DocPagoModel;
            if (DocPago == null) return;

            FrmPagoNuevo frmPagoNuevo = new FrmPagoNuevo(CoCredito, DocPago.CoDocPago);
            //frmPagoNuevo.MdiParent = ActiveForm.MdiParent;
            frmPagoNuevo.StartPosition = FormStartPosition.CenterScreen;
            frmPagoNuevo.SetPago += new EventHandler(this.SetPago);
            frmPagoNuevo.Show(this.MdiParent);
        }
        private List<CreditoModel>? GetCriterio()
        {
            List<CreditoModel> CreditoLst = null;
            CreditoBusiness creditoBusiness = new();
            CreditoModel Credito = new();
            Credito.CoProyecto = EnuCommon.PROYECTO_DEFAULT;
            Credito.CoEtapa = CboEtapa.SelectedValue.Text().Num();
            Credito.CoCliente = CoCliente;

            CreditoLst = creditoBusiness.RptAll(Credito);

            CreditoLst = CreditoLst.OrderBy(x => x.CoCredito).ThenByDescending(x => x.Pago.FeOperacion).ToList();
            return CreditoLst;
        }
        private void BtnExporta_Click(object sender, EventArgs e)
        {
            PrtPagos rpt = new();

            List<CreditoModel>? CreditoLst = GetCriterio();
            rpt.ExportaDetaleXls(CreditoLst);
        }

        private void BtnCambioTituloNuevo_Click(object sender, EventArgs e)
        {
            FrmSearchPersona frmSearchPersona = new();
            //frmSearchPersona.MdiParent = ActiveForm;
            frmSearchPersona.StartPosition = FormStartPosition.CenterScreen;
            frmSearchPersona.SetPersona += new EventHandler(this.SetCambioTitularidadCliente);
            frmSearchPersona.Show(this.MdiParent);
        }

        public void SetCambioTitularidadCliente(object sender, EventArgs e)
        {
            PersonaModel? NuevoCliente = sender as PersonaModel;

            CambioTituloBusiness cambioTituloBusiness = new();
            CambioTituloModel cambioTitulo = new();
            //           @CoEmpresa INT,
            cambioTitulo.CoProyecto = EnuCommon.PROYECTO_DEFAULT;
            cambioTitulo.CoCredito = CoCredito;
            cambioTitulo.CoClienteDespues = NuevoCliente.CoPersona;

            cambioTitulo.CoCambioTitulo = cambioTituloBusiness.Insert(cambioTitulo);

            GetById();
        }


        public void LoadCambioTitularidadCliente()
        {

            CambioTituloBusiness cambioTituloBusiness = new();
            CambioTituloModel cambioTitulo = new();
            cambioTitulo.CoProyecto = EnuCommon.PROYECTO_DEFAULT;
            cambioTitulo.CoCredito = CoCredito;
            List<CambioTituloModel> lst = cambioTituloBusiness.GetAll(cambioTitulo);


            DgvCambioTitularidad.DataSource = null;
            DgvCambioTitularidad.Columns.Clear();
            //Set AutoGenerateColumns False
            DgvCambioTitularidad.AutoGenerateColumns = false;
            DgvCambioTitularidad.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            //Set Columns Count
            DgvCambioTitularidad.ColumnCount = 1;

            //Add Columns

            DgvCambioTitularidad.Columns[0].Name = "NoClienteAntes";
            DgvCambioTitularidad.Columns[0].HeaderText = "Clientes anteriores";
            DgvCambioTitularidad.Columns[0].DataPropertyName = "NoClienteAntes";
            DgvCambioTitularidad.Columns[0].Width = 220;



            DataGridViewButtonColumn uninstallButtonColumn = new DataGridViewButtonColumn();
            //uninstallButtonColumn.CellTemplate = new DataGridViewTextBoxCell() { Value="Aceptar"};
            uninstallButtonColumn.Name = "Delete";
            uninstallButtonColumn.Text = "Eliminar";
            uninstallButtonColumn.HeaderText = "Delete";
            uninstallButtonColumn.UseColumnTextForButtonValue = true;

            int columnIndex = 1;
            if (DgvCambioTitularidad.Columns["Delete"] == null)
            {
                DgvCambioTitularidad.Columns.Insert(columnIndex, uninstallButtonColumn);
            }



            if (lst.Count > 0)
            {

                DgvCambioTitularidad.DataSource = lst;
            }


            DgvCambioTitularidad.CellClick -= dgwPersona_CellClick2;
            DgvCambioTitularidad.CellClick += dgwPersona_CellClick2;


        }

        private void dgwPersona_CellClick2(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == DgvCambioTitularidad.Columns["Delete"].Index)
            {
                if (DgvCambioTitularidad.CurrentRow == null) return;
                CambioTituloModel? CambioTitulo = DgvCambioTitularidad.CurrentRow.DataBoundItem as CambioTituloModel;
                if (CambioTitulo == null) return;

                CambioTituloBusiness cambioTituloBusiness = new();
                CambioTituloModel cambioTitulo = new();
                cambioTitulo.CoCambioTitulo = CambioTitulo.CoCambioTitulo;
                cambioTituloBusiness.Delete(cambioTitulo);
                LoadCambioTitularidadCliente();
                GetById();
                MessageBox.Show("Se elemino el registro");

            }
        }

        private void DgvCambioTitularidad_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       
    }
}
