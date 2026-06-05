using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
namespace Mozo.Logistica.Controls;
public partial class MzTextBox : UserControl
{
    public MzTextBox()
    {
        InitializeComponent();
        this.DataContext = this;

    }

    public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(object), typeof(MzTextBox));

    public string Text
    {
        get
        {
            return this.txtLimitedInput.Text;
            //return (string)GetValue(SelectedValueProperty);            
        }
        set
        {
            this.txtLimitedInput.Text = value;

            //SetValue(SelectedValueProperty, value)
        }
    }
    public string? Title { get; set; }

    public int MaxLength { get; set; }

    public int W { get; set; } = 120;

    //private int? w=120;
    //public  double? W { get {                
    //        return this.MaxWidth;
    //    }  }

    public bool? IsNumeric
    {
        set
        {
            txtLimitedInput.PreviewTextInput += Numeric_PreviewTextInput;
            DataObject.AddPastingHandler(txtLimitedInput, OnPaste);
            txtLimitedInput.TextAlignment = TextAlignment.Right;
            txtLimitedInput.MaxLength = 22;
            txtLimitedInput.TextWrapping = TextWrapping.NoWrap;
            txtLimitedInput.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
            LblLength.Visibility = Visibility.Hidden;
        }
    }
    private void OnPaste(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetDataPresent(typeof(String)))
        {
            string originalText = ((TextBox)sender).Text;
            string text = (string)e.DataObject.GetData(typeof(String));
            if (!IsTextAllowed(text, originalText))
            {
                e.CancelCommand();
            }
        }
        else
        {
            e.CancelCommand();
        }
    }
    public bool? IsDecimal
    {
        set
        {
            txtLimitedInput.PreviewTextInput += Decimal_PreviewTextInput;
            DataObject.AddPastingHandler(txtLimitedInput, OnPaste);
            txtLimitedInput.TextAlignment = TextAlignment.Right;
            txtLimitedInput.MaxLength = 22;
            txtLimitedInput.TextWrapping = TextWrapping.NoWrap;
            txtLimitedInput.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
            LblLength.Visibility = Visibility.Hidden;
        }
    }

    private static readonly Regex _regexDecimal = new Regex("[^0-9.]+"); //regex that matches disallowed text
    private static readonly Regex _regexNumeric = new Regex("[^0-9]+"); //regex that matches disallowed text
    private static bool IsTextAllowed(string text, string originalText, bool flDecimal = true)
    {
        bool r = flDecimal ? !_regexDecimal.IsMatch(text) : !_regexNumeric.IsMatch(text);
        if (r && flDecimal)
        {
            if (text == ".")
            {
                char ch = '.';
                int freq = originalText.Count(f => (f == ch));
                if (freq >= 1)
                {
                    r = false;
                }
            }
        }
        else
        {

        }
        return r;
    }
    private void Numeric_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        string originalText = ((TextBox)sender).Text;
        e.Handled = !IsTextAllowed(e.Text, originalText, false);
    }

    private void Decimal_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        string originalText = ((TextBox)sender).Text;
        e.Handled = !IsTextAllowed(e.Text, originalText);
    }

}

//public class MzTextBoxValidationRule : ValidationRule
//{
//    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
//    {
//        string text = value.ToString();
//        // Reject nonexistent files:
//        if (text == null)
//            return new ValidationResult(false, "Ingrese texto.");
//        // Reject files that don’t end in .jpg:
//        //if (!filename.EndsWith(“.jpg”, StringComparison.InvariantCultureIgnoreCase))
//        //    return new ValidationResult(false, “Value is not a.jpg file.”);
//        //// The input passes the test!
//        return new ValidationResult(true, null);
//    }
//}