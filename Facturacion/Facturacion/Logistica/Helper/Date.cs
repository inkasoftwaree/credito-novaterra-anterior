using Mozo.Comun.Helper.Global;

namespace Logistica.Helper
{
    public static class Date
    {

        public static void GetFecha(this string? Fe, DateTimePicker? Dtp)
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
            else
            {
                if (Dtp.ShowCheckBox == true)
                {
                    Dtp.Checked = false;
                }
            }
        }

        public static string? SetFecha(this DateTimePicker? Dtp)
        {
            string? Fe = null;
            if (Dtp?.ShowCheckBox == true)
            {
                if (Dtp.Checked == true)
                {
                    Fe = Dtp.Value.ToString("yyyy-MM-dd");
                }
                else
                {
                    Fe = null;
                }
            }
            else
            {
                Fe = Dtp.Value.ToString("yyyy-MM-dd");
            }
            return Fe;
        }




    }
}
