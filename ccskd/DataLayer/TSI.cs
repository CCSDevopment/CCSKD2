using System;
using System.Collections.Generic;
using System.Text;
using emate.efc.data;

namespace tmsitalia.ccskd.DataLayer
{
    public sealed class TSI
    {
        public static MDataTable GetTableInstance(string tableName)
        {
            if (tableName.Equals(CarTable.TNAME, StringComparison.InvariantCultureIgnoreCase))
                return TSI.Car;
            if (tableName.Equals(BookingTable.TNAME, StringComparison.InvariantCultureIgnoreCase))
                return TSI.Booking;
            if (tableName.Equals(EventTable.TNAME, StringComparison.InvariantCultureIgnoreCase))
                return TSI.Event;

            return null;
        }

        #region Tables

        public static CarTable Car
        {
            get { return CarTable.Instance; }
        }

        public static BookingTable Booking
        {
            get { return BookingTable.Instance; }
        }

        public static EventTable Event
        {
            get { return EventTable.Instance; }
        }

        #endregion
    }
}
