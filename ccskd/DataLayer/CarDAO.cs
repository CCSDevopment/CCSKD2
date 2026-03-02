using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlServerCe;
using emate.efc.data;
using tmsitalia.ccs.webcall;
using log4net;

namespace tmsitalia.ccskd.DataLayer
{
    public class CarDAO : DAO
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(CarDAO));

        public CarDAO(SqlCeCommand command)
            : base(command, TSI.Car)
        {
        }

        public CarRowCols Cols
        {
            get { return (CarRowCols)this.Table.Cols; }
        }

        public CarRowCols Get(String plate)
        {
            try
            {
                Cols.Plate.Value = plate;
                return (CarRowCols)SelectRow(Cols.Plate);
            }
            catch (Exception ex)
            {
                log.Error("Get car info failed.", ex);
                return null;
            }
        }

        public int Upsert(Booking booking)
        {
            CarRowCols row = (CarRowCols)this.Cols.New();

            row.Plate.Value = booking.Plate;
            row.Model.Value = booking.Model;
            row.Color.Value = booking.Color;
            row.Mile.Value = booking.Km;
            row.Fuel.Value = booking.FuelQuantity;
            row.Status.Value = booking.VehicleStatus;
            row.Cleanness.Value = booking.VehicleCleanness;
            row.Slot.Value = booking.ParkingSlot;

            return Upsert(row, row.Plate);
        }

        public int Upsert(String plate, int km, FuelQuantity fuel, VehicleStatus status,
            VehicleCleanness cleanness, String slot)
        {
            CarRowCols row = (CarRowCols)this.Cols.New();

            row.Plate.Value = plate;
            row.Mile.Value = km;
            row.Fuel.Value = fuel;
            row.Status.Value = status;
            row.Cleanness.Value = cleanness;
            row.Slot.Value = slot;

            return Upsert(row, row.Plate);
        }
    }
}
