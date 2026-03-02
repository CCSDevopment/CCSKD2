using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace tmsitalia.ccs.webcall
{
    public class Booking
    {
        public enum OPERATION { GET, PUT, DEL, DROP };

        public Booking()
        {
        }

        public DateTime Dtime { get; set; }
        public string Pnr { get; set; }
        public string IdBadge { get; set; }
        public OPERATION Operation { get; set; }
        public string Ifob { get; set; }
        public string Plate { get; set; }
        public DateTime DtFrom { get; set; }
        public DateTime DtTo { get; set; }
        public string IdKD { get; set; }
        public int Km { get; set; }
        public VehicleStatus VehicleStatus { get; set; }
        public VehicleCleanness VehicleCleanness { get; set; }
        public string ParkingSlot { get; set; }
        public FuelQuantity FuelQuantity { get; set; }
        public string Color { get; set; }
        public string Model { get; set; }

    }
}
