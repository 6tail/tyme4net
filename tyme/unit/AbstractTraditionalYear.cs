using System;
using tyme.culture;
using tyme.culture.star.nine;
using tyme.sixtycycle;

namespace tyme.unit
{
    /// <summary>
    /// 传统年抽象
    /// </summary>
    public abstract class AbstractTraditionalYear : AbstractYear
    {
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="year">年</param>
        protected AbstractTraditionalYear(int year) : base(year)
        {
        }

        /// <summary>
        /// 干支
        /// </summary>
        public SixtyCycle SixtyCycle => SixtyCycle.FromIndex(Year - 4);

        /// <summary>
        /// 运
        /// </summary>
        public Twenty Twenty => Twenty.FromIndex((int)Math.Floor((Year - 1864) / 20D));

        /// <summary>
        /// 九星
        /// </summary>
        public NineStar NineStar => NineStar.FromIndex(63 + Twenty.Sixty.Index * 3 - SixtyCycle.Index);

        /// <summary>
        /// 太岁方位
        /// </summary>
        public Direction JupiterDirection =>
            Direction.FromIndex(new[] { 0, 7, 7, 2, 3, 3, 8, 1, 1, 6, 0, 0 }[SixtyCycle.EarthBranch.Index]);
    }
}
