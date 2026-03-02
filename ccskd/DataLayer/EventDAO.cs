using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlServerCe;
using emate.efc.data;
using tmsitalia.ccs.webcall;

namespace tmsitalia.ccskd.DataLayer
{
    public class EventDAO : DAO
    {
        public EventDAO(SqlCeCommand command)
            : base(command, TSI.Event)
        {
        }

        public EventRowCols Cols
        {
            get { return (EventRowCols)this.Table.Cols; }
        }

        public SqlCeDataReader SelectAll()
        {
            OrderByExpr[] orderBy = { new OrderByExpr(OrderByType.Asc, Cols.DTime) };

            return PrepareReaderEx(orderBy);
        }

        public int Delete(String pnr, Booking.OPERATION op)
        {
            Cols.Pnr.Value = pnr;
            Cols.Operation.Value = op;
            return this.Delete(FilterType.And, Cols.Pnr, Cols.Operation);
        }
    }
}
