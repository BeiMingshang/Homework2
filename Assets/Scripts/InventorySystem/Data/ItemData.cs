using UnityEngine;

namespace InventorySystem.Data
{
    /// <summary>
    /// 表示一个可配置的物品数据实体。
    /// 包含该物品在游戏内所有的基础属性和配置引用（数据主导类型）。
    /// </summary>
    [CreateAssetMenu(fileName = "ItemData", menuName = "Inventory/Item Data")]
    public class ItemData : ScriptableObject
    {
        /// <summary>
        /// 物品唯一ID。
        /// </summary>
        public int m_itemId;

        /// <summary>
        /// 物品显示名称。
        /// </summary>
        public string m_itemName;

        /// <summary>
        /// 物品类型枚举值。
        /// </summary>
        public ItemType m_itemType;

        /// <summary>
        /// 物品在UI上显示的图标图片引用。
        /// </summary>
        public Sprite m_icon;

        /// <summary>
        /// 物品在背包一个网格槽位中允许的最大堆叠数量。
        /// </summary>
        public int m_maxStack = 1;

        /// <summary>
        /// 物品所关联的场景模型预制体（可选引用）。
        /// </summary>
        public GameObject m_prefab;

        /// <summary>
        /// 鼠标悬停时显示的物品详情描述段落。
        /// </summary>
        [TextArea]
        public string m_description;
    }
}
