using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

using DocumentFormat.OpenXml.Office2016.Excel;

using Logistica.Credito.Proyecto;

using Mozo.Comun.Helper.Global;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica
{
    public partial class BaseForm2 : Form
    {
        public BaseForm2()
        {
            InitializeComponent();
            TitleLabel.Visible = DialogStyle = true;
            ControlBox = NoControlButtons = true;
        }

        public void GetFecha(this string? Fe, DateTimePicker? Dtp)
        {
            if (Fe.NoNulo())
            {
                DateTime Fe2 = DateTime.Now;
                if (Fe.Length == 8)
                {
                    int year = Fe.Substring(0, 4).Num() ?? 0;
                    int month = Fe.Substring(4, 2).Num() ?? 0;
                    int day = Fe.Substring(6, 2).Num() ?? 0;

                    Fe2 = new DateTime(year, month, day);
                }
                Dtp.Value = Fe2;
                if (Dtp.ShowCheckBox == true)
                {
                    Dtp.Checked = true;
                }
            }
        }
        public string? SetFecha(this DateTimePicker? Dtp)
        {
            string? Fe = null;
            if (Dtp.ShowCheckBox == true)
            {
                if (Dtp.Checked == true)
                {
                    Fe = Dtp.Value.ToString("yyyyMMdd");
                }
                else
                {
                    Fe = null;
                }
            }
            else
            {
                Fe = Dtp.Value.ToString("yyyyMMdd");
            }
            return Fe;
        }




        public bool IsModelValid(object? obj)
        {
            bool isValid = true;
            //Contact contact = new Contact { FirstName = "Armin", LastName = "Zia", Birthday = new DateTime(1988, 04, 20) };

            ValidationContext context = new ValidationContext(obj, null, null);
            IList<ValidationResult> errors = new List<ValidationResult>();

            if (!Validator.TryValidateObject(obj, context, errors, true))
            {
                foreach (ValidationResult result in errors)
                {
                    MessageBox.Show(result.ErrorMessage, "Datos faltantes", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false;
                }
            }

            return isValid;
        }

        public void Show2(Form frm, Form FrmParent)
        {
            bool isOpen = false;

            foreach (Form f in Application.OpenForms)
            {
                if (f.Name == frm.Name)
                {
                    isOpen = true;
                    f.Focus();
                    break;
                }
            }

            if (!isOpen)
            {
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = FrmParent;
                frm.WindowState = FormWindowState.Normal;
                frm.Show();
            }


        }

    
        //public static bool IsValidForm(Control? root)
        //{
        //    bool isValid = true;
        //    /// get all of the controls in the form's hierarchy in an IEnumerable<>
        //    foreach (Control? ctr in GetControlHierarchy(root))
        //    {
        //        if (ctr.Tag.NoNulo())
        //        {
        //            if (ctr is TextBox)
        //            {
        //                if (ctr.Text.EsNulo())
        //                {
        //                    MessageBox.Show(ctr.Tag.Text(), "Datos faltantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                    return false;
        //                }
        //            }
        //            else if (ctr is ComboBox)
        //            {
        //                ComboBox cbo = (ComboBox)ctr;
        //                if (cbo.SelectedValue == null)
        //                {
        //                    MessageBox.Show(ctr.Tag.Text(), "Datos faltantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                    return false;
        //                }
        //            }
        //        }
        //    }
        //    return isValid;
        //}
        //private static IEnumerable<Control> GetControlHierarchy(Control? root)
        //{
        //    Queue<Control> queue = new Queue<Control>();
        //    queue.Enqueue(root);
        //    do
        //    {
        //        Control? control = queue.Dequeue();
        //        yield return control;

        //        foreach (var child in control.Controls.OfType<Control>())
        //            queue.Enqueue(child);

        //    } while (queue.Count > 0);

        //}

        //public static bool IsValidForm(Form t)
        //{
        //    bool isValid = true;
        //    foreach (Control ctr in t.Controls)
        //    {
        //        if (ctr is GroupBox)
        //        {
        //            isValid= IsValidForm(ctr.Controls);
        //            if (!isValid) { return false; }
        //        }
        //        else if (ctr is Panel)
        //        {
        //            isValid = IsValidForm(ctr.Controls);
        //            if (!isValid) { return false; }
        //        }
        //        else
        //        {

        //            isValid = IsValidForm(ctr);
        //            if (!isValid) { return false; }
        //        }
        //    }

        //    return isValid;
        //}
        //private static bool IsValidForm(Control.ControlCollection t)
        //{
        //    bool isValid = true;
        //    foreach (Control ctr in t)
        //    {
        //        isValid = IsValidForm(ctr);
        //        if (!isValid) {return false;}
        //    }
        //    return isValid;
        //}

        //private static bool IsValidForm(Control ctr)
        //{
        //    if (ctr.Tag.NoNulo())
        //    {
        //        if (ctr is TextBox)
        //        {
        //            if (ctr.Text.EsNulo())
        //            {
        //                MessageBox.Show(ctr.Tag.Text(), "Datos faltantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                return false;
        //            }
        //        }
        //        else if (ctr is ComboBox)
        //        {
        //            ComboBox cbo = (ComboBox)ctr;
        //            if (cbo.SelectedValue == null)
        //            {
        //                MessageBox.Show(ctr.Tag.Text(), "Datos faltantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                return false;
        //            }
        //        }
        //    }
        //    return true;
        //}


    }
}
