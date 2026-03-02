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
    public partial class ReportList : UserControl
    {
        public ReportList()
        {
            InitializeComponent();
        }

        public void SetKm(int km)
        {
            lblKm.Text = km.ToString("###,###,###");
            lblKm.ForeColor = Color.Black;
        }

        public void SetFuelQuantity(FuelQuantity fuelQuantity)
        {
            if (fuelQuantity == FuelQuantity.FULL)
            {
                lblFuelQuantity.Text = "Pieno (4/4)";
                lblFuelQuantity.ForeColor = Color.White;
                lblFuelQuantity.BackColor = Color.Green;
            }
            else if (fuelQuantity == FuelQuantity.ALMOST_FULL)
            {
                lblFuelQuantity.Text = "Quasi Pieno (3/4)";
                lblFuelQuantity.ForeColor = Color.White;
                lblFuelQuantity.BackColor = Color.LimeGreen;
            }
            else if (fuelQuantity == FuelQuantity.HALF)
            {
                lblFuelQuantity.Text = "Metà (2/4)";
                lblFuelQuantity.ForeColor = Color.White;
                lblFuelQuantity.BackColor = Color.Orange;
            }
            else if (fuelQuantity == FuelQuantity.ALMOST_EMPTY)
            {
                lblFuelQuantity.Text = "Quasi vuoto (1/4)";
                lblFuelQuantity.ForeColor = Color.White;
                lblFuelQuantity.BackColor = Color.OrangeRed;
            }
            else
            {
                lblFuelQuantity.Text = "Riserva (0/4)";
                lblFuelQuantity.ForeColor = Color.White;
                lblFuelQuantity.BackColor = Color.Brown;
            }
        }

        public void SetOverall(VehicleStatus overall)
        {
            if (overall == VehicleStatus.SUPER)
            {
                lblOverall.Text = "Ottimo – nulla da segnalare";
                lblOverall.ForeColor = Color.White;
                lblOverall.BackColor = Color.LimeGreen;
            }
            else if (overall == VehicleStatus.DEFECTIVE)
            {
                lblOverall.Text = "Difettoso – controllo suggerito";
                lblOverall.ForeColor = Color.White;
                lblOverall.BackColor = Color.Orange;
            }
            else
            {
                lblOverall.Text = "Guasto – manutenzione necessaria";
                lblOverall.ForeColor = Color.White;
                lblOverall.BackColor = Color.Brown;
            }
        }

        public void SetCleanness(VehicleCleanness cleanness)
        {
            if (cleanness == VehicleCleanness.CLEAN)
            {
                lblClean.Text = "Pulito – interno ed esterni";
                lblClean.ForeColor = Color.White;
                lblClean.BackColor = Color.LimeGreen;
            }
            else if (cleanness == VehicleCleanness.DIRTY_IN)
            {
                lblClean.Text = "Esterno Pulito – Interno Sporco";
                lblClean.ForeColor = Color.White;
                lblClean.BackColor = Color.Orange;
            }
            else if (cleanness == VehicleCleanness.DIRTY_OUT)
            {
                lblClean.Text = "Esterno Sporco – Interno Pulito";
                lblClean.ForeColor = Color.White;
                lblClean.BackColor = Color.Orange;
            }
            else
            {
                lblClean.Text = "Sporco – pulizia necessaria";
                lblClean.ForeColor = Color.White;
                lblClean.BackColor = Color.Brown;
            }
        }

        public void SetSlot(string slot)
        {
            lblSlot.Text = slot;
            lblSlot.ForeColor = Color.Black;
        }
    }
}
