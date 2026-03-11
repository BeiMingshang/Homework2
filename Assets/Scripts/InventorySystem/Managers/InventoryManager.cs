using System.Collections.Generic;
using System.Linq;
using InventorySystem.Data;
using UnityEngine;

namespace InventorySystem.Managers
{
    /// <summary>
    /// 背包核心逻辑控制与状态管理中枢（逻辑主导类型）。
    /// 提供添加、移除、整理等所有基础数据变动支持。
    /// </summary>
    public class InventoryManager : MonoBehaviour
    {
        #region Public Methods

        /// <summary>
        /// 执行背包数据初次装载构建。
        /// </summary>
        public void InventoryDataInit()
        {
            if (InventorySaveManager.Instance != null)
            {
                m_inventoryData = InventorySaveManager.Instance.InventoryDataLoad();
            }
            else
            {
                m_inventoryData = new InventoryData();
            }

            InventorySlotsEnsure();
        }

        /// <summary>
        /// 执行当前背包状态同步持久保存化动作。
        /// </summary>
        public void InventoryDataSave()
        {
            if (InventorySaveManager.Instance != null && m_inventoryData != null)
            {
                InventorySaveManager.Instance.InventoryDataSave(m_inventoryData);
            }
        }

        /// <summary>
        /// 尝试往背包内存储指定物品数据对象和固定数量值。
        /// </summary>
        public bool ItemStoreAdd(ItemData itemDataToAdd, int amountToAdd)
        {
            if (itemDataToAdd == null || amountToAdd <= 0) return false;

            int amountRemaining = amountToAdd;

            // 1. 尝试找到已经存在且未满的相同物品槽位处理叠加策略
            for (int i = 0; i < m_inventoryData.m_slots.Count; i++)
            {
                var slot = m_inventoryData.m_slots[i];
                if (slot.m_itemId == itemDataToAdd.m_itemId && slot.m_amount < itemDataToAdd.m_maxStack)
                {
                    int spaceLeft = itemDataToAdd.m_maxStack - slot.m_amount;
                    if (amountRemaining <= spaceLeft)
                    {
                        slot.m_amount += amountRemaining;
                        EventOnInventoryDataUpdate?.Invoke();
                        return true;
                    }
                    else
                    {
                        slot.m_amount += spaceLeft;
                        amountRemaining -= spaceLeft;
                    }
                }
            }

            // 2. 如果还有剩余无法叠加完毕的，尝试寻找完全为空的槽位创建新生
            for (int i = 0; i < m_inventoryData.m_slots.Count; i++)
            {
                var slot = m_inventoryData.m_slots[i];
                if (slot.IsEmptyCheck())
                {
                    slot.m_itemId = itemDataToAdd.m_itemId;
                    if (amountRemaining <= itemDataToAdd.m_maxStack)
                    {
                        slot.m_amount = amountRemaining;
                        EventOnInventoryDataUpdate?.Invoke();
                        return true;
                    }
                    else
                    {
                        slot.m_amount = itemDataToAdd.m_maxStack;
                        amountRemaining -= itemDataToAdd.m_maxStack;
                    }
                }
            }

            EventOnInventoryDataUpdate?.Invoke();
            return amountRemaining == 0;
        }

        /// <summary>
        /// 指定索引位置槽位移除一定数量的当前存放物。
        /// </summary>
        public void ItemStoreRemove(int slotIndex, int amountToRemove)
        {
            if (slotIndex < 0 || slotIndex >= m_inventoryData.m_slots.Count) return;

            var slot = m_inventoryData.m_slots[slotIndex];
            if (slot.IsEmptyCheck()) return;

            slot.m_amount -= amountToRemove;
            if (slot.m_amount <= 0)
            {
                slot.SlotDataClear();
            }

            EventOnInventoryDataUpdate?.Invoke();
        }

        /// <summary>
        /// 执行同等网格内两个物品位置互相调换事件（用于UI上拖拽落点处理）。
        /// </summary>
        public void InventoryGridSwap(int sourceIndex, int targetIndex)
        {
            if (sourceIndex < 0 || sourceIndex >= m_inventoryData.m_slots.Count ||
                targetIndex < 0 || targetIndex >= m_inventoryData.m_slots.Count) return;

            var sourceSlot = m_inventoryData.m_slots[sourceIndex];
            var targetSlot = m_inventoryData.m_slots[targetIndex];

            // 纯数据交换互换处理
            int tempId = sourceSlot.m_itemId;
            int tempAmount = sourceSlot.m_amount;

            sourceSlot.m_itemId = targetSlot.m_itemId;
            sourceSlot.m_amount = targetSlot.m_amount;

            targetSlot.m_itemId = tempId;
            targetSlot.m_amount = tempAmount;

            EventOnInventoryDataUpdate?.Invoke();
        }

