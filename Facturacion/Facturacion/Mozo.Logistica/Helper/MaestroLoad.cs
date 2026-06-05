using System.Windows;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.MaestroBusiness;
using Mozo.Model;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
using System;
using static Mozo.Comun.Helper.Enu.EnuSeguridad;

namespace Logistica.Helper
{
    public static class MaestroLoad
    {
        public static void SelVal(this ComboBox cbo, object? value)
        {
            if (value != null)
            {
                cbo.SelectedValue = value;
            }
            else {
                cbo.SelectedIndex = 0;
            }
        }
       

        public static void showError(this string text) => MessageBox.Show(text, "¡Error!", MessageBoxButton.OK, MessageBoxImage.Error);
        public static MessageBoxResult showInformation(this string text, MessageBoxButton btn = MessageBoxButton.OK)
        {
            return MessageBox.Show(text, "Información", btn, MessageBoxImage.Information);
        }
        public static void showWarning(this string text) => MessageBox.Show(text, "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
        public static void showExclamation(this string text) => MessageBox.Show(text, "Exclamación", MessageBoxButton.OK, MessageBoxImage.Exclamation);
        public static void showQuestion(this string text) => MessageBox.Show(text, "¡Pregunta?", MessageBoxButton.OK, MessageBoxImage.Question);
        public static void shoStop(this string text) => MessageBox.Show(text, "Detener", MessageBoxButton.OK, MessageBoxImage.Stop);

        //private static ToolTip toolTip1 = new();
        //private static void CboTipoGeneral_DropDownClosed(object sender, EventArgs e)
        //{
        //    ComboBox comboBox1 = (ComboBox)sender;
        //    toolTip1.Hide(comboBox1);
        //}
        //private static void CboTipoGeneral_DrawItem(object sender, DrawItemEventArgs e)
        //{
        //    ComboBox comboBox1 = (ComboBox)sender;
        //    if (e.Index < 0) { return; }
        //    //string text = comboBox1.GetItemText(comboBox1.Items[e.Index]);
        //    TipoGeneralModel? model = comboBox1.Items[e.Index] as TipoGeneralModel;
        //    e.DrawBackground();
        //    using (SolidBrush br = new SolidBrush(e.ForeColor))
        //    { e.Graphics.DrawString(model.NoSigla, e.Font, br, e.Bounds); }
        //    if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
        //    { toolTip1.Show(model.NoTipo, comboBox1, e.Bounds.Right, e.Bounds.Bottom); }
        //    e.DrawFocusRectangle();
        //}


        //private static void CboTipo_DropDownClosed(object sender, EventArgs e)
        //{
        //    ComboBox comboBox1 = (ComboBox)sender;
        //    toolTip1.Hide(comboBox1);
        //}

        //private static void CboTipo_DrawItem(object sender, DrawItemEventArgs e)
        //{
        //    ComboBox comboBox1 = (ComboBox)sender;
        //    if (e.Index < 0) { return; }
        //    //string text = comboBox1.GetItemText(comboBox1.Items[e.Index]);
        //    TipoModel? model = comboBox1.Items[e.Index] as TipoModel;
        //    e.DrawBackground();
        //    using (SolidBrush br = new SolidBrush(e.ForeColor))
        //    { e.Graphics.DrawString(model.NoSigla, e.Font, br, e.Bounds); }
        //    if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
        //    { toolTip1.Show(model.NoTipo, comboBox1, e.Bounds.Right, e.Bounds.Bottom); }
        //    e.DrawFocusRectangle();
        //}

        //public static List<TipoGeneralModel> GetAllTipoGeneral(int coGrupo)
        //{
        //    TipoGeneralBusiness tipoBusiness = new();
        //    List<TipoGeneralModel> lst = tipoBusiness.GetAllActivo(new TipoGeneralModel() { CoGrupo = coGrupo }).ToList();
        //    lst = lst.OrderBy(x => x.NuOrden).ToList();
        //    return lst;
        //}

        public static void CboTipoGeneral(ComboBox? cbo, int coGrupo, string? txMessage = null, bool flDefault = true, bool flSigla = false, int[] arrDelete = null)
        {
            TipoGeneralBusiness tipoBusiness = new();
            List<TipoGeneralModel> lst = tipoBusiness.GetAllActivo(new TipoGeneralModel() { CoGrupo = coGrupo }).ToList();

            if (arrDelete != null)
            {
                foreach (int i in arrDelete)
                {
                    lst.RemoveAll(x => x.CoTipo == i);
                }
            }

            lst = lst.OrderBy(x => x.NuOrden).ToList();
            if (txMessage.NoNulo())
            {
                TipoGeneralModel itemSelect = new() { NoTipo = txMessage };
                lst.Insert(0, itemSelect);
                //lst.Insert(0, new TipoGeneralModel() { NoTipo = txMessage });
            }
            TipoGeneralModel? Default = null;
            if (flDefault)
            {
                Default = lst.FirstOrDefault(x => x.FlDefault == 1);
            }
            if (flSigla == false)
            {
                cbo.DisplayMemberPath = "NoTipo";
            }
            else
            {
                cbo.DisplayMemberPath = "NoSigla";

                //cbo.DrawMode = DrawMode.OwnerDrawFixed;
                //cbo.DrawItem += CboTipoGeneral_DrawItem;
                //cbo.DropDownClosed += CboTipoGeneral_DropDownClosed;
            }
          //  DisplayMemberPath = "UserName"
          //SelectedValuePath = "UserCode"
            cbo.SelectedValuePath = "CoTipo";            
            cbo.ItemsSource = lst;
            if (Default != null && flDefault == true)
            {
                cbo.SelectedValue = Default.CoTipo;
            }
            //cbo.Refresh();
        }

        public static void CboTipo(ComboBox cbo, TipoSeleccionModel TipoSeleccion, string? txMessage = null, bool flDefault = true, bool flSigla = false)
        {
            TipoSeleccion.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            TipoBusiness loteBusiness = new();
            List<TipoModel> lst = loteBusiness.GetAllActivo(new TipoModel(TipoSeleccion)).ToList();
            lst = lst.OrderBy(x => x.NuOrden).ToList();
            if (txMessage.NoNulo())
            {
                lst.Insert(0, new TipoModel() { NoTipo = txMessage });
                //lst.Insert(0, new TipoModel() { NoTipo = txMessage });
            }
            //  DisplayMemberPath = "UserName"
            //SelectedValuePath = "UserCode"

            //cbo.SelectedValuePath = "CoTipo";
            //cbo.ItemsSource = lst;


            //cbo.ItemsSource = null;
           
            TipoModel Default = null;
            if (flDefault)
            {
                Default = lst.FirstOrDefault(x => x.FlDefault == 1);
            }
            if (flSigla == false)
            {
                cbo.DisplayMemberPath = "NoTipo";
            }
            else
            {
                cbo.DisplayMemberPath = "NoSigla";

                //cbo.DrawMode = DrawMode.OwnerDrawFixed;
                //cbo.DrawItem += CboTipo_DrawItem;
                //cbo.DropDownClosed += CboTipo_DropDownClosed;
            }
            cbo.SelectedValuePath = "CoTipo";
            cbo.ItemsSource = lst;
            if (Default != null && flDefault == true)
            {
                cbo.SelectedValue = Default.CoTipo;
            }
            //cbo.Refresh();
        }


        //public static void Nulo(this DataGridViewImageCell button)
        //{
        //    button.Value = Properties.Resources.Nulo;
        //    button.Tag = "EventNull";
        //}

        //public static void Blank(this DataGridViewImageCell button)
        //{
        //    button.Value = EmptyImage();
        //    button.Tag = "EventNull";
        //}
        //private static Image EmptyImage()
        //{
        //    try
        //    {
        //        Bitmap EmptyPic = new Bitmap(1, 1);
        //        EmptyPic.SetPixel(0, 0, System.Drawing.Color.Transparent);
        //        return EmptyPic;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}


        public static void PopulateGrupoByModulo(ComboBox cbo, int? coModulo)
        {
            TipoBusiness bTipo = new();
            List<TipoModel> lst = bTipo.GetAllGrupo(new TipoModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoModulo = coModulo }).ToList();
            lst.Insert(0, new TipoModel() { NoTipo = ".:Todos:." });
            cbo.DisplayMemberPath = "NoTipo";
            cbo.SelectedValuePath = "CoTipo";
            cbo.ItemsSource = lst;
            //CoGrupo.Refresh();
        }

    }
}
