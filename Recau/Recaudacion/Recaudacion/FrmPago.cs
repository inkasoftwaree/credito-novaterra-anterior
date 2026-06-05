using DocumentFormat.OpenXml.Spreadsheet;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;
using Mozo.Model.Urbano;
using Mozo.UrbanoBusiness;
using Recaudacion.Helper;
using Recaudacion.Report;
using System.Data;
using System.Windows.Forms;

namespace Recaudacion
{
    public partial class FrmPago : Form
    {
        public FrmPago()
        {
            InitializeComponent();
        }
        private void LoadCoEstReg()
        {
            ControlLoad.CboTipoGeneral(CboCoEstReg, EnuTipoGeneral.Urbano.EstadoCredito, ".:Todos:.");
        }

        private void LoadEtapa()
        {
            EtapaBusiness etapaBusiness = new();
            List<EtapaModel> EtapaLst = etapaBusiness.GetAllActive(new EtapaModel() { CoProyecto = EnuCommon.PROYECTO_DEFAULT });
            EtapaLst = EtapaLst.OrderBy(x => x.CoEtapa).ToList();
            EtapaLst.Insert(0, new EtapaModel() { NoEtapa = ".:Todos:." });
            CboEtapa.DisplayMember = "NoEtapa";
            CboEtapa.ValueMember = "CoEtapa";
            CboEtapa.DataSource = EtapaLst;

            CboEtapa.Refresh();
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            DtpFeInicial.Format = DateTimePickerFormat.Custom;
            DtpFeInicial.CustomFormat = "dd/MM/yyyy";
            DtpFeInicial.MaxDate = DateTime.Today;
            DtpFeInicial.Checked = false;
            DtpFeInicial.Visible = false;

            DtpFeFinal.Format = DateTimePickerFormat.Custom;
            DtpFeFinal.CustomFormat = "dd/MM/yyyy";
            DtpFeFinal.MaxDate = DateTime.Today;
            DtpFeFinal.Checked = false;
            DtpFeFinal.Visible = false;

            LblFecha1.Visible = false;
            LblFecha2.Visible = false;
            LoadEtapa();
            LoadCoEstReg();
        }

        private void BtnNuevoPago_Click(object sender, EventArgs e)
        {

            FrmNuevoCredito frmNuevoCredito = new FrmNuevoCredito(0);
            frmNuevoCredito.StartPosition = FormStartPosition.CenterScreen;
            //frmNuevoCredito.ShowDialog(this.MdiParent);
            frmNuevoCredito.Show(this.MdiParent);

            //TestModalForm.showdialog(this.MdiParent);
        }

