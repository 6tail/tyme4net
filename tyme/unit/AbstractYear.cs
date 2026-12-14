namespace tyme.unit
{
    /// <summary>
    /// 抽象年
    /// </summary>
    public abstract class AbstractYear : YearUnit
    {
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">年</param>
        protected AbstractYear(int year) : base(year)
        {
        }

        /// <summary>
        /// 月数
        /// </summary>
        public int MonthCount => LeapMonth < 1 ? 12 : 13;

        /// <summary>
        /// 闰月(闰月数字，1代表闰1月，0代表无闰月)
        /// </summary>
        public virtual int LeapMonth => 0;

        /// <summary>
        /// 名称
        /// </summary>
        /// <returns>名称</returns>
        public override string GetName()
        {
            return Year + "年";
        }
    }
}
