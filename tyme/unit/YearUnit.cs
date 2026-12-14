namespace tyme.unit
{
    /// <summary>
    /// 年
    /// </summary>
    public abstract class YearUnit : AbstractTyme
    {
        /// <summary>
        /// 年
        /// </summary>
        public int Year {get;}

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">年</param>
        public YearUnit(int year)
        {
            Year = year;
        }
    }
}