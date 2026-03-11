using InventorySystem.Managers;
using InventorySystem.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InventorySystem.UI
{
    /// <summary>
    /// 单个背包网格槽位的表现层更新与数据索引桥接（逻辑主导类型）。
    /// </summary>
    public class SlotUI : MonoBehaviour, IPointerDownHandler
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

        /// <summary>
        /// 框架原生接口回调：当鼠标按下本槽位时触发。
        /// 捕捉右键点击以触发物品分拆逻辑，避开与拖拽Click事件冲突。
        /// </summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                InventoryManager.Instance.ItemStoreSplit(m_currentSlotIndex);
            }
        }

        #endregion

        #region Unity Methods

        private void Awake()
        {
            // 自动从子物体查找图标和数量文本组件
            var iconTrans = transform.Find("Icon");
            if (iconTrans != null) m_iconImage = iconTrans.GetComponent<Image>();

            var textTrans = transform.Find("AmountText");
            if (textTrans != null) m_amountText = textTrans.GetComponent<Text>();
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
        private Image m_iconImage;

        /// <summary>
        /// 用于展示物品当前持有叠加数量的文本组件引用配置。
        /// </summary>
        private Text m_amountText;
        
        /// <summary>
        /// 内部记录此实体对应的列表绝对下标存根。
        /// </summary>
        private int m_currentSlotIndex = -1;

        #endregion
    }
}
