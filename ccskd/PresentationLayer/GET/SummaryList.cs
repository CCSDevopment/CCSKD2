using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using tmsitalia.ccs.webcall;

namespace tmsitalia.ccskd.PresentationLayer.GET
{
    public partial class SummaryList : UserControl
    {
        public SummaryList()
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
            else if (fuelQuantity == FuelQuantity.RESERVE)
            {
                lblFuelQuantity.Text = "Riserva (0/4)";
                lblFuelQuantity.ForeColor = Color.White;
                lblFuelQuantity.BackColor = Color.Brown;
            }
            else // fuelQuantity == FuelQuantity.EMPTY
            {
                lblFuelQuantity.Text = "N/D";
                lblFuelQuantity.ForeColor = Color.Black;
                lblFuelQuantity.BackColor = Color.White;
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
            else if (overall == VehicleStatus.FAULT)
            {
                lblOverall.Text = "Guasto – manutenzione necessaria";
                lblOverall.ForeColor = Color.White;
                lblOverall.BackColor = Color.Brown;
            }
            else // overall == VehicleStatus.EMPTY
            {
                lblOverall.Text = "N/D";
                lblOverall.ForeColor = Color.Black;
                lblOverall.BackColor = Color.White;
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
            else if (cleanness == VehicleCleanness.DIRTY)
            {
                lblClean.Text = "Sporco – pulizia necessaria";
                lblClean.ForeColor = Color.White;
                lblClean.BackColor = Color.Brown;
            }
            else // cleanness == VehicleCleanness.EMPTY
            {
                lblClean.Text = "N/D";
                lblClean.ForeColor = Color.Black;
                lblClean.BackColor = Color.White;
            }
        }

        public void SetSlot(string slot)
        {
            lblSlot.Text = slot;
            lblSlot.ForeColor = Color.Black;
        }
    }
}
