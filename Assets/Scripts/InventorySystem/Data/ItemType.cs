namespace InventorySystem.Data
{
    /// <summary>
    /// 定义了游戏中所有可能的物品分类类型。
    /// 可以使用于背包或仓库的排序及逻辑整理。
    /// </summary>
    public enum ItemType
    {
        /// <summary> 武器 </summary>
        Weapon,

        /// <summary> 防具 </summary>
        Armor,

        /// <summary> 消耗品 </summary>
        Consumable,

        /// <summary> 材料 </summary>
        Material,

        /// <summary> 杂项 </summary>
        Misc
    }
}
