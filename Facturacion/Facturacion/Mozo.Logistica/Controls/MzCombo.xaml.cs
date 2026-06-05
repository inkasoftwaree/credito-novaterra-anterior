using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using iText.StyledXmlParser.Css.Util;

namespace Mozo.Logistica.Controls
{
    public partial class MzCombo : UserControl
    {
        public MzCombo()
        {
            InitializeComponent();
            this.DataContext = this;

        }


        //        public static readonly DependencyProperty SetTextProperty =
        //DependencyProperty.Register("SetText", typeof(string), typeof(MzCombo),
        //new PropertyMetadata("", new PropertyChangedCallback(OnSetTextChanged)));
        //        public string SetText
        //        {
        //            get { return (string)GetValue(SetTextProperty); }
        //            set { SetValue(SetTextProperty, value); }
        //        }
        //        private static void OnSetTextChanged(DependencyObject d,
        //       DependencyPropertyChangedEventArgs e)
        //        {
        //            //UserControl1 UserControl1Control = d as UserControl1;
        //            //UserControl1Control.OnSetTextChanged(e);
        //        }
        //        private void OnSetTextChanged(DependencyPropertyChangedEventArgs e)
        //        {
        //            //tbTest.Text = e.NewValue.ToString();
        //        }


        public static readonly DependencyProperty SelectedValueProperty = DependencyProperty.Register("SelectedValue", typeof(object), typeof(MzCombo));

        public object SelectedValue
        {
            get { 
                return this.Cbo.SelectedValue;
                //return (string)GetValue(SelectedValueProperty);            
            }
            set
            {
                if (value == null)
                {
                    this.Cbo.SelectedValue = value;
                }
                else
                {
                    Cbo.SelectedIndex = 0;
                }

                //SetValue(SelectedValueProperty, value)
            }
        }

        // public string ToolTipp { get; set; } = "NoModulo";
        public int W { get; set; } = 120;
        public string? Title { get; set; }
        //public object SelectedValue
        //{
        //    get
        //    {
        //        return this.Cbo.SelectedValue;
        //    }
        //}

        public ComboBox? Get
        {
            get
            {
                return this.Cbo;
            }
        }

        //private void OnTextChanged(object sender, TextChangedEventArgs e)
        //{
        //    e.Handled = true;
        //    RoutedEventArgs args = new RoutedEventArgs(SelectedValueChangedEvent);
        //    RaiseEvent(args);
        //}
        //CoModulo_SelectionChanged

        public event RoutedEventHandler SelectionChanged
        {
            add { AddHandler(SelectionChangedEvent, value); }
            remove { RemoveHandler(SelectionChangedEvent, value); }
        }
      
        public static readonly RoutedEvent SelectionChangedEvent = EventManager.RegisterRoutedEvent("SelectionChanged",
        RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(MzCombo));

        private void cbo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            e.Handled = true;
            RoutedEventArgs args = new RoutedEventArgs(SelectionChangedEvent);
            RaiseEvent(args);
        }
    }
}
