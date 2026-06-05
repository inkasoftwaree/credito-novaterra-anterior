using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;

namespace Mozo.Logistica.Maestro.Tipo
{
    /// <summary>
    /// Interaction logic for FrmTipoIndex.xaml
    /// </summary>
    public partial class FrmTipoIndex : Window
    {
        public FrmTipoIndex()
        {
            InitializeComponent();
        }

        private void CoModulo_SelectionChanged(object? sender, EventArgs e)
        {
           MaestroLoad.PopulateGrupoByModulo(CoGrupo.Get, CoModulo.SelectedValue.Text().Num());           
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            MaestroLoad.CboTipoGeneral(CoEstReg.Get, EnuTipoGeneral.EstadoRegistro_, ".:Todos:.", false);
            SeguridadControl.PopulateEmpresaModulo(CoModulo.Get);
            CoModulo.SelectionChanged += CoModulo_SelectionChanged;

           // CoModulo.SelectedValue = "";
        }

        private void GetAll()
        {
            if (CoGrupo.SelectedValue == null) { "Seleccione Grupo".showInformation(); return; }

            TipoBusiness bTipo = new();

            //MzGrid.SettingDvModel<TipoModel> st = new();
            //st.Botones.BtnEdit = true;
            //st.Botones.BtnEstReg = true;
            //st.Pagging = true;

            //st.ButtonLst = new List<Button>();

            //Button BtnNuevo = new Button();
            //BtnNuevo.Click += Tipo_Nuevo_Click;
            //BtnNuevo.Text = "Nuevo";
            //st.ButtonLst.Add(BtnNuevo);

         IEnumerable<TipoModel> lst = bTipo.GetAll(new TipoModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential.CoEmpresa,
                    CoGrupo = CoGrupo.SelectedValue.Text().Num(),
                    NoInputSearch = NoInputSearch.Text,
                    CoEstReg = CoEstReg.SelectedValue.Text().Num(),
                    FlGeneral = FlGeneral.IsChecked == true ? 1 : null
                }
            }).ToList();

          

            //st.HeaderLst = new List<MzGrid.HeaderModel> {
            //    new MzGrid.HeaderModel() { Title="Orden", Name= "NuOrden",TypeData = MzGridTypeData.Number,Col=1 },
            //    new MzGrid.HeaderModel() { Title="Nombre", Name= "NoTipo", Col=2  } ,
            //    new MzGrid.HeaderModel() { Title="Sigla", Name= "NoSigla", Col=1  },
            //    new MzGrid.HeaderModel() { Title="Valor", Name= "NoValor", Col=1  },
            //      new MzGrid.HeaderModel() { Title="Default", Name= "FlDefault", TypeControl = MzGridTypeControl.CheckBoxRow },
            //       new MzGrid.HeaderModel() {Name = "Delete",  TypeControl = MzGrid.MzGridTypeControl.DeleteButton }
            //};

            //GrdTipo.Titulo = "Listado de Tipos";

            //GrdTipo.Delete_Click -= new EventHandler(TipoDelete_Click);
            //GrdTipo.Delete_Click += new EventHandler(TipoDelete_Click);


            //GrdTipo.Checked_Changed -= new EventHandler(Tipo_Checked_Changed);
            //GrdTipo.Checked_Changed += new EventHandler(Tipo_Checked_Changed);

            //GrdTipo.EstReg_Click -= new EventHandler(Tipo_EstReg_Click);
            //GrdTipo.EstReg_Click += new EventHandler(Tipo_EstReg_Click);

            //GrdTipo.Edit_Click -= new EventHandler(Tipo_Edit_Click);
            //GrdTipo.Edit_Click += new EventHandler(Tipo_Edit_Click);

            //GrdTipo.Bind(st);
            GrdTipo.ItemsSource = lst;
        }

        private void BtnTipoBusca_Click(object sender, RoutedEventArgs e)
        {
            GetAll();
        }
    }
}
