using System;
using System.Collections.Generic;
using System.Text;
using emate.efc.data;

namespace tmsitalia.ccskd.DataLayer
{
    public sealed class BookingTable : MDataTable
    {
        #region Singleton pattern

        public static BookingTable Instance
        {
            get
            {
                return Nested.instance;
            }
        }

        class Nested
        {
            // Explicit static constructor to tell C# compiler
            // not to mark type as beforefieldinit
            static Nested()
            {
            }

            internal static readonly BookingTable instance = new BookingTable();
        }

        #endregion

        public const string TNAME = "BOOKING";

        private BookingTable()
            : base(TNAME)
        {
        }

        protected override void InitIndexes()
        {
            base.InitIndexes();
        }

        public new BookingRowCols Cols
        {
            get { return (BookingRowCols)this.m_cols; }
        }

        public override RowDataCols RowColsInstance()
        {
            return new BookingRowCols(this);
        }
    }

    public class BookingRowCols : RowDataCols
    {
        public const string DTIME = "dtime";
        public const string PNR = "pnr";
        public const string IDBADGE = "idbadge";
        public const string OP = "op";
        public const string IFOB = "ifob";
        public const string PLATE = "plate";
        public const string DFROM = "dfrom";
        public const string DTO = "dto";
        public const string PARK = "park";

        public BookingRowCols(MDataTable table)
            : base(table)
        {
        }

        public BookingRowCols(BookingRowCols other)
            : base(other)
        {
        }

        protected override void InitColumns()
        {
            base.InitColumns();

            Columns.Add(new MDataColumn(DTIME, MDataType.DateTime, true, "{0,29:yyyy-MM-ddTHH:mm:ss.fffzzz}"));
            Columns.Add(new MDataColumn(PNR, MDataType.NVarChar, 24, true, "{0,-24}"));
            Columns.Add(new MDataColumn(IDBADGE, MDataType.NVarChar, 24, true, "{0,-24}"));
            Columns.Add(new MDataColumn(OP, MDataType.NChar, 3, true, "{0,-3}"));
            Columns.Add(new MDataColumn(IFOB, MDataType.NVarChar, 24, true, "{0,-24}"));
            Columns.Add(new MDataColumn(PLATE, MDataType.NVarChar, 12, true, "{0,-12}"));
            Columns.Add(new MDataColumn(DFROM, MDataType.DateTime, true, "{0,29:yyyy-MM-ddTHH:mm:ss.fffzzz}"));
            Columns.Add(new MDataColumn(DTO, MDataType.DateTime, true, "{0,29:yyyy-MM-ddTHH:mm:ss.fffzzz}"));
            Columns.Add(new MDataColumn(PARK, MDataType.NVarChar, 24, false, "{0,-24}"));
        }

        protected override void InitConstraints()
        {
            base.InitConstraints();

            // set table primary key
            Pnr.AddConstraint(PrimaryType.PrimaryKey);
        }

        public override RowDataCols New()
        {
            return new BookingRowCols(this);
        }
        public MDataColumn DTime { get { return Columns[DTIME]; } }
        public MDataColumn Pnr { get { return Columns[PNR]; } }
        public MDataColumn idBadge { get { return Columns[IDBADGE]; } }
        public MDataColumn Operation { get { return Columns[OP]; } }
        public MDataColumn Ifob { get { return Columns[IFOB]; } }
        public MDataColumn Plate { get { return Columns[PLATE]; } }
        public MDataColumn DtFrom { get { return Columns[DFROM]; } }
        public MDataColumn DtTo { get { return Columns[DTO]; } }
        public MDataColumn Park { get { return Columns[PARK]; } }
    }
}
