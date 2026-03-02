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
    public partial class UpgradeBody : UserControl
    {
        public UpgradeBody()
        {
            InitializeComponent();
        }

        public ProgressBar ProgressBar { get { return progressBar; } }
    }
}
