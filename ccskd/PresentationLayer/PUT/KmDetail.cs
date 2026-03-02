using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace tmsitalia.ccskd.PresentationLayer.PUT
{
    public partial class KmDetail : UserControl
    {
        public KmDetail()
        {
            InitializeComponent();
        }

        public void SetKm(String km)
        {
            txtKM.Text = km;
        }
    }
}
