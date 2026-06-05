using System.Windows;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using Mozo.Model.Seguridad;
using System;
using Mozo.SeguridadBusiness;

namespace Logistica.Helper
{
    public static class SeguridadControl
    {

        public static void PopulateEmpresaModulo(ComboBox? CoModulo)
        {
            EmpresaModuloBusiness bEmpresaModulo = new();
            List<EmpresaModuloModel> lst = bEmpresaModulo.GetAllActivo(new EmpresaModuloModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa }).ToList();
            lst.Insert(0, new EmpresaModuloModel() { NoModulo = ".:Todos:." });
            CoModulo.DisplayMemberPath = "NoModulo";
            CoModulo.SelectedValuePath = "CoModulo";
            CoModulo.ItemsSource = lst;
            //CoModulo.Refresh();
        }
        
    }
}
