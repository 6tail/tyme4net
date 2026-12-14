using System;
using System.Collections.Generic;
using tyme.culture;
using tyme.culture.fetus;
using tyme.culture.ren;
using tyme.culture.star.nine;
using tyme.jd;
using tyme.sixtycycle;
using tyme.solar;
using tyme.unit;
using tyme.util;

namespace tyme.lunar
{
    /// <summary>
    /// 农历月
    /// </summary>
    public class LunarMonth : AbstractLeapMonth
    {
        /// <summary>
        /// 名称
        /// </summary>
        public static string[] Names = { "正月", "二月", "三月", "四月", "五月", "六月", "七月", "八月", "九月", "十月", "十一月", "十二月" };

        /// <summary>
        /// 缓存{年:各月初一的儒略日}
        /// </summary>
        protected static double[][] NewMoonCache { get; } = new double[10001][];

        /// <summary>
        /// 农历年
        /// </summary>
        public LunarYear LunarYear => LunarYear.FromYear(Year);

        /// <summary>
        /// 抽象年
        /// </summary>
        public override AbstractYear AbstractYear => LunarYear;

        /// <summary>
        /// 验证
        /// </summary>
        /// <param name="year">农历年</param>
        /// <param name="month">农历月，闰月为负</param>
        /// <exception cref="ArgumentException">参数异常</exception>
        public static void Validate(int year, int month)
        {
            if (month == 0 || month > 12 || month < -12)
            {
                throw new ArgumentException("illegal lunar month: " + month);
            }

            if (month < 0 && -month != LunarYear.FromYear(year).LeapMonth)
            {
                throw new ArgumentException($"illegal leap month {-month} in lunar year {year}");
            }
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">农历年</param>
        /// <param name="month">农历月，闰月为负</param>
        /// <exception cref="ArgumentException"></exception>
        public LunarMonth(int year, int month) : base(year, month)
        {
            Validate(year, month);
        }

        /// <summary>
        /// 从农历年月初始化
        /// </summary>
        /// <param name="year">农历年</param>
        /// <param name="month">农历月，闰月为负</param>
        /// <returns>农历月</returns>
        public static LunarMonth FromYm(int year, int month)
        {
            return new LunarMonth(year, month);
        }

        /// <summary>
        /// 初一的儒略日
        /// </summary>
        /// <returns>初一的儒略日</returns>
        protected double GetNewMoon()
        {
            var m = IndexInYear;
            var months = NewMoonCache[Year + 1];
            if (null == months)
            {
                months = new double[13];
                for (var i = 0; i < 13; i++)
                {
                    months[i] = double.NaN;
                }

                NewMoonCache[Year + 1] = months;
            }

            var v = months[m];
            if (!double.IsNaN(v))
            {
                return v;
            }

            // 冬至
            var dongZhiJd = SolarTerm.FromIndex(Year, 0).CursoryJulianDay;

            // 冬至前的初一，今年首朔的日月黄经差
            var w = ShouXingUtil.CalcShuo(dongZhiJd);
            if (w > dongZhiJd)
            {
                w -= 29.53;
            }

            // 正常情况正月初一为第3个朔日，但有些特殊的
            var offset = 2;
            if (Year > 8 && Year < 24)
            {
                offset = 1;
            }
            else if (LunarYear.FromYear(Year - 1).LeapMonth > 10 && Year != 239 && Year != 240)
            {
                offset = 3;
            }

            // 本月初一
            v = w + 29.5306 * (offset + m);
            months[m] = v;
            return v;
        }

        /// <summary>
        /// 天数(大月30天，小月29天)
        /// </summary>
        public override int DayCount
        {
            get
            {
                var w = GetNewMoon();
                // 本月天数 = 下月初一 - 本月初一
                return (int)(ShouXingUtil.CalcShuo(w + 29.5306) - ShouXingUtil.CalcShuo(w));
            }
        }

        /// <summary>
        /// 初一的儒略日
        /// </summary>
        public JulianDay FirstJulianDay => JulianDay.FromJulianDay(JulianDay.J2000 + ShouXingUtil.CalcShuo(GetNewMoon()));

        /// <summary>
        /// 名称，依据国家标准《农历的编算和颁行》GB/T 33661-2017中农历月的命名方法。
        /// </summary>
        /// <returns>名称</returns>
        public override string GetName()
        {
            return (IsLeap ? "闰" : "") + Names[Month - 1];
        }

        /// <summary>
        /// 推移
        /// </summary>
        /// <param name="n">推移步数</param>
        /// <returns>推移后的农历月</returns>
        public new LunarMonth Next(int n)
        {
            if (n == 0)
            {
                return FromYm(Year, MonthValue);
            }

            var m = IndexInYear + 1 + n;
            var y = LunarYear;
            if (n > 0)
            {
                while (m > y.MonthCount)
                {
                    m -= y.MonthCount;
                    y = y.Next(1);
                }
            }
            else
            {
                while (m <= 0)
                {
                    y = y.Next(-1);
                    m += y.MonthCount;
                }
            }

            var leap = false;
            var leapMonth = y.LeapMonth;
            if (leapMonth > 0)
            {
                if (m == leapMonth + 1)
                {
                    leap = true;
                }

                if (m > leapMonth)
                {
                    m--;
                }
            }

            return FromYm(y.Year, leap ? -m : m);
        }

        /// <summary>
        /// 农历季节
        /// </summary>
        public LunarSeason Season => LunarSeason.FromIndex(Month - 1);

        /// <summary>
        /// 本月的农历周列表
        /// </summary>
        /// <param name="start">星期几作为一周的开始，1234560分别代表星期一至星期天</param>
        /// <returns>公历周列表</returns>
        public List<LunarWeek> GetWeeks(int start)
        {
            var size = GetWeekCount(start);
            var l = new List<LunarWeek>(size);
            for (var i = 0; i < size; i++)
            {
                l.Add(LunarWeek.FromYm(Year, MonthValue, i, start));
            }

            return l;
        }

        /// <summary>
        /// 本月的农历日列表
        /// </summary>
        public List<LunarDay> Days
        {
            get
            {
                var size = DayCount;
                var l = new List<LunarDay>(size);
                for (var i = 1; i <= size; i++)
                {
                    l.Add(LunarDay.FromYmd(Year, MonthValue, i));
                }

                return l;
            }
        }

        /// <summary>
        /// 初一
        /// </summary>
        public override AbstractDay FirstDay => LunarDay.FromYmd(Year, MonthValue, 1);

        /// <summary>
        /// 干支
        /// </summary>
        public SixtyCycle SixtyCycle => SixtyCycle.FromIndex(Year * 12 + Month - 47);

        /// <summary>
        /// 九星
        /// </summary>
        public NineStar NineStar => NineStar.FromYm(LunarYear, SixtyCycle);

        /// <summary>
        /// 太岁方位
        /// </summary>
        public Direction JupiterDirection
        {
            get
            {
                return Direction.MonthJupiter(SixtyCycle);
            }
        }

        /// <summary>
        /// 逐月胎神
        /// </summary>
        public FetusMonth Fetus => FetusMonth.FromLunarMonth(this);

        /// <summary>
        /// 小六壬
        /// </summary>
        public MinorRen MinorRen => MinorRen.FromIndex((Month - 1) % 6);
    }
}
