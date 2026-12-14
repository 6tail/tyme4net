using System;
using System.Collections.Generic;
using tyme.unit;

namespace tyme.sixtycycle
{
    /// <summary>
    /// 干支年
    /// </summary>
    public class SixtyCycleYear : AbstractTraditionalYear
    {

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">年</param>
        /// <exception cref="ArgumentException"></exception>
        public SixtyCycleYear(int year) : base(year)
        {
            ValidateRange(year, -1, 9999, "sixty cycle year");
        }

        /// <summary>
        /// 从年初始化
        /// </summary>
        /// <param name="year">年，支持-1到9999年</param>
        /// <returns>干支年</returns>
        public static SixtyCycleYear FromYear(int year)
        {
            return new SixtyCycleYear(year);
        }

        /// <summary>
        /// 名称
        /// </summary>
        /// <returns>名称</returns>
        public override string GetName()
        {
            return SixtyCycle + "年";
        }

        /// <summary>
        /// 推移
        /// </summary>
        /// <param name="n">推移步数</param>
        /// <returns>推移后的年</returns>
        public new SixtyCycleYear Next(int n)
        {
            return FromYear(Year + n);
        }

        /// <summary>
        /// 首月（五虎遁：甲己之年丙作首，乙庚之岁戊为头，丙辛必定寻庚起，丁壬壬位顺行流，若问戊癸何方发，甲寅之上好追求。）
        /// </summary>
        public SixtyCycleMonth FirstMonth => new SixtyCycleMonth(this, SixtyCycle.FromIndex(Year * 12 - 46));

        /// <summary>
        /// 月份列表
        /// </summary>
        public List<SixtyCycleMonth> Months
        {
            get
            {
                var l = new List<SixtyCycleMonth>(12);
                var m = FirstMonth;
                l.Add(m);
                for (var i = 1; i < 12; i++)
                {
                    l.Add(m.Next(i));
                }
                return l;
            }
        }
    }
}