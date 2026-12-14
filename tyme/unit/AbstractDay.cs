using tyme.culture;

namespace tyme.unit
{
    /// <summary>
    /// 抽象日
    /// </summary>
    public abstract class AbstractDay : DayUnit
    {
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">年</param>
        /// <param name="month">月</param>
        /// <param name="day">日</param>
        protected AbstractDay(int year, int month, int day) : base(year, month, day)
        {
        }

        /// <summary>
        /// 星期
        /// </summary>
        public abstract Week Week { get; }
    }
}
