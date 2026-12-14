using tyme.sixtycycle;
using tyme.solar;
using tyme.unit;

namespace tyme.culture.star.nine
{
    /// <summary>
    /// 九星
    /// </summary>
    public class NineStar : LoopTyme
    {
        /// <summary>
        /// 名称
        /// </summary>
        public static string[] Names =
        {
            "一", "二", "三", "四", "五", "六", "七", "八", "九"
        };
        
        /// <summary>
        /// 颜色
        /// </summary>
        public static string[] Colors =
        {
            "白", "黑", "碧", "绿", "黄", "白", "赤", "白", "紫"
        };

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="index">索引值</param>
        public NineStar(int index) : base(Names, index)
        {
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="name">名称</param>
        public NineStar(string name) : base(Names, name)
        {
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="index">索引值</param>
        public static NineStar FromIndex(int index)
        {
            return new NineStar(index);
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="name">名称</param>
        public static NineStar FromName(string name)
        {
            return new NineStar(name);
        }

        /// <summary>
        /// 由传统年和干支月初始化
        /// </summary>
        /// <param name="year">传统年</param>
        /// <param name="month">干支月</param>
        /// <returns>九星</returns>
        public static NineStar FromYm(AbstractTraditionalYear year, SixtyCycle month)
        {
            var index = month.EarthBranch.Index;
            if (index < 2)
            {
                index += 3;
            }

            return FromIndex(27 - year.SixtyCycle.EarthBranch.Index % 3 * 3 - index);
        }

        /// <summary>
        /// 由公历日、日干支和时辰索引初始化
        /// </summary>
        /// <param name="solarDay">公历日</param>
        /// <param name="daySixtyCycle">日干支</param>
        /// <param name="hourIndexInDay">时辰索引</param>
        /// <returns>九星</returns>
        public static NineStar FromHour(SolarDay solarDay, SixtyCycle daySixtyCycle, int hourIndexInDay)
        {
            var dongZhi = SolarTerm.FromIndex(solarDay.Year, 0);
            var earthBranchIndex = hourIndexInDay % 12;
            var index = 8 - 3 * (daySixtyCycle.EarthBranch.Index % 3);
            if (!solarDay.IsBefore(dongZhi.JulianDay.GetSolarDay()) && solarDay.IsBefore(dongZhi.Next(12).JulianDay.GetSolarDay()))
            {
                index = 8 + earthBranchIndex - index;
            }
            else
            {
                index -= earthBranchIndex;
            }

            return FromIndex(index);
        }

        /// <summary>
        /// 推移
        /// </summary>
        /// <param name="n">推移步数</param>
        /// <returns>推移后的九星</returns>
        public new NineStar Next(int n)
        {
            return FromIndex(NextIndex(n));
        }

        /// <summary>
        /// 颜色
        /// </summary>
        public string Color => Colors[Index];

        /// <summary>
        /// 五行
        /// </summary>
        public Element Element => Direction.GetElement();

        /// <summary>
        /// 北斗九星
        /// </summary>
        public Dipper Dipper => Dipper.FromIndex(Index);

        /// <summary>
        /// 方位
        /// </summary>
        public Direction Direction => Direction.FromIndex(Index);

        /// <summary>
        /// 完整描述
        /// </summary>
        /// <returns>完整描述</returns>
        public override string ToString()
        {
            return $"{GetName()}{Color}{Element}";
        }
    }
}