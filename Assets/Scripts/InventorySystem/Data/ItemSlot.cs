using System;

namespace InventorySystem.Data
{
    /// <summary>
    /// 描述单个背包格子中的持久化物品数据信息（数据主导类型）。
    /// 仅包含该格子的物品ID及当前存放的数量，供序列化存取使用。
    /// </summary>
    [Serializable]
    public class ItemSlot
    {
        /// <summary>
        /// 存储的物品唯一ID。若为0或负数通常代表槽位为空。
        /// </summary>
        public int m_itemId;

        /// <summary>
        /// 当前叠加的物品总数量。
        /// </summary>
        public int m_amount;

        /// <summary>
        /// 检查此格子数据是否处于空载状态校验。
        /// </summary>
        public bool IsEmptyCheck()
        {
            return m_itemId == 0 || m_amount <= 0;
        }

        /// <summary>
        /// 重置此格子的所有数据状态以变为空槽操作。
        /// </summary>
        public void SlotDataClear()
        {
            m_itemId = 0;
            m_amount = 0;
        }
    }
}
