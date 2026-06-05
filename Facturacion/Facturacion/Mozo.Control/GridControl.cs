using Mozo.Comun.Helper.Global;

namespace Mozo.Control
{
    public static partial class GridControl
    {
        public static void CreateButton(List<Button> r, Panel pHeader, double deviceDpi)
        {
            double scaleFrom96 = deviceDpi / 96.0;
            const int widthButton = 100;
            int w = pHeader.Width;
            int tabIndex = 0;
            int iniW = w - 5;

            string Name = "Btn";
            foreach (Button itemNew in r.AsNotNull())
            {
                if (itemNew.Width < 100)
                {
                    itemNew.Width = widthButton;
                }
                Size size = new Size((int)(itemNew.Width * scaleFrom96), (int)(30 * scaleFrom96));

                if (itemNew.Name.EsNulo())
                {
                    itemNew.Name = Name + tabIndex;
                }

                if (pHeader.Controls.Find(itemNew.Name, true).Length == 0)
                {

                    itemNew.TabIndex = tabIndex;
                    itemNew.TextAlign = ContentAlignment.MiddleCenter;
                    itemNew.Font = new Font("Verdana", 11);
                    itemNew.Visible = true;
                    itemNew.AutoSize = false;
                    itemNew.Padding = new Padding(0);
                    itemNew.Size = size;
                    pHeader.Controls.Add(itemNew);
                    iniW = iniW - itemNew.Width - 5;
                    itemNew.Location = new Point(iniW, 20);
                    itemNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                }
                tabIndex = tabIndex + 1;
            }
        }
        public static void AddForm(Form? frm, Panel pHeader)
        {
            if (frm != null)
            {
                pHeader.Controls.RemoveByKey(frm.Name);
                int w = pHeader.Width;
                frm.FormBorderStyle = FormBorderStyle.None;
                frm.ControlBox = false;
                frm.TopLevel = false;
                frm.AutoScroll = true;
                pHeader.Controls.Add(frm);
                frm.Location = new Point(5, 20);
                frm.Show();
            }
        }
        /**/


        public static void InsertButton(List<Button> r, MzGridMasterDetail pHeader, double deviceDpi)
        {
            double scaleFrom96 = deviceDpi / 96.0;
            const int widthButton = 100;
            int w = pHeader.Width;
            int tabIndex = 1;
            int iniW = w - 5;

            string Name = "Btn";
            foreach (Button itemNew in r.AsNotNull())
            {
                if (itemNew.Width < 100)
                {
                    itemNew.Width = widthButton;
                }
                Size size = new Size((int)(itemNew.Width * scaleFrom96), (int)(30 * scaleFrom96));

                if (itemNew.Name.EsNulo())
                {
                    itemNew.Name = Name + tabIndex;
                }

                if (pHeader.Controls.Find(itemNew.Name, true).Length == 0)
                {

                    itemNew.TabIndex = tabIndex;
                    itemNew.TextAlign = ContentAlignment.MiddleCenter;
                    itemNew.Font = new Font("Verdana", 11);
                    itemNew.Visible = true;
                    itemNew.AutoSize = false;
                    itemNew.Padding = new Padding(0);
                    itemNew.Size = size;
                    pHeader.Controls.Add(itemNew);
                    iniW = iniW - itemNew.Width - 5;
                    itemNew.Location = new Point(iniW, 20);
                    itemNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                }
                tabIndex = tabIndex + 1;
            }
        }


    }
}
