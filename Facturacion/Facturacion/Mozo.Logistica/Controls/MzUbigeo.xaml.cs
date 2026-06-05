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
using System.Windows.Navigation;
using System.Windows.Shapes;

using Mozo.Comun.Helper.Global;
using Mozo.MaestroBusiness;
using Mozo.Model;

namespace Mozo.Logistica.Controls
{
    /// <summary>
    /// Lógica de interacción para MzUbigeo.xaml
    /// </summary>
    public partial class MzUbigeo : UserControl
    {
        public MzUbigeo()
        {
            InitializeComponent();
        }

        public void CboUbigeo(
            string? coDepartamento = null,
            string? coProvincia = null,
            string? coDistrito = null)
        {

            UbigeoModel SelectDepatamento = new() { NoDepartamento = ".:Seleccionar:.", CoDepartamento = "00" };
            UbigeoModel SelectProvincia = new() { NoProvincia = ".:Seleccionar:.", CoProvincia = "00" };
            UbigeoModel SelectDistrito = new() { NoDistrito = ".:Seleccionar:.", CoDistrito = "00" };
            List<UbigeoModel> lstDepartamento = new();
            List<UbigeoModel> lstProvincia = new();
            List<UbigeoModel> lstDistrito = new();

            UbigeoBusiness bUbigeo = new();
            lstDepartamento = bUbigeo.GetAllDepartamento(new UbigeoModel()).ToList();
            lstDepartamento = lstDepartamento.OrderBy(x => x.CoDepartamento).ToList();
            lstDepartamento.Insert(0, SelectDepatamento);


            CoDepartamento.DisplayMemberPath = "NoDepartamento";
            CoDepartamento.SelectedValuePath = "CoDepartamento";
            CoDepartamento.ItemsSource = lstDepartamento;
            if (coDepartamento != null)
            {
                CoDepartamento.SelectedValue = coDepartamento;
            }
            //cboDepartamento.Refresh();

            CoDepartamento.SelectionChanged -= CoDepartamento_SelectedIndexChanged;
            CoDepartamento.SelectionChanged += CoDepartamento_SelectedIndexChanged;

            if (CoProvincia != null)
            {
                lstProvincia = bUbigeo.GetAllProvincia(new UbigeoModel() { CoDepartamento = coDepartamento }).ToList();
                lstProvincia = lstProvincia.OrderBy(x => x.CoProvincia).ToList();
                lstProvincia.Insert(0, SelectProvincia);
            }
            else
            {
                lstProvincia.Insert(0, SelectProvincia);
            }

            CoProvincia.DisplayMemberPath = "NoProvincia";
            CoProvincia.SelectedValuePath = "CoProvincia";
            CoProvincia.ItemsSource = lstProvincia;
            if (coProvincia != null) CoProvincia.SelectedValue = coProvincia;

            //cboProvincia.Refresh();


            if (CoDistrito != null)
            {
                lstDistrito = bUbigeo.GetAllDistrito(new UbigeoModel() { CoDepartamento = coDepartamento, CoProvincia = coProvincia }).ToList();
                lstDistrito = lstDistrito.OrderBy(x => x.CoDistrito).ToList();
                lstDistrito.Insert(0, SelectDistrito);
            }
            else
            {
                lstDistrito.Insert(0, SelectDistrito);
            }
            CoDistrito.DisplayMemberPath = "NoDistrito";
            CoDistrito.SelectedValuePath = "CoDistrito";
            CoDistrito.ItemsSource = lstDistrito;
            if (coDistrito != null) CoDistrito.SelectedValue = CoDistrito;
            //cboDistrito.Refresh();

            CoProvincia.SelectionChanged -= CoProvincia_SelectedIndexChanged;
            CoProvincia.SelectionChanged += CoProvincia_SelectedIndexChanged;

        }

        private void CoDepartamento_SelectedIndexChanged(object sender, SelectionChangedEventArgs e)
        {
            UbigeoModel SelectProvincia = new() { NoProvincia = ".:Seleccionar:.", CoProvincia = "00" };
            UbigeoBusiness bUbigeo = new();
            List<UbigeoModel> lst = bUbigeo.GetAllProvincia(new UbigeoModel() { CoDepartamento = CoDepartamento.SelectedValue.Text() }).ToList();
            lst = lst.OrderBy(x => x.CoProvincia).ToList();
            lst.Insert(0, SelectProvincia);

            CoProvincia.DisplayMemberPath = "NoProvincia";
            CoProvincia.SelectedValuePath = "CoProvincia";
            CoProvincia.ItemsSource = lst;
            //CoProvincia.Refresh();

        }


        private void CoProvincia_SelectedIndexChanged(object sender, SelectionChangedEventArgs e)
        {
            UbigeoModel SelectDistrito = new() { NoDistrito = ".:Seleccionar:.", CoDistrito = "00" };
            UbigeoBusiness bUbigeo = new();
            List<UbigeoModel> lst = bUbigeo.GetAllDistrito(new UbigeoModel() { CoDepartamento = CoDepartamento.SelectedValue.Text(), CoProvincia = CoProvincia.SelectedValue.Text() }).ToList();
            lst = lst.OrderBy(x => x.CoDistrito).ToList();
            lst.Insert(0, SelectDistrito);

            CoDistrito.DisplayMemberPath = "NoDistrito";
            CoDistrito.SelectedValuePath = "CoDistrito";
            CoDistrito.ItemsSource = lst;
            //CoDistrito.Refresh();
        }



    }
}