        private void pagosToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private List<CreditoModel>? GetCriterio(int NuConsulta = 1)
        {
            List<CreditoModel> CreditoLst = null;
            CreditoBusiness creditoBusiness = new();
            CreditoModel Credito = new();
            Credito.CoProyecto = EnuCommon.PROYECTO_DEFAULT;
            Credito.CoEtapa = CboEtapa.SelectedValue.Text().Num();
            Credito.NoManzana = CboManzana.SelectedValue.Text();
            Credito.Lote = new();
            Credito.Lote.CoLote = CboLote.SelectedValue.Text().Num();
            Credito.NoInputSearch = TxtNoInputSearch.Text;
            Credito.CoEstReg = CboCoEstReg.SelectedValue.Text().Num();
            if (DtpFeInicial.Checked == true)
            {
                Credito.FeInicial = DtpFeInicial.Value.ToString("yyyyMMdd");
            }


            if (DtpFeFinal.Checked == true)
            {
                Credito.FeFinal = DtpFeFinal.Value.ToString("yyyyMMdd");
            }


            if (Credito.CoEtapa is null || Credito.CoEtapa < 0)
            {
                MessageBox.Show("Seleccione la Etapa");
                return null;
            }

            if (NuConsulta == 1)
            {
                if (OptCredito.Checked == true)
                {
                    CreditoLst = creditoBusiness.GetAll2(Credito);
                    CreditoLst = CreditoLst.OrderBy(x => x.Lote.NoManzana).ThenBy(y => y.Lote.NuLote).ThenBy(y => y.CoCliente).ToList();
                }
                else
                {
                    CreditoLst = creditoBusiness.GetAll(Credito);
                    CreditoLst = CreditoLst.OrderBy(x => x.Lote.NoManzana).ThenBy(y => y.Lote.NuLote).ThenBy(y => y.CoCliente).ThenByDescending(x => x.Pago.FeOperacion).ToList();
                }

                //IEnumerable<IGrouping<int?,CreditoModel>> grp = CreditoLst.GroupBy(x => x.CoCredito);
                //foreach(IGrouping<int?, CreditoModel> itemGropu in grp)
                //{
                //    int? CoCredito = itemGropu.Key;
                //  List<CreditoModel> lst =  CreditoLst.Where(x => x.CoCredito == CoCredito).ToList();
                //  int? CoDocPago =  lst.Min(x => x.Pago.CoDocPago);

                //    foreach(CreditoModel credito in lst.Where(x=> x.Pago.CoDocPago!= CoDocPago))
                //    {
                //        credito.Cliente.NuDocumento = null;
                //        credito.Cliente.NoTipoDocumentoSigla = null;
                //        credito.Cliente.NoPersona = null;
                //        credito.Cliente.NoApellidoP = null;
                //        credito.Cliente.NoApellidoM = null;

                //        credito.Vendedor.NoPersona = null;
                //        credito.Vendedor.NoApellidoP = null;
                //        credito.Vendedor.NoApellidoM = null;



                //        credito.Lote.NoManzana= null;

                //        credito.Lote.NuLote = null;

                //        credito.NoEtapa = null;
                //    }
                //}
            }
            else
            {
                if (OptCredito.Checked == true)
                {
                    CreditoLst = creditoBusiness.RptAll2(Credito);
                    CreditoLst = CreditoLst.OrderBy(x => x.Lote.NoManzana).ThenBy(y => y.Lote.NuLote).ThenBy(y => y.CoCliente).ToList();
                }
                else
                {
                    CreditoLst = creditoBusiness.RptAll(Credito);
                    CreditoLst = CreditoLst.OrderBy(x => x.Lote.NoManzana).ThenBy(y => y.Lote.NuLote).ThenBy(y => y.CoCliente).ThenByDescending(x => x.Pago.FeOperacion).ToList();
                }


               
            }


            return CreditoLst;
        }
        private void BtnBuscaCredito_Click(object sender, EventArgs e)
        {


            List<CreditoModel>? CreditoLst = GetCriterio(1);

            if (CreditoLst == null)
            {
                return;
            }

            LblRowCount.Text = CreditoLst.Count().Text() + " registros.";

            DgwPagos.DataSource = null;
            DgwPagos.Columns.Clear();
            //Set AutoGenerateColumns False
            DgwPagos.AutoGenerateColumns = false;
            DgwPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            //Set Columns Count

            if (OptCredito.Checked == true)
            {
                DgwPagos.ColumnCount = 7;
            }
            else
            {
                DgwPagos.ColumnCount = 17;
            }

            DgwPagos.EnableHeadersVisualStyles = false;
            //Add Columns

            DgwPagos.Columns[0].Name = "Cliente_NoNombreCompletoAndNoDocumento";
            DgwPagos.Columns[0].HeaderText = "Cliente";
            DgwPagos.Columns[0].DataPropertyName = "Cliente_NoNombreCompletoAndNoDocumento";
            DgwPagos.Columns[0].Width = 200;          
            DgwPagos.Columns[0].HeaderCell.Style.BackColor = System.Drawing.Color.Orange;


            DgwPagos.Columns[1].Name = "NoEtapa";
            DgwPagos.Columns[1].HeaderText = "Etapa";
            DgwPagos.Columns[1].DataPropertyName = "NoEtapa";
            DgwPagos.Columns[1].Width = 60;
            DgwPagos.Columns[1].HeaderCell.Style.BackColor = System.Drawing.Color.Orange;

            DgwPagos.Columns[2].Name = "Lote_NoManzana";
            DgwPagos.Columns[2].HeaderText = "Manzana";
            DgwPagos.Columns[2].DataPropertyName = "Lote_NoManzana";
            DgwPagos.Columns[2].Width = 60;
            DgwPagos.Columns[2].HeaderCell.Style.BackColor = System.Drawing.Color.Orange;

            DgwPagos.Columns[3].Name = "Lote_NuLote";
            DgwPagos.Columns[3].HeaderText = "Lote";
            DgwPagos.Columns[3].DataPropertyName = "Lote_NuLote";
            DgwPagos.Columns[3].Width = 60;
            DgwPagos.Columns[3].HeaderCell.Style.BackColor = System.Drawing.Color.Orange;


            DgwPagos.Columns[4].Name = "SsMonto";
            DgwPagos.Columns[4].HeaderText = "Monto";
            DgwPagos.Columns[4].DataPropertyName = "SsMonto";
            DgwPagos.Columns[4].Width = 100;
            DgwPagos.Columns[4].HeaderCell.Style.BackColor = System.Drawing.Color.Orange;
            DgwPagos.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopRight;
            DgwPagos.Columns[4].DefaultCellStyle.Format = "0.00##";

            DgwPagos.Columns[5].Name = "Vendedor_NoNombreCompleto";
            DgwPagos.Columns[5].HeaderText = "Vendedor";
            DgwPagos.Columns[5].DataPropertyName = "Vendedor_NoNombreCompleto";
            DgwPagos.Columns[5].Width = 150;
            DgwPagos.Columns[5].HeaderCell.Style.BackColor = System.Drawing.Color.Orange;

            DgwPagos.Columns[6].Name = "NoEstReg";
            DgwPagos.Columns[6].HeaderText = "Estado";
            DgwPagos.Columns[6].DataPropertyName = "NoEstReg";
            DgwPagos.Columns[6].Width = 80;
            DgwPagos.Columns[6].HeaderCell.Style.BackColor = System.Drawing.Color.Orange;

            if (OptCredito.Checked == false)
            {
                DgwPagos.Columns[7].Name = "Pago_NoTipoPago2";
                DgwPagos.Columns[7].HeaderText = "Concepto";
                DgwPagos.Columns[7].DataPropertyName = "Pago_NoTipoPago2";
                DgwPagos.Columns[7].Width = 80;

                DgwPagos.Columns[8].Name = "Pago_NoBanco";
                DgwPagos.Columns[8].HeaderText = "Banco";
                DgwPagos.Columns[8].DataPropertyName = "Pago_NoBanco";
                DgwPagos.Columns[8].Width = 80;
                DgwPagos.Columns[8].HeaderCell.Style.BackColor = System.Drawing.Color.Aquamarine;


                DgwPagos.Columns[9].Name = "Pago_FeOperacion";
                DgwPagos.Columns[9].HeaderText = "Fecha";
                DgwPagos.Columns[9].DataPropertyName = "Pago_FeOperacion";
                DgwPagos.Columns[9].Width = 100;
                DgwPagos.Columns[9].HeaderCell.Style.BackColor = System.Drawing.Color.Aquamarine;

                DgwPagos.Columns[10].Name = "Pago_NuOperacion";
                DgwPagos.Columns[10].HeaderText = "# Operación";
                DgwPagos.Columns[10].DataPropertyName = "Pago_NuOperacion";
                DgwPagos.Columns[10].Width = 100;
                DgwPagos.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter;
                DgwPagos.Columns[10].HeaderCell.Style.BackColor = System.Drawing.Color.Aquamarine;

                DgwPagos.Columns[11].Name = "Pago_SsMonto";
                DgwPagos.Columns[11].HeaderText = "Monto";
                DgwPagos.Columns[11].DataPropertyName = "Pago_SsMonto";
                DgwPagos.Columns[11].Width = 100;
                DgwPagos.Columns[11].DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopRight;
                DgwPagos.Columns[11].DefaultCellStyle.Format = "0.00##";
                DgwPagos.Columns[11].HeaderCell.Style.BackColor = System.Drawing.Color.Aquamarine;

                DgwPagos.Columns[12].Name = "Pago_NuDocumento";
                DgwPagos.Columns[12].HeaderText = "Boleta Venta";
                DgwPagos.Columns[12].DataPropertyName = "Pago_NuDocumento";
                DgwPagos.Columns[12].Width = 80;

                DgwPagos.Columns[13].Name = "Pago_FeDocumento";
                DgwPagos.Columns[13].HeaderText = "Fecha Venta";
                DgwPagos.Columns[13].DataPropertyName = "Pago_FeDocumento";
                DgwPagos.Columns[13].Width = 80;

                DgwPagos.Columns[14].Name = "Pago_NuDocumentoCredito";
                DgwPagos.Columns[14].HeaderText = "Boleta Crédito";
                DgwPagos.Columns[14].DataPropertyName = "Pago_NuDocumentoCredito";
                DgwPagos.Columns[14].Width = 80;

                DgwPagos.Columns[15].Name = "Pago_FeDocumentoCredito";
                DgwPagos.Columns[15].HeaderText = "Fecha Crédito";
                DgwPagos.Columns[15].DataPropertyName = "Pago_FeDocumentoCredito";
                DgwPagos.Columns[15].Width = 80;

                DgwPagos.Columns[16].Name = "Pago_NoEstReg";
                DgwPagos.Columns[16].HeaderText = "Estado";
                DgwPagos.Columns[16].DataPropertyName = "Pago_NoEstReg";
                DgwPagos.Columns[16].Width = 80;

              
            }


            if (CreditoLst.Count > 0)
            {

                DgwPagos.DataSource = CreditoLst;
            }

            int? co = -100;
            System.Drawing.Color ccc = System.Drawing.Color.White;
            foreach (DataGridViewRow row in DgwPagos.Rows)
            {
                CreditoModel? Credito = row.DataBoundItem as CreditoModel;
                if (Credito == null) return;
                if (Credito.CoCredito != co)
                {
                    co = Credito.CoCredito;
                    if (ccc == System.Drawing.Color.White)
                    {
                        ccc = System.Drawing.Color.LightGray;
                    }
                    else
                    {
                        ccc = System.Drawing.Color.White;
                    }
                }

                row.DefaultCellStyle.BackColor = ccc;

                DataGridViewCellStyle cellStyle1 = new();
               
                //dd.Font = new Font(new FontFamily("Arial"),10, FontStyle.Bold);// { Style };
                cellStyle1.Font = new System.Drawing.Font(this.Font,FontStyle.Regular);// { Style };
            

                //row.Cells[0].Style = cellStyle1;
                cellStyle1.ForeColor = System.Drawing.Color.Blue;
                              
                if (Credito.CoEstReg > 1)
                {
                    cellStyle1.ForeColor = System.Drawing.Color.Red; 
                }
               
                row.Cells[6].Style = cellStyle1;

                if (OptCredito.Checked == false)
                {
                    DataGridViewCellStyle cellStyle2 = new();
                    cellStyle2.Font = new System.Drawing.Font(this.Font, FontStyle.Regular);// { Style };
                    cellStyle2.ForeColor = System.Drawing.Color.Blue;
                    if (Credito.Pago?.CoEstReg > 1)
                    {
                        cellStyle2.ForeColor = System.Drawing.Color.Red;
                    }

                    row.Cells[16].Style = cellStyle2;
                }

                 
            }
        }

