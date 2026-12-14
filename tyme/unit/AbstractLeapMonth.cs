using System;

namespace tyme.unit
{
    /// <summary>
    /// 支持闰月的月份抽象
    /// </summary>
    public abstract class AbstractLeapMonth : AbstractMonth
    {
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">年</param>
        /// <param name="month">月，为负数时代表闰月</param>
        protected AbstractLeapMonth(int year, int month) : base(year, Math.Abs(month))
        {
            IsLeap = month < 0;
        }

        /// <summary>
        /// 是否闰月
        /// </summary>
        public bool IsLeap { get; }

        /// <summary>
        /// 月，当月为闰月时，返回负数，如-2代表闰二月
        /// </summary>
        public override int MonthValue => IsLeap ? -Month : Month;

        /// <summary>
        /// 月，当月为闰月时，返回负数
        /// </summary>
        [Obsolete("use MonthValue")]
        public int MonthWithLeap => MonthValue;

        /// <summary>
        /// 位于当年的索引(0-12)
        /// </summary>
        public int IndexInYear
        {
            get
            {
                var index = Month - 1;
                if (IsLeap)
                {
                    index += 1;
                }
                else
                {
                    var leapMonth = AbstractYear.LeapMonth;
                    if (leapMonth > 0 && leapMonth < Month)
                    {
                        index += 1;
                    }
                }

                return index;
            }
        }

    }
}
