using System;
using System.Collections.Generic;
using System.Text;
using emate.efc.data;

namespace tmsitalia.ccskd.DataLayer
{
    public sealed class EventTable : MDataTable
    {
        #region Singleton pattern

        public static EventTable Instance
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

            internal static readonly EventTable instance = new EventTable();
        }

        #endregion

        public const string TNAME = "EVENT";

        private EventTable()
            : base(TNAME)
        {
        }

        protected override void InitIndexes()
        {
            base.InitIndexes();

            AddConstraint(PrimaryType.PrimaryKey, Cols.Pnr, Cols.Operation);
        }

        public new EventRowCols Cols
        {
            get { return (EventRowCols)this.m_cols; }
        }

        public override RowDataCols RowColsInstance()
        {
            return new EventRowCols(this);
        }
    }

    public class EventRowCols : RowDataCols
    {
        public const string DTIME = "dtime";
        public const string PNR = "pnr";
        public const string OP = "op";
        public const string IFOB = "ifob";
        public const string PLATE = "plate";
        public const string MILE = "mile";
        public const string FUEL = "fuel";
        public const string STATUS = "status";
        public const string CLEAN = "clean";
        public const string SLOT = "slot";
        public const string DOOR = "door";

        public EventRowCols(MDataTable table)
            : base(table)
        {
        }

        public EventRowCols(EventRowCols other)
            : base(other)
        {
        }

        protected override void InitColumns()
        {
            base.InitColumns();

            Columns.Add(new MDataColumn(DTIME, MDataType.DateTime, true, "{0,29:yyyy-MM-ddTHH:mm:ss.fffzzz}"));
            Columns.Add(new MDataColumn(PNR, MDataType.NVarChar, 24, true, "{0,-24}"));
            Columns.Add(new MDataColumn(OP, MDataType.NChar, 3, true, "{0,-3}"));
            Columns.Add(new MDataColumn(IFOB, MDataType.NVarChar, 24, true, "{0,-24}"));
            Columns.Add(new MDataColumn(PLATE, MDataType.NVarChar, 12, true, "{0,-12}"));
            Columns.Add(new MDataColumn(DOOR, MDataType.Boolean, true, "{0,1:b}"));
            Columns.Add(new MDataColumn(MILE, MDataType.Int, false, "{0,7:0}"));
            Columns.Add(new MDataColumn(FUEL, MDataType.NVarChar, 16, false, "{0,-16}"));
            Columns.Add(new MDataColumn(STATUS, MDataType.NVarChar, 16, false, "{0,-16}"));
            Columns.Add(new MDataColumn(CLEAN, MDataType.NVarChar, 16, false, "{0,-16}"));
            Columns.Add(new MDataColumn(SLOT, MDataType.NVarChar, 12, false, "{0,-12}"));
        }

        protected override void InitConstraints()
        {
            base.InitConstraints();
        }

        public override RowDataCols New()
        {
            return new EventRowCols(this);
        }

        public MDataColumn DTime { get { return Columns[DTIME]; } }
        public MDataColumn Pnr { get { return Columns[PNR]; } }
        public MDataColumn Operation { get { return Columns[OP]; } }
        public MDataColumn Ifob { get { return Columns[IFOB]; } }
        public MDataColumn Plate { get { return Columns[PLATE]; } }
        public MDataColumn Mile { get { return Columns[MILE]; } }
        public MDataColumn Fuel { get { return Columns[FUEL]; } }
        public MDataColumn Status { get { return Columns[STATUS]; } }
        public MDataColumn Cleanness { get { return Columns[CLEAN]; } }
        public MDataColumn Slot { get { return Columns[SLOT]; } }
        public MDataColumn DoorClosed { get { return Columns[DOOR]; } }
    }
}
