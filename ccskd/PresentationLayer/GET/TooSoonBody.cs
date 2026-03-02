using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Globalization;

namespace tmsitalia.ccskd.PresentationLayer.GET
{
    public partial class TooSoonBody : UserControl
    {
        public TooSoonBody(DateTime now, DateTime dtime, CultureInfo culture)
        {
            InitializeComponent();

            String str;
            if (now.Year == dtime.Year &&
                now.Month == dtime.Month &&
                now.Day == dtime.Day)
                str = String.Format("{0}", dtime.ToString("HH':'mm", culture));
            else
                str = String.Format("{0} del {1}", dtime.ToString("HH':'mm", culture), dtime.ToString("dd MMMM yyyy", culture));
            lblMessage.Text = String.Format(lblMessage.Text, str);
        }
    }
}
