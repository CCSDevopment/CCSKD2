using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace tmsitalia.ccskd.PresentationLayer
{
    public partial class Footer : UserControl
    {
        public Footer()
        {
            InitializeComponent();

            labVers.Text = String.Format("V.{0}.{1}", App.AppContext.AppMajorVersion, App.AppContext.AppMinorVersion);
        }
    }
}
