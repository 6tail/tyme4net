using tyme.solar;

namespace tyme.eightchar.provider.impl
{
    /// <summary>
    /// 元亨利贞的童限计算
    /// </summary>
    public class China95ChildLimitProvider : LunarSect2ChildLimitProvider
    {
        /// <inheritdoc />
        public override ChildLimitInfo GetInfo(SolarTime birthTime, SolarTerm term)
        {
            var t = Compute(birthTime, term);
            return Next(birthTime, t.Year, t.Month, t.Day, 0, 0, 0);
        }
    }
}
