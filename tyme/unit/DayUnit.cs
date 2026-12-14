namespace tyme.unit
{
    /// <summary>
    /// 日
    /// </summary>
    public abstract class DayUnit : MonthUnit
    {
        /// <summary>
        /// 日
        /// </summary>
        public int Day {get;}

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">年</param>
        /// <param name="month">月</param>
        /// <param name="day">日</param>
        public DayUnit(int year, int month, int day) : base(year, month)
        {
            Day = day;
        }
    }
}