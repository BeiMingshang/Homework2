using System;
using System.Collections.Generic;
using UnityEngine;

namespace InventorySystem.Data
{
    /// <summary>
    /// 背包持久层根数据实体（数据主导类型）。
    /// 包含所有的背包槽位列表记录及总容量配置，负责跨界存储自身的容量和状态。
    /// </summary>
    [Serializable]
    public class InventoryData : ISerializationCallbackReceiver
    {
        /// <summary>
        /// 持久化保存的网格插槽数据列表集合。
        /// </summary>
        public List<ItemSlot> m_slots = new List<ItemSlot>();

        /// <summary>
        /// 当前背包限定支持存放的总体槽位容量上限配置数值。
        /// </summary>
        public int m_capacity = 20;

        /// <summary>
        /// 实现序列化准备保存前的回调处理操作（Unity原生反序列化接口方法）。
        /// </summary>
        public void OnBeforeSerialize()
        {
            // 保存前处理
            Debug.Log("Saving inventory data...");
        }

        /// <summary>
        /// 实现反序列化完成后的回调处理操作（Unity原生反序列化接口方法）。
        /// </summary>
        public void OnAfterDeserialize()
        {
            // 加载后处理
            Debug.Log("Inventory data loaded");
        }
    }
}
