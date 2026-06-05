using System.ComponentModel.DataAnnotations;
namespace Logistica.Helper
{
    public static class Formu
    {
        //public static void Show3(this Form frm, Form FrmParent)
        public static void Show(Form? frm, Form? FrmParent)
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
                //Form frm = Application.OpenForms[nameForm];

                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.MdiParent = FrmParent;
                frm.WindowState = FormWindowState.Normal;
                frm.Show();
            }


        }

        public static bool IsModelValid(object? obj)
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



    }


}
