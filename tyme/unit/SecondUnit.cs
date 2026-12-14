using System;

namespace tyme.unit
{
    /// <summary>
    /// 秒
    /// </summary>
    public abstract class SecondUnit : DayUnit
    {
        /// <summary>
        /// 时
        /// </summary>
        public int Hour {get;}
        
        /// <summary>
        /// 分
        /// </summary>
        public int Minute {get;}
        
        /// <summary>
        /// 秒
        /// </summary>
        public int Second {get;}

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">年</param>
        /// <param name="month">月</param>
        /// <param name="day">日</param>
        /// <param name="hour">时</param>
        /// <param name="minute">分</param>
        /// <param name="second">秒</param>
        public SecondUnit(int year, int month, int day, int hour, int minute, int second) : base(year, month, day)
        {
            Hour = hour;
            Minute = minute;
            Second = second;
        }

        /// <summary>
        /// 验证
        /// </summary>
        /// <param name="hour">时</param>
        /// <param name="minute">分</param>
        /// <param name="second">秒</param>
        /// <exception cref="ArgumentException">参数异常</exception>
        public static void Validate(int hour, int minute, int second)
        {
            ValidateRange(hour, 0, 23, "hour");
            ValidateRange(minute, 0, 59, "minute");
            ValidateRange(second, 0, 59, "second");
        }
    }

    internal sealed class SecondUnitValue : SecondUnit
    {
        public SecondUnitValue(int year, int month, int day, int hour, int minute, int second) : base(year, month, day, hour, minute, second)
        {
        }

        public override string GetName()
        {
            return "";
        }
    }
}