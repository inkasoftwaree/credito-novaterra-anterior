using Logistica.Helper;
using Logistica.Maestro.TelCor;

using Mozo.Comun.Helper.Enu;
using Mozo.Control;
using Mozo.MaestroBusiness;
using Mozo.Model;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Maestro.Persona
{
    partial class FrmPersonaGetById
    {
        public void RefreshContacto(object? sender, EventArgs e)
        {
            //    // string caption = CoClasificacion == 1 ? "Teléfono movil:" : (CoClasificacion == 2 ? "Email eléctronico:" : "Teléfono fijo:");
            TelCorModel? model = sender as TelCorModel;
            MzGrid? dv = null;

            if (model.CoClasificacion == EnuMaestro.TelCor.Clasificacion.TelefonoMovil)
            {
                dv = GrdTelefonoMovil;

            }
            else if (model.CoClasificacion == EnuMaestro.TelCor.Clasificacion.CorreoElectronico)
            {
                dv = GrdCorreoElectronico;
            }
            else if (model.CoClasificacion == EnuMaestro.TelCor.Clasificacion.TelefonoFijo)
            {
                dv = GrdTelefonoFijo;
            }


            GetAllTelCor(model.CoClasificacion, dv);
        }

        private void GetAllTelCor(int? CoClasificacion, MzGrid dv)
        {
            string caption = CoClasificacion == 1 ? "Teléfono movil" : (CoClasificacion == 2 ? "Email eléctronico" : "Teléfono fijo");

            SettingDvModel st = new();
            TelCorModel TelCor = new()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoPersona = Model.CoPersona,
                CoOrigen = EnuMaestro.TelCor.Origen.Persona,
                CoClasificacion = CoClasificacion
            };

            st.ButtonLst = new List<Button>();
            st.ShowSearch = false;

            Button BtnNuevo = new Button();
            BtnNuevo.Click += BtnTelCorNuevo_Click;
            BtnNuevo.Text = "Nuevo";
            BtnNuevo.Tag = TelCor;
            st.ButtonLst.Add(BtnNuevo);

            st.HeaderLst = new List<HeaderModel> {
                new HeaderModel() { Title="Tipo", Name= "NoTipo", Col=1 },
                new HeaderModel() { Title="Contacto", Name= "NoTelCor", Col=2},
                new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click= TelCorDelete_Click},
                new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click= TelCor_Edit_Click}

            };

            dv.Titulo = "Listado de " + caption;
            dv.Config(st);


            TelCorBusiness bTelCor = new();
            IEnumerable<TelCorModel> lst = bTelCor.GetAll(TelCor).ToList();
            dv.Bind(lst);
        }

        public void TelCor_Edit_Click(object sender, EventArgs e)
        {
            TelCorModel? model = sender as TelCorModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;


            FrmTelCorGetById frm = new(model);
            frm.Refresh += new EventHandler(RefreshContacto);
            Formu.Show(frm, this.MdiParent);
        }
        public void TelCorDelete_Click(object sender, EventArgs e)
        {
            TelCorModel? model = sender as TelCorModel;
            TelCorBusiness bTelCor = new();
            bTelCor.Delete(model);

            MzGrid dv = model.CoClasificacion == 1 ? GrdTelefonoMovil : (model.CoClasificacion == 2 ? GrdCorreoElectronico : GrdTelefonoFijo);
            this.Info("Se elimino el registro.");
            GetAllTelCor(model.CoClasificacion, dv);
        }


        public void BtnTelCorNuevo_Click(object? sender, EventArgs e)
        {
            //TelCorModel? model = new();
            Button? obj = sender as Button;
            TelCorModel model = (TelCorModel)obj.Tag;

            //if (model.Name == "GrdTelefonoMovil")
            //{
            //    model.CoClasificacion = EnuMaestro.TelCor.Clasificacion.TelefonoMovil;
            //}
            //else if (model.Name == "GrdTelefonoFijo")
            //{
            //    model.CoClasificacion = EnuMaestro.TelCor.Clasificacion.TelefonoFijo;
            //}
            //else if (obj.Name == "GrdCorreoElectronico")
            //{
            //    model.CoClasificacion = EnuMaestro.TelCor.Clasificacion.CorreoElectronico;
            //}


            model.CoEmpresa = Model.CoEmpresa;
            model.CoPersona = Model.CoPersona;
            model.CoOrigen = EnuMaestro.TelCor.Origen.Persona;
            model.CoClasificacion = model.CoClasificacion;
            model.CoTelCor = null;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmTelCorGetById frm = new(model);
            frm.Refresh += new EventHandler(RefreshContacto);
            Formu.Show(frm, this.MdiParent);
        }



    }
}
