namespace Logistica.Helper
{
    public static class Numeric
    {
        //private void SsDescuento_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    Numeric.ValidateDecimal(sender, e);
        //}

        public static void ValidateDecimal(object? sender, KeyPressEventArgs? e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        public static void ValidateNumeric(object? sender, KeyPressEventArgs? e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

            //if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            //{
            //    e.Handled = true;
            //}
        }
    }
}
