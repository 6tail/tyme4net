using System;

namespace tyme.unit
{
    /// <summary>
    /// 抽象月
    /// </summary>
    public abstract class AbstractMonth : MonthUnit
    {
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">年</param>
        /// <param name="month">月</param>
        protected AbstractMonth(int year, int month) : base(year, month)
        {
        }

        /// <summary>
        /// 月，当月为闰月时，返回负数，如-2代表闰二月
        /// </summary>
        public virtual int MonthValue => Month;

        /// <summary>
        /// 当月天数
        /// </summary>
        public virtual int DayCount => throw new NotSupportedException();

        /// <summary>
        /// 本月第1天
        /// </summary>
        public virtual AbstractDay FirstDay => throw new NotSupportedException();

        /// <summary>
        /// 抽象年
        /// </summary>
        public virtual AbstractYear AbstractYear => throw new NotSupportedException();

        /// <summary>
        /// 周数
        /// </summary>
        /// <param name="start">起始星期，1234560分别代表星期一至星期天</param>
        /// <returns>周数</returns>
        public int GetWeekCount(int start)
        {
            return (IndexOf(FirstDay.Week.Index - start, 7) + DayCount + 6) / 7;
        }

        /// <summary>
        /// 完整描述
        /// </summary>
        /// <returns>完整描述</returns>
        public override string ToString()
        {
            return AbstractYear + GetName();
        }
    }
}