        private void TxtNoInputSearch_TextChanged(object sender, EventArgs e)
        {

        }
        private void LoadManzana(int? coEtapa)
        {
            ManzanaBusiness manzanaBusiness = new();
            List<ManzanaModel> ManzanaLst = manzanaBusiness.GetAllActive(new ManzanaModel() { CoEtapa = coEtapa });
            ManzanaLst = ManzanaLst.OrderBy(x => x.NoManzana).ToList();
            ManzanaLst.Insert(0, new ManzanaModel() { NoManzana = null });
            CboManzana.DisplayMember = "NoManzana";
            CboManzana.ValueMember = "NoManzana";
            CboManzana.DataSource = ManzanaLst;
            CboManzana.Refresh();
        }
        private void CboEtapa_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadManzana(CboEtapa.SelectedValue.Text().Num());
        }
        private void LoadLote(int? coEtapa, string? noManzana)
        {
            LoteBusiness loteBusiness = new();
            List<LoteModel> LoteLst = loteBusiness.GetAllActive(new LoteModel() { CoProyecto = EnuCommon.PROYECTO_DEFAULT, CoEtapa = coEtapa, NoManzana = noManzana });
            LoteLst = LoteLst.OrderBy(x => x.NuLote).ToList();
            LoteLst.Insert(0, new LoteModel() { NuLote = null });
            CboLote.DisplayMember = "NuLote";
            CboLote.ValueMember = "CoLote";
            CboLote.DataSource = LoteLst;
            CboLote.Refresh();
        }
        private void CboManzana_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLote(CboEtapa.SelectedValue.Text().Num(), CboManzana.SelectedValue.Text());

        }

        private void BtnExporta_Click(object sender, EventArgs e)
        {
          

            List<CreditoModel>? CreditoLst = GetCriterio(2);
            if (OptCredito.Checked == true)
            {
                RptCreditos rpt = new();
                rpt.GetAll(CreditoLst);
            }
            else
            {
                PrtPagos rpt = new();
                rpt.ExportaDetaleXls(CreditoLst);
              
            }
            
        }

        private void DgwPagos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void BtnCreditoEdit_Click(object sender, EventArgs e)
        {
            if (DgwPagos.CurrentRow == null) return;
            CreditoModel? Credito = DgwPagos.CurrentRow.DataBoundItem as CreditoModel;
            if (Credito == null) return;

            FrmNuevoCredito frmNuevoCredito = new FrmNuevoCredito(Credito.CoCredito);
            frmNuevoCredito.StartPosition = FormStartPosition.CenterScreen;
            frmNuevoCredito.Show(this.MdiParent);

        }

        private void OptCredito_CheckedChanged(object sender, EventArgs e)
        {
            if (OptCredito.Checked == true)
            {
                DtpFeFinal.Visible = false;
                DtpFeInicial.Visible = false;
                LblFecha1.Visible = false;
                LblFecha2.Visible = false;
            }
            else
            {
                DtpFeFinal.Visible = true;
                DtpFeInicial.Visible = true;
                LblFecha1.Visible = true;
                LblFecha2.Visible = true;
            }
        }

        private void OptCreditoAndPago_CheckedChanged(object sender, EventArgs e)
        {
            if (OptCreditoAndPago.Checked == true)
            {
                DtpFeFinal.Visible = true;
                DtpFeInicial.Visible = true;
                LblFecha1.Visible = true;
                LblFecha2.Visible = true;
            }
            else
            {
                DtpFeFinal.Visible = false;
                DtpFeInicial.Visible = false;
                LblFecha1.Visible = false;
                LblFecha2.Visible = false;
            }
        }
    }
}

