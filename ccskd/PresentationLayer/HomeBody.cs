using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Globalization;

namespace tmsitalia.ccskd.PresentationLayer
{
    public partial class HomeBody : UserControl
    {
        public delegate void CultureEventHandler(object sender, CultureEventArgs args);

        public class CultureEventArgs : EventArgs
        {
            public CultureEventArgs(CultureInfo culture)
            {
                this.Culture = culture;
            }

            public CultureInfo Culture { get; set; }
        }

        public event EventHandler HomePressed;
        public event CultureEventHandler OnCultureSelected;

        public HomeBody()
        {
            InitializeComponent();
        }

        protected void FireCultureSelected(object sender, CultureEventArgs e)
        {
            if (OnCultureSelected != null)
                OnCultureSelected(sender, e);

            FireHomePressed(sender, e);
        }

        protected void FireHomePressed(object sender, EventArgs e)
        {
            if (HomePressed != null)
                HomePressed(sender, e);            
        }

        private void HomeBody_Click(object sender, EventArgs e)
        {
            FireHomePressed(sender, e);
        }

        private void pbIT_Click(object sender, EventArgs e)
        {
            FireCultureSelected(sender, new CultureEventArgs(CultureInfo.InvariantCulture));
        }

        private void pbUK_Click(object sender, EventArgs e)
        {
            FireCultureSelected(sender, new CultureEventArgs(CultureInfo.GetCultureInfo("en-GB")));
        }
    }
}
