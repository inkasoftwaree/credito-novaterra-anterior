using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using static Mozo.Control.GridModel;

namespace Mozo.Control.Search
{
    public partial class MzSearch : UserControl
    {
        private object? selectedModel = null;
        SettingDvModel<T> st = new();
        public MzSearch()
        {
            InitializeComponent();
        }
     
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            Form parent = this.FindForm();
            if (this.list != null)
            {
                FrmSearch popup = new FrmSearch(this.list);
                //popup.AfterRowSelectEvent += new AfterRowSelectEventHandler(MultiColumnComboBox_AfterSelectEvent);
                popup.Location = new Point(parent.Left + this.Left + 4, parent.Top + this.Bottom + this.Height);
                popup.Show();
                if (popup.SelectedRow != null)
                {
                    try
                    {
                        this.selectedRow = popup.SelectedRow;
                        this.displayValue = popup.SelectedRow[this.displayMember].ToString();
                        this.Text = this.displayValue;
                    }
                    catch (Exception e2)
                    {
                        MessageBox.Show(e2.Message, "Error");
                    }
                }
                if (AfterSelectEvent != null)
                    AfterSelectEvent();
            }
            base.OnClick(e);
        }
    }
}
