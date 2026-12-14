using System;
using tyme.culture;
using tyme.solar;
using tyme.unit;

namespace tyme.jd
{
    /// <summary>
    /// 儒略日
    /// </summary>
    public class JulianDay : AbstractTyme
    {
        /// <summary>
        /// 2000年儒略日数(2000-1-1 12:00:00 UTC)
        /// </summary>
        public const double J2000 = 2451545;

        /// <summary>
        /// 儒略日
        /// </summary>
        public double Day { get; }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="day">儒略日</param>
        public JulianDay(double day)
        {
            Day = day;
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="day">儒略日</param>
        /// <returns>儒略日</returns>
        public static JulianDay FromJulianDay(double day)
        {
            return new JulianDay(day);
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">公历年</param>
        /// <param name="month">公历月</param>
        /// <param name="day">公历日</param>
        /// <param name="hour">时</param>
        /// <param name="minute">分</param>
        /// <param name="second">秒</param>
        /// <returns>儒略日</returns>
        public static JulianDay FromYmdHms(int year, int month, int day, int hour, int minute, int second)
        {
            var y = year;
            var m = month;
            var d = day + ((second * 1D / 60 + minute) / 60 + hour) / 24;
            var n = 0;
            var g = y * 372 + m * 31 + (int)d >= 588829;
            if (m <= 2)
            {
                m += 12;
                y--;
            }

            if (g)
            {
                n = (int)(y * 0.01);
                n = 2 - n + (int)(n * 0.25);
            }

            return FromJulianDay((int)(365.25 * (y + 4716)) + (int)(30.6001 * (m + 1)) + d + n - 1524.5);
        }

        /// <summary>
        /// 名称
        /// </summary>
        /// <returns>名称</returns>
        public override string GetName()
        {
            return $"{Day}";
        }

        /// <summary>
        /// 推移
        /// </summary>
        /// <param name="n">推移步数</param>
        /// <returns>推移后的儒略日</returns>
        public new JulianDay Next(int n)
        {
            return FromJulianDay(Day + n);
        }

        /// <summary>
        /// 公历日
        /// </summary>
        /// <returns>公历日</returns>
        public SolarDay GetSolarDay()
        {
            var u = GetSecondUnit(false);
            return SolarDay.FromYmd(u.Year, u.Month, u.Day);
        }

        /// <summary>
        /// 公历时刻
        /// </summary>
        /// <returns>公历时刻</returns>
        public SolarTime GetSolarTime()
        {
            var u = GetSecondUnit(true);
            var y = u.Year;
            var m = u.Month;
            var d = u.Day;
            var hour = u.Hour;
            var minute = u.Minute;
            var second = u.Second;
            return second < 60 ? SolarTime.FromYmdHms(y, m, d, hour, minute, second) : SolarTime.FromYmdHms(y, m, d, hour, minute, second - 60).Next(60);
        }

        private SecondUnit GetSecondUnit(bool withTime)
        {
            var d = (int)(Day + 0.5);
            var f = Day + 0.5 - d;

            if (d >= 2299161)
            {
                var c = (int)((d - 1867216.25) / 36524.25);
                d += 1 + c - (int)(c * 0.25);
            }

            d += 1524;
            var y = (int)((d - 122.1) / 365.25);
            d -= (int)(365.25 * y);
            var m = (int)(d / 30.601);
            d -= (int)(30.601 * m);
            if (m > 13)
            {
                m -= 12;
            }
            else
            {
                y -= 1;
            }
            m -= 1;
            y -= 4715;

            var hour = 0;
            var minute = 0;
            var second = 0;
            if (withTime)
            {
                f *= 24;
                hour = (int)f;

                f -= hour;
                f *= 60;
                minute = (int)f;

                f -= minute;
                f *= 60;
                second = (int)Math.Round(f);
            }

            return new SecondUnitValue(y, m, d, hour, minute, second);
        }

        /// <summary>
        /// 星期
        /// </summary>
        public Week Week => Week.FromIndex((int)(Day + 0.5) + 7000001);

        /// <summary>
        /// 儒略日相减
        /// </summary>
        /// <param name="target">儒略日</param>
        /// <returns>差</returns>
        public double Subtract(JulianDay target)
        {
            return Day - target.Day;
        }
    }
}