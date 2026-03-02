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
    public class BookingDAO : DAO
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(BookingDAO));

        public BookingDAO(SqlCeCommand command)
            : base(command, TSI.Booking)
        {
        }

        public BookingRowCols Cols
        {
            get { return (BookingRowCols)this.Table.Cols; }
        }

        public int DeleteGetOperation(String pnr)
        {
            Cols.Pnr.Value = pnr;
            Cols.Operation.Value = Booking.OPERATION.GET;
            return this.Delete(FilterType.And, Cols.Pnr, Cols.Operation);
        }

        public int DropOperation(String pnr)
        {
            Cols.Pnr.Value = pnr;
            return this.Delete(Cols.Pnr);
        }

        public int Upsert(Booking booking)
        {
            BookingRowCols row = (BookingRowCols)this.Cols.New();

            row.Pnr.Value = booking.Pnr;
            row.idBadge.Value = booking.IdBadge;
            row.DTime.Value = booking.Dtime;
            row.Operation.Value = booking.Operation;
            row.Ifob.Value = booking.Ifob;
            row.Plate.Value = booking.Plate;
            row.DtFrom.Value = booking.DtFrom;
            row.DtTo.Value = booking.DtTo;

            return Upsert(row, row.Pnr);
        }

        public DateTime SelectLastUptime()
        {
            OrderByExpr[] orderBy = { new OrderByExpr(OrderByType.Desc, Cols.DTime) };

            BookingRowCols row = (BookingRowCols)SelectRowEx(orderBy);
            if (row == null)
                return DateTime.MinValue;
            else
                return (DateTime)row.DTime.Value;
        }

        public BookingRowCols SelectByPnr(String pnr)
        {
            Cols.Pnr.Value = pnr;
            return (BookingRowCols)SelectRow(Cols.Pnr);
        }

        public BookingRowCols SelectByIdBadge(String IdBadge)
        {
            Cols.idBadge.Value = IdBadge;

            FilterExpr filterE = new FilterExpr(FilterType.Empty, RelationType.Equal, Cols.idBadge);

            OrderByExpr[] orderbyList = new OrderByExpr[] { 
                                             new OrderByExpr(OrderByType.Asc,Cols.DtFrom)
                                         };

            BookingRowCols selctRow = (BookingRowCols)SelectRowEx(orderbyList, filterE);
            //return (BookingRowCols)SelectRow(Cols.idBadge);
            return selctRow;
        }

        public bool PickupCar(BookingRowCols bookingRow, DateTime dtime, bool doorClosed)
        {
            bool result = false;
            EventDAO eventDao = new EventDAO(this.Command);

            SqlCeTransaction trans = BeginTransaction();

            try
            {
                EventRowCols eventRow = (EventRowCols)eventDao.Cols.New();
                eventRow.DTime.Value = dtime;
                eventRow.Pnr.Value = bookingRow.Pnr.Value;
                eventRow.Operation.Value = Booking.OPERATION.GET;
                eventRow.Ifob.Value = bookingRow.Ifob.Value;
                eventRow.Plate.Value = bookingRow.Plate.Value;
                eventRow.DoorClosed.Value = doorClosed;
                eventDao.Insert(eventRow);

                Cols.Pnr.Value = bookingRow.Pnr.Value;
                Delete(Cols.Pnr);

                trans.Commit();
                result = true;
            }
            catch (Exception ex)
            {
                log.Error("PickupCar failed.", ex);
                trans.Rollback();
                result = false;
            }
            finally
            {
                ReleaseTransaction();
            }

            return result;
        }

        public bool ReturnCar(BookingRowCols bookingRow, int km, FuelQuantity fuel, VehicleStatus status,
            VehicleCleanness cleanness, String slot, DateTime dtime, bool doorClosed)
        {
            bool result = false;
            EventDAO eventDao = new EventDAO(this.Command);

            SqlCeTransaction trans = BeginTransaction();

            try
            {
                EventRowCols eventRow = (EventRowCols)eventDao.Cols.New();
                eventRow.DTime.Value = dtime;
                eventRow.Pnr.Value = bookingRow.Pnr.Value;
                eventRow.Operation.Value = Booking.OPERATION.PUT;
                eventRow.Ifob.Value = bookingRow.Ifob.Value;
                eventRow.Plate.Value = bookingRow.Plate.Value;
                eventRow.DoorClosed.Value = doorClosed;
                eventRow.Mile.Value = km;
                eventRow.Fuel.Value = fuel;
                eventRow.Status.Value = status;
                eventRow.Cleanness.Value = cleanness;
                eventRow.Slot.Value = slot;
                eventDao.Insert(eventRow);

                Cols.Pnr.Value = bookingRow.Pnr.Value;
                Delete(Cols.Pnr);

                trans.Commit();
                result = true;
            }
            catch (Exception ex)
            {
                log.Error("ReturnCar failed.", ex);
                trans.Rollback();
                result = false;
            }
            finally
            {
                ReleaseTransaction();
            }

            return result;
        }
    }
}
