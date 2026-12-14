namespace tyme.unit
{
    /// <summary>
    /// 月
    /// </summary>
    public abstract class MonthUnit : YearUnit
    {
        /// <summary>
        /// 月
        /// </summary>
        public int Month {get;}

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">年</param>
        /// <param name="month">月</param>
        public MonthUnit(int year, int month) : base(year)
        {
            Month = month;
        }
    }

    internal sealed class MonthUnitValue : MonthUnit
    {
        public MonthUnitValue(int year, int month) : base(year, month)
        {
        }

        public override string GetName()
        {
            return Month + "月";
        }
    }
}