using System;

namespace tyme.unit
{
    /// <summary>
    /// 抽象周
    /// </summary>
    public abstract class AbstractWeek : WeekUnit
    {
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">年</param>
        /// <param name="month">月</param>
        /// <param name="index">索引值，0-5</param>
        /// <param name="start">起始星期，1234560分别代表星期一至星期天</param>
        protected AbstractWeek(int year, int month, int index, int start) : base(year, month, index, start)
        {
        }

        /// <summary>
        /// 抽象月
        /// </summary>
        public virtual AbstractMonth AbstractMonth => throw new NotSupportedException();

        /// <summary>
        /// 月，当月为闰月时，返回负数
        /// </summary>
        public int MonthValue => Month;

        /// <summary>
        /// 完整描述
        /// </summary>
        /// <returns>完整描述</returns>
        public override string ToString()
        {
            return AbstractMonth + GetName();
        }
    }
}
