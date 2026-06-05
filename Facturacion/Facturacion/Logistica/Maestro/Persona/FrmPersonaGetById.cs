using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.MaestroBusiness;
using Mozo.Model;
using Mozo.Model.Maestro;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Maestro.Persona
{
    public partial class FrmPersonaGetById : Form
    {
        PersonaModel? Model { get; set; }
        public event EventHandler? Refresh;

        //public TipoModel? Model { get; set; }
        //public event EventHandler? eRefresh;

        public event EventHandler? ePersonaDescendiente;
        public FrmPersonaGetById(PersonaModel? model)
        {
            InitializeComponent();
            Model = model;

            FeNacimiento.ShowCheckBox = true;
            FeNacimiento.Format = DateTimePickerFormat.Custom;
            FeNacimiento.CustomFormat = "dd/MM/yyyy";
            FeNacimiento.MaxDate = DateTime.Today;
        }

        private void GetById()
        {

            GrpContacto.Visible = false;
            LblTipoPersona.Visible = false;

            ControlLoad.CboTipoGeneral(CoTipoDocumento, EnuTipoGeneral.TipoDocumento_, null, true, true);
            ControlLoad.CboTipoGeneral(CoEstadoCivil, EnuTipoGeneral.EstadoCivil);

            List<TipoModel> SexoLst = new(){
                new TipoModel(){NoTipo ="Masculino", CoTipo = 1},
                new TipoModel(){NoTipo ="Femenino", CoTipo = 2},
            };

            CoSexo.DisplayMember = "NoTipo";
            CoSexo.ValueMember = "CoTipo";
            CoSexo.DataSource = SexoLst;
            CoSexo.Refresh();

            PersonaBusiness bLote = new();
            PersonaModel model = bLote.GetById(Model);

            if (model != null)
            {
                Model = model;
                CoTipoDocumento.SelectedValue = model.CoTipoDocumento;
                NuDocumento.Text = model.NuDocumento;
                NoPersona.Text = model.NoPersona;
                NoApellidoP.Text = model.NoApellidoP;
                NoApellidoM.Text = model.NoApellidoM;

                model.FeNacimiento.GetFecha(FeNacimiento);

                CoSexo.SelectedValue = model.CoSexo ?? 0;
                CoEstadoCivil.SelectedValue = model.CoEstadoCivil ?? 0;
                NoTipoDescendiente.Text = model.NoTipoDescendiente;

                NoDireccion.Text = model.NoDireccion;
                NoReferencia.Text = model.NoReferencia;

                ControlLoad.CboUbigeo(CoDepartamento, CoProvincia, CoDistrito, Model.CoDepartamento, model.CoProvincia, model.CoDistrito);

                // string caption = CoClasificacion == 1 ? "Teléfono movil:" : (CoClasificacion == 2 ? "Email eléctronico:" : "Teléfono fijo:");

                GetAllTelCor(EnuMaestro.TelCor.Clasificacion.TelefonoMovil, GrdTelefonoMovil);
                GetAllTelCor(EnuMaestro.TelCor.Clasificacion.TelefonoFijo, GrdTelefonoFijo);
                GetAllTelCor(EnuMaestro.TelCor.Clasificacion.CorreoElectronico, GrdCorreoElectronico);

                GetAllDescendiente();
                GetAllContrato();

            }
            else
            {
                LblTipoPersona.Visible = true;
                GrpContacto.Visible = true;
                ControlLoad.CboUbigeo(CoDepartamento, CoProvincia, CoDistrito);
            }

            if (Model.CoTipoDescendiente != null)
            {

                //TabPersona.TabPages.Remove(TabPersonaRol);
                TabPersona.TabPages.Remove(TabPersonaDescendiente);
                this.FormBorderStyle = FormBorderStyle.FixedToolWindow;

                TipoBusiness tipoBusiness = new();
                TipoModel item = tipoBusiness.GetById(new TipoModel() { CoEmpresa = Model.CoEmpresa, CoGrupo = EnuTipo.Maestro.PersonaDescendiente.CoGrupo, CoTipo = Model.CoTipoDescendiente });
                NoTipoDescendiente.Text = item.NoTipo;
            }
            GetAllTipoPersona();
        }




        //private int _lockColumnIndex = 1;
        //void listView1_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
        //{
        //    if (e.ColumnIndex == _lockColumnIndex)
        //    {
        //        //Keep the width not changed.
        //        e.NewWidth = this.LsvCoTipoPersona.Columns[e.ColumnIndex].Width;
        //        //Cancel the event.
        //        e.Cancel = true;
        //    }
        //}


        private void FrmPersonaGetById_Load(object sender, EventArgs e)
        {
            MenuPersonaDescendiente();
            GrdContratoConfig();
            GrdPersonaDescendienteConfig();
            GrdRolConfig();
            GetById();
        }

        private void BtnSale_Click(object sender, EventArgs e) => this.Hide2();

        private void BtnPersonaGraba_Click(object sender, EventArgs e)
        {
            PersonaDescendienteBusiness bPersonaDescendiente = new();
            PersonaBusiness bPersona = new();
            TipoPersonaBusiness bTipoPersona = new();
            TelCorBusiness bTelCor = new();


            Model.CoTipoDocumento = CoTipoDocumento.SelectedValue.Text().Num();
            Model.NuDocumento = NuDocumento.Text;
            Model.NoPersona = NoPersona.Text;
            Model.NoApellidoP = NoApellidoP.Text;
            Model.NoApellidoM = NoApellidoM.Text;


            Model.FeNacimiento = FeNacimiento.SetFecha();



            Model.CoSexo = CoSexo.SelectedValue.Text().Num();
            Model.CoEstadoCivil = CoEstadoCivil.SelectedValue.Text().Num();
            Model.NoDireccion = NoDireccion.Text;
            Model.NoReferencia = NoReferencia.Text;

            Model.NoTelefonoMovil = NoTelefonoMovil.Text;
            Model.NoTelefonoFijo = NoTelefonoFijo.Text;
            Model.NoCorreoElectronico = NoCorreoElectronico.Text;

            Model.CoUbigeo = CoDepartamento.SelectedValue.Text() + CoProvincia.SelectedValue.Text() + CoDistrito.SelectedValue.Text();

            PersonaModel PersonaRepeat = bPersona.GetRepeat(Model);
            if (PersonaRepeat != null)
            {
                "Número de documento de Identidad ya existe.".Answer();
                return;
            }


            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                if (Model.CoTipoPersona == null)
                {
                    "Falta ingresar el Tipo de Persona.".Answer();
                    return;
                }

                Model.CoPersona = bPersona.Insert(Model);

                bTipoPersona.InsertAndUpdate(new TipoPersonaModel()
                {
                    CoEmpresa = Model.CoEmpresa,
                    CoModulo = Model.CoModulo,
                    CoPersona = Model.CoPersona,
                    CoTipoPersona = Model.CoTipoPersona,
                    CoEstReg = 1

                });


                if (Model.NoTelefonoFijo.NoNulo())
                {
                    bTelCor.Insert(new TelCorModel()
                    {
                        CoEmpresa = Model.CoEmpresa,
                        //CoTelCor = c.CoTelCor,
                        CoOrigen = 2,
                        CoPersona = Model.CoPersona,
                        CoClasificacion = 3,
                        CoTipo = 1,
                        NoTelCor = Model.NoTelefonoFijo
                    });

                }

                if (Model.NoTelefonoMovil.NoNulo())
                {
                    bTelCor.Insert(new TelCorModel()
                    {
                        CoEmpresa = Model.CoEmpresa,
                        //CoTelCor = c.CoTelCor,
                        CoOrigen = 2,
                        CoPersona = Model.CoPersona,
                        CoClasificacion = 1,
                        CoTipo = 1,
                        NoTelCor = Model.NoTelefonoMovil,
                        CoUsuarioLogin = Model.CoUsuarioLogin,
                    });
                }

                if (Model.NoCorreoElectronico.NoNulo())
                {
                    bTelCor.Insert(new TelCorModel()
                    {
                        CoEmpresa = Model.CoEmpresa,
                        //CoTelCor = c.CoTelCor,
                        CoOrigen = 2,
                        CoPersona = Model.CoPersona,
                        CoClasificacion = 2,
                        CoTipo = 1,
                        NoTelCor = Model.NoCorreoElectronico,
                        CoUsuarioLogin = Model.CoUsuarioLogin,
                    });
                }


                if (Model.CoTipoDescendiente != null)
                {
                    //@CoEmpresa INT,
                    //@CoPersonaDescendiente  INT  ,
                    //@CoTipoDescendiente INT,
                    //@CoPersonaPadre INT  ,
                    //@CoPersonaHijo INT,
                    //@CoUsuCre INT
                    bPersonaDescendiente.Insert(new PersonaDescendienteModel()
                    {
                        CoEmpresa = Model.CoEmpresa,
                        CoTipoDescendiente = Model.CoTipoDescendiente,
                        CoPersonaPadre = Model.CoPersonaPadre,
                        CoPersonaHijo = Model.CoPersona
                    });
                }



            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bPersona.Update(Model);
            }

            this.Success("Se grabaron los cambios");


            if (Model.CoTipoDescendiente != null)
            {
                ePersonaDescendiente(Model, null);
            }
            else
            {
                Refresh(Model, null);
            }
            this.Hide2();
        }

        private void TabPersona_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Model.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                TabPersona.SelectedTab = TabPersonaDatoPrinccipal;
            }

        }
        private void BtnTipoPersonaSale_Click(object sender, EventArgs e) => this.Hide2();



        private void BtnPersonaDescendienteSale_Click(object sender, EventArgs e) => this.Hide2();

        private void BtnPersonaTrabajoSale_Click(object sender, EventArgs e) => this.Hide2();

        private void BtnTelCorSale_Click(object sender, EventArgs e) => this.Hide2();




    }
}
