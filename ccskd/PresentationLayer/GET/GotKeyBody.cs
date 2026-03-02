using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace tmsitalia.ccskd.PresentationLayer.GET
{
    public partial class GotKeyBody : UserControl
    {
        public GotKeyBody()
        {
            InitializeComponent();
        }

        public void UpdateWait(String text)
        {
            lblWait.Text = text;
        }
    }
}
