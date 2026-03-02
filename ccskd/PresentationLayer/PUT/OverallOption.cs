using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using tmsitalia.ccs.webcall;

namespace tmsitalia.ccskd.PresentationLayer.PUT
{
    public partial class OverallOption : UserControl
    {
        public class VehicleStatusEventArgs : EventArgs
        {
            public VehicleStatusEventArgs(VehicleStatus status)
            {
                this.vehicleStatus = status;
            }

            public VehicleStatus vehicleStatus;
        }

        public delegate void VehicleStatusEventHandler(object sender, VehicleStatusEventArgs args);
        public event VehicleStatusEventHandler VehicleStatusSelected;

        public OverallOption()
        {
            InitializeComponent();
        }

        protected void FireVehicleStatus(VehicleStatus status)
        {
            if (VehicleStatusSelected != null)
                VehicleStatusSelected(this, new VehicleStatusEventArgs(status));
        }

        private void btnSuper_Click(object sender, EventArgs e)
        {
            FireVehicleStatus(VehicleStatus.SUPER);
        }

        private void btnDefective_Click(object sender, EventArgs e)
        {
            FireVehicleStatus(VehicleStatus.DEFECTIVE);
        }

        private void btnFault_Click(object sender, EventArgs e)
        {
            FireVehicleStatus(VehicleStatus.FAULT);
        }
    }
}
