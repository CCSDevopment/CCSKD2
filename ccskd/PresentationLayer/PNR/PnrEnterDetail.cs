using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace tmsitalia.ccskd.PresentationLayer.PNR
{
    public partial class PnrEnterDetail : UserControl
    {
        public PnrEnterDetail()
        {
            InitializeComponent();
        }

        public void SetPnr(String pnr)
        {
            txtPNR.Text = pnr;
        }
    }
}
