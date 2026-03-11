using InventorySystem.Data;
using UnityEngine;
using UnityEngine.UI;

namespace InventorySystem.UI
{
    /// <summary>
    /// 单个背包网格槽位的表现层更新与数据索引桥接（逻辑主导类型）。
    /// </summary>
    public class SlotUI : MonoBehaviour
    {
        #region Public Methods

        /// <summary>
        /// 接收底层数据以刷新当前槽位的图文视效表现状况。
        /// </summary>
        public void SlotVisualUpdate(ItemSlot slotData, ItemData itemConfig)
        {
            m_currentSlotIndex = transform.GetSiblingIndex();

            if (slotData == null || slotData.IsEmptyCheck() || itemConfig == null)
            {
                m_iconImage.sprite = null;
                m_iconImage.enabled = false;
                m_amountText.text = string.Empty;
            }
            else
            {
                m_iconImage.sprite = itemConfig.m_icon;
                m_iconImage.enabled = true;
                m_amountText.text = slotData.m_amount > 1 ? slotData.m_amount.ToString() : string.Empty;
            }
        }

        #endregion

        #region Properties

        /// <summary>
        /// 获取当前槽位自身在父节点网格中的绝对索引位置数值。
        /// </summary>
        public int CurrentSlotIndex { get { return m_currentSlotIndex; } }

        #endregion

        #region Fields

        /// <summary>
        /// 用于展示物品图形像素的主体组件引用配置。
        /// </summary>
        [SerializeField] private Image m_iconImage;

        /// <summary>
        /// 用于展示物品当前持有叠加数量的文本组件引用配置。
        /// </summary>
        [SerializeField] private Text m_amountText;
        
        /// <summary>
        /// 内部记录此实体对应的列表绝对下标存根。
        /// </summary>
        private int m_currentSlotIndex = -1;

        #endregion
    }
}
