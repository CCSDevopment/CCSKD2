using System;
using System.Collections.Generic;
using System.Text;
using emate.efc.data;

namespace tmsitalia.ccskd.DataLayer
{
    public sealed class CarTable : MDataTable
    {
        #region Singleton pattern

        public static CarTable Instance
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

            internal static readonly CarTable instance = new CarTable();
        }

        #endregion

        public const string TNAME = "CAR";

        private CarTable()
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
            return new CarRowCols(this);
        }
    }

    public class CarRowCols : RowDataCols
    {
        public const string PLATE = "plate";
        public const string MODEL = "model";
        public const string COLOR = "color";
        public const string IMG = "img";
        public const string MILE = "mile";
        public const string FUEL = "fuel";
        public const string STATUS = "status";
        public const string CLEAN = "clean";
        public const string PARK = "park";
        public const string SLOT = "slot";

        public CarRowCols(MDataTable table)
            : base(table)
        {
        }

        public CarRowCols(CarRowCols other)
            : base(other)
        {
        }

        protected override void InitColumns()
        {
            base.InitColumns();

            Columns.Add(new MDataColumn(PLATE, MDataType.NVarChar, 12, true, "{0,-12}"));
            Columns.Add(new MDataColumn(MODEL, MDataType.NVarChar, 24, false, "{0,-24}"));
            Columns.Add(new MDataColumn(COLOR, MDataType.NVarChar, 12, false, "{0,-12}"));
            Columns.Add(new MDataColumn(IMG, MDataType.NVarChar, 240, false, "{0,-240}"));
            Columns.Add(new MDataColumn(MILE, MDataType.Int, false, "{0,7:0}"));
            Columns.Add(new MDataColumn(FUEL, MDataType.NVarChar, 16, false, "{0,-16}"));
            Columns.Add(new MDataColumn(STATUS, MDataType.NVarChar, 16, false, "{0,-16}"));
            Columns.Add(new MDataColumn(CLEAN, MDataType.NVarChar, 16, false, "{0,-16}"));
            Columns.Add(new MDataColumn(PARK, MDataType.NVarChar, 24, false, "{0,-24}"));
            Columns.Add(new MDataColumn(SLOT, MDataType.NVarChar, 12, false, "{0,-12}"));
        }

        protected override void InitConstraints()
        {
            base.InitConstraints();

            // set table primary key
            Plate.AddConstraint(PrimaryType.PrimaryKey);
        }

        public override RowDataCols New()
        {
            return new CarRowCols(this);
        }

        public MDataColumn Park { get { return Columns[PARK]; } }
        public MDataColumn Model { get { return Columns[MODEL]; } }
        public MDataColumn Color { get { return Columns[COLOR]; } }
        public MDataColumn ImgUrl { get { return Columns[IMG]; } }
        public MDataColumn Mile { get { return Columns[MILE]; } }
        public MDataColumn Fuel { get { return Columns[FUEL]; } }
        public MDataColumn Status { get { return Columns[STATUS]; } }
        public MDataColumn Cleanness { get { return Columns[CLEAN]; } }
        public MDataColumn Plate { get { return Columns[PLATE]; } }
        public MDataColumn Slot { get { return Columns[SLOT]; } }
    }
}
