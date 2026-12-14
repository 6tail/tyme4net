using System;
using System.Collections.Generic;
using tyme.culture;
using tyme.sixtycycle;
using tyme.solar;
using tyme.unit;

namespace tyme.rabbyung
{
    /// <summary>
    /// 藏历年(公历1027年为藏历元年，第一饶迥火兔年）
    /// </summary>
    public class RabByungYear : AbstractTraditionalYear
    {
        /// <summary>
        /// 验证
        /// </summary>
        /// <param name="year">公历年</param>
        /// <exception cref="ArgumentException">参数异常</exception>
        public static void Validate(int year)
        {
            ValidateRange(year, 1027, 9999, "rab-byung year");
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">公历年</param>
        public RabByungYear(int year) : base(year)
        {
            Validate(year);
        }

        /// <summary>
        /// 饶迥(胜生周)序号，从0开始
        /// </summary>
        public int RabByungIndex => (Year - 1024) / 60;

        /// <summary>
        /// 生肖
        /// </summary>
        public Zodiac Zodiac => SixtyCycle.EarthBranch.GetZodiac();

        /// <summary>
        /// 五行
        /// </summary>
        public RabByungElement Element => RabByungElement.FromIndex(SixtyCycle.HeavenStem.Element.Index);

        /// <summary>
        /// 名称
        /// </summary>
        /// <returns>名称</returns>
        public override string GetName()
        {
            const string digits = "零一二三四五六七八九";
            var n = RabByungIndex + 1;
            var s = n > 99 ? digits[n / 100] + "百" : "";
            n %= 100;
            string middle;
            if (n == 0)
            {
                middle = s;
            }
            else if (n < 10)
            {
                middle = s + (s.Length == 0 ? "" : "零") + digits[n];
            }
            else
            {
                var tens = n < 20 ? (s.Length == 0 ? "" : "一") : digits[n / 10].ToString();
                var units = n % 10 > 0 ? digits[n % 10].ToString() : "";
                middle = $"{s}{tens}十{units}";
            }

            return $"第{middle}饶迥{Element}{Zodiac}年";
        }

        /// <summary>
        /// 推移
        /// </summary>
        /// <param name="n">推移年数</param>
        /// <returns>推移后的藏历年</returns>
        public new RabByungYear Next(int n)
        {
            return new RabByungYear(Year + n);
        }

        /// <summary>
        /// 闰月，1代表闰1月，0代表无闰月
        /// </summary>
        public override int LeapMonth
        {
            get
            {
                var y = 1;
                var m = 4;
                var t = 1;
                while (y < Year)
                {
                    var i = m + 31 + t;
                    y += 2;
                    m = i - 23;
                    if (i > 35)
                    {
                        y += 1;
                        m -= 12;
                    }

                    t = 1 - t;
                }

                return y == Year ? m : 0;
            }
        }

        /// <summary>
        /// 转公历年
        /// </summary>
        /// <returns>公历年</returns>
        public SolarYear GetSolarYear()
        {
            return SolarYear.FromYear(Year);
        }

        /// <summary>
        /// 首月
        /// </summary>
        public RabByungMonth FirstMonth => new RabByungMonth(Year, 1);

        /// <summary>
        /// 月份列表
        /// </summary>
        public List<RabByungMonth> Months
        {
            get
            {
                var leapMonth = LeapMonth;
                var l = new List<RabByungMonth>(MonthCount);
                for (var i = 1; i < 13; i++)
                {
                    l.Add(new RabByungMonth(Year, i));
                    if (i == leapMonth)
                    {
                        l.Add(new RabByungMonth(Year, -i));
                    }
                }

                return l;
            }
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="rabByungIndex">饶迥(胜生周)序号，从0开始</param>
        /// <param name="sixtyCycle">干支</param>
        public static RabByungYear FromSixtyCycle(int rabByungIndex, SixtyCycle sixtyCycle)
        {
            return new RabByungYear(1024 + rabByungIndex * 60 + sixtyCycle.Index);
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="rabByungIndex">饶迥(胜生周)序号，从0开始</param>
        /// <param name="element">藏历五行</param>
        /// <param name="zodiac">生肖</param>
        public static RabByungYear FromElementZodiac(int rabByungIndex, RabByungElement element, Zodiac zodiac)
        {
            return FromSixtyCycle(rabByungIndex,
                SixtyCycle.FromIndex(6 * (element.Index * 2 + zodiac.Index % 2) - 5 * zodiac.Index));
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">年</param>
        public static RabByungYear FromYear(int year)
        {
            return new RabByungYear(year);
        }
    }
}
