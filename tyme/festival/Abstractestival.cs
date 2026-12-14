using tyme.evt;
using tyme.unit;

namespace tyme.festival
{
    /// <summary>
    /// 节日抽象
    /// </summary>
    public abstract class AbstractFestival : AbstractTyme
    {
        /// <summary>
        /// 索引
        /// </summary>
        public int Index { get; }

        /// <summary>
        /// 日
        /// </summary>
        public DayUnit Day { get; }

        /// <summary>
        /// 事件
        /// </summary>
        public Event Event { get; }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="index">索引</param>
        /// <param name="e">事件</param>
        /// <param name="day">日</param>
        public AbstractFestival(int index, Event e, DayUnit day)
        {
            Index = index;
            Event = e;
            Day = day;
        }

        /// <summary>
        /// 名称
        /// </summary>
        /// <returns>名称</returns>
        public override string GetName()
        {
            return Event.GetName();
        }

        /// <summary>
        /// 完整描述
        /// </summary>
        /// <returns>完整描述</returns>
        public override string ToString()
        {
            return $"{Day} {GetName()}";
        }

        /// <summary>
        /// 构建事件
        /// </summary>
        /// <param name="names">名称列表</param>
        /// <param name="data">数据</param>
        /// <param name="index">索引</param>
        /// <returns>事件</returns>
        protected static Event BuildEvent(string[] names, string data, int index)
        {
            if (index < 0 || index >= names.Length)
            {
                return null;
            }

            var start = index * 8;
            return new Event(names[index], "@" + data.Substring(start, 8));
        }
    }
}