        /// <summary>
        /// 清空整个背包承载框架层的所有配置和数量。
        /// </summary>
        public void InventoryCapacityClear()
        {
            if (m_inventoryData == null) return;
            foreach (var slot in m_inventoryData.m_slots)
            {
                slot.SlotDataClear();
            }
            EventOnInventoryDataUpdate?.Invoke();
        }

        /// <summary>
        /// 触发背包内现有槽位按照物品ID数字大小规则完全重新排序整理逻辑。
        /// </summary>
        public void InventoryGridSortById()
        {
            if (m_inventoryData == null) return;
            var validItems = m_inventoryData.m_slots.Where(s => !s.IsEmptyCheck()).OrderBy(s => s.m_itemId).ToList();
            InventorySortApply(validItems);
        }

        /// <summary>
        /// 触发背包重新按照物品类别枚举规则排序整理逻辑。外部传入所有已知数据库字典用于反向检索对比。
        /// </summary>
        public void InventoryGridSortByType(Dictionary<int, ItemData> itemDatabase)
        {
            if (m_inventoryData == null) return;
            var validItems = m_inventoryData.m_slots.Where(s => !s.IsEmptyCheck()).ToList();
            
            // 设定根据类型排序并且同类型按ID次级排序
            validItems.Sort((a, b) =>
            {
                ItemData dataA = itemDatabase.ContainsKey(a.m_itemId) ? itemDatabase[a.m_itemId] : null;
                ItemData dataB = itemDatabase.ContainsKey(b.m_itemId) ? itemDatabase[b.m_itemId] : null;

                if (dataA == null && dataB == null) return 0;
                if (dataA == null) return 1;
                if (dataB == null) return -1;

                int typeComparison = dataA.m_itemType.CompareTo(dataB.m_itemType);
                if (typeComparison != 0) return typeComparison;

                return a.m_itemId.CompareTo(b.m_itemId);
            });

            InventorySortApply(validItems);
        }

        /// <summary>
        /// 生命周期方法。
        /// </summary>
        public void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 内部隐式检查并补充足够空槽结构，确保插槽列表大小至少抵消配置中限定的最高容量值。
        /// </summary>
        private void InventorySlotsEnsure()
        {
            if (m_inventoryData == null) return;
            while (m_inventoryData.m_slots.Count < m_inventoryData.m_capacity)
            {
                m_inventoryData.m_slots.Add(new ItemSlot());
            }
        }

        /// <summary>
        /// 内部执行全新排列好的重组列表至原底层存货数据的逐层覆盖覆写操作。
        /// </summary>
        private void InventorySortApply(List<ItemSlot> sortedList)
        {
            // 在修改现有引用之前将其内容清理干净防止残留
            for (int i = 0; i < m_inventoryData.m_slots.Count; i++)
            {
                m_inventoryData.m_slots[i].SlotDataClear();
            }

            for (int i = 0; i < sortedList.Count; i++)
            {
                m_inventoryData.m_slots[i].m_itemId = sortedList[i].m_itemId;
                m_inventoryData.m_slots[i].m_amount = sortedList[i].m_amount;
            }

            EventOnInventoryDataUpdate?.Invoke();
        }

        #endregion

        #region Events

        /// <summary>
        /// 当背包主干数据发生添加、移除、排序或交换等任意改变时向所有表现层挂载方抛出的同步提醒公共事件广播。
        /// </summary>
        public event System.Action EventOnInventoryDataUpdate;

        #endregion

        #region Properties

        /// <summary>
        /// 暴露出单例模式实例引用对象获取口（简化引用结构）。
        /// </summary>
        public static InventoryManager Instance { get; private set; }

        /// <summary>
        /// 暴露出内部当前背包实际引用缓存状态的只读对外查询层访问权。
        /// </summary>
        public InventoryData CurrentInventoryData { get { return m_inventoryData; } }

        #endregion

        #region Fields

        /// <summary>
        /// 底层实时承载着的持久化背包全生命周期数据存根控制实例。
        /// </summary>
        private InventoryData m_inventoryData;

        #endregion
    }
}
