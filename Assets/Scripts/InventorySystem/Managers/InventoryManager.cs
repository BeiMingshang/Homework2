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
        /// 强制从本地持久化文件重新加载数据并触发全局刷新事件。
        /// </summary>
        public void InventoryDataForceLoad()
        {
            InventoryDataInit();
            EventOnInventoryDataUpdate?.Invoke();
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
        /// 将指定槽位的可堆叠物品对半拆分并转移到一个新的空槽位。
        /// </summary>
        public void ItemStoreSplit(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= m_inventoryData.m_slots.Count) return;

            var slot = m_inventoryData.m_slots[slotIndex];
            if (slot.IsEmptyCheck() || slot.m_amount <= 1) return;

            int splitAmount = slot.m_amount / 2;

            // 找一个空槽放拆分开的数量
            for (int i = 0; i < m_inventoryData.m_slots.Count; i++)
            {
                if (m_inventoryData.m_slots[i].IsEmptyCheck())
                {
                    m_inventoryData.m_slots[i].m_itemId = slot.m_itemId;
                    m_inventoryData.m_slots[i].m_amount = splitAmount;
                    
                    slot.m_amount -= splitAmount;
                    EventOnInventoryDataUpdate?.Invoke();
                    return;
                }
            }
             // 如果没空槽就静默失败，不报错
        }

        /// <summary>
        /// 执行同等网格内两个物品位置的拖拽放置处理。
        /// 如果目标物品与自身ID相同且未达堆叠上限，则执行合并逻辑；否则互换位置。
        /// </summary>
        public void InventoryGridSwap(int sourceIndex, int targetIndex, Dictionary<int, ItemData> itemDatabase = null)
        {
            if (sourceIndex < 0 || sourceIndex >= m_inventoryData.m_slots.Count ||
                targetIndex < 0 || targetIndex >= m_inventoryData.m_slots.Count) return;

            var sourceSlot = m_inventoryData.m_slots[sourceIndex];
            var targetSlot = m_inventoryData.m_slots[targetIndex];

            // 1. 如果目标是相同物品，并且有数据库支持，尝试合并堆叠
            if (itemDatabase != null && !targetSlot.IsEmptyCheck() && sourceSlot.m_itemId == targetSlot.m_itemId)
            {
                if (itemDatabase.TryGetValue(targetSlot.m_itemId, out var itemConfig))
                {
                    int spaceLeft = itemConfig.m_maxStack - targetSlot.m_amount;
                    if (spaceLeft > 0)
                    {
                        // 计算能移动多少过去
                        int amountToMove = Mathf.Min(sourceSlot.m_amount, spaceLeft);
                        targetSlot.m_amount += amountToMove;
                        sourceSlot.m_amount -= amountToMove;

                        // 如果源槽位被彻底搬空，则清空源数据
                        if (sourceSlot.m_amount <= 0)
                        {
                            sourceSlot.SlotDataClear();
                        }
                        EventOnInventoryDataUpdate?.Invoke();
                        return; // 合并完成，直接返回
                    }
                }
            }

            // 2. 否则，执行常规的互相位置调换（纯数据交换）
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
        /// 会自动合并同类可堆叠物品。
        /// </summary>
        public void InventoryGridSortById(Dictionary<int, ItemData> itemDatabase)
        {
            if (m_inventoryData == null) return;
            var validItems = m_inventoryData.m_slots.Where(s => !s.IsEmptyCheck()).OrderBy(s => s.m_itemId).ToList();
            InventorySortPackAndApply(validItems, itemDatabase);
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

            InventorySortPackAndApply(validItems, itemDatabase);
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
        /// 内部执行：先尝试将同类物品合并堆叠，然后将排列好的重组列表覆写到原底层数据中。
        /// </summary>
        private void InventorySortPackAndApply(List<ItemSlot> sortedList, Dictionary<int, ItemData> itemDatabase)
        {
            var packedSnapshot = new List<(int id, int amount)>();

            // 1. 合并堆叠
            foreach (var slot in sortedList)
            {
                int remaining = slot.m_amount;
                int maxStack = 1;
                
                if (itemDatabase != null && itemDatabase.TryGetValue(slot.m_itemId, out var data))
                {
                    maxStack = data.m_maxStack;
                }

                // 尝试塞入已知但未满的同类堆叠中
                for (int i = 0; i < packedSnapshot.Count; i++)
                {
                    var packed = packedSnapshot[i];
                    if (packed.id == slot.m_itemId && packed.amount < maxStack)
                    {
                        int space = maxStack - packed.amount;
                        if (remaining <= space)
                        {
                            packedSnapshot[i] = (packed.id, packed.amount + remaining);
                            remaining = 0;
                            break;
                        }
                        else
                        {
                            packedSnapshot[i] = (packed.id, maxStack);
                            remaining -= space;
                        }
                    }
                }

                // 如果还有剩余，开新格子
                while (remaining > 0)
                {
                    if (remaining <= maxStack)
                    {
                        packedSnapshot.Add((slot.m_itemId, remaining));
                        remaining = 0;
                    }
                    else
                    {
                        packedSnapshot.Add((slot.m_itemId, maxStack));
                        remaining -= maxStack;
                    }
                }
            }

            // 2. 清空所有槽位
            for (int i = 0; i < m_inventoryData.m_slots.Count; i++)
            {
                m_inventoryData.m_slots[i].SlotDataClear();
            }

            // 3. 将快照重写回前几个槽位
            for (int i = 0; i < packedSnapshot.Count; i++)
            {
                if (i < m_inventoryData.m_slots.Count)
                {
                    m_inventoryData.m_slots[i].m_itemId = packedSnapshot[i].id;
                    m_inventoryData.m_slots[i].m_amount = packedSnapshot[i].amount;
                }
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
