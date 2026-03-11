using InventorySystem.Managers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InventorySystem.UI
{
    /// <summary>
    /// 处理物品槽位底层元素的拖拽和放置落点接收交互（逻辑主导类型）。
    /// 采用"幽灵克隆"方案：真实Slot原地不动，拖拽时创建一个视觉副本跟随鼠标。
    /// </summary>
    public class DragDropManager : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
    {
        #region Public Methods

        public void OnBeginDrag(PointerEventData eventData)
        {
            // 禁用本体的射线检测，让鼠标可以穿透到目标槽位
            m_canvasGroup.blocksRaycasts = false;

            // 创建视觉幽灵副本
            m_ghostObj = new GameObject("DragGhost");
            m_ghostObj.transform.SetParent(transform.root, false);
            m_ghostObj.transform.SetAsLastSibling();
            m_ghostObj.transform.position = transform.position;

            var ghostRect = m_ghostObj.AddComponent<RectTransform>();
            ghostRect.sizeDelta = GetComponent<RectTransform>().rect.size;

            var itemIconRect = transform.Find("Icon");
            if (itemIconRect != null)
            {
                var itemIcon = itemIconRect.GetComponent<Image>();
                if (itemIcon != null && itemIcon.enabled && itemIcon.sprite != null)
                {
                    var ghostImg = m_ghostObj.AddComponent<Image>();
                    ghostImg.sprite = itemIcon.sprite;
                    ghostImg.color = new Color(1, 1, 1, 0.7f);
                    ghostImg.raycastTarget = false;
                }
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (m_ghostObj != null)
            {
                m_ghostObj.transform.position = Input.mousePosition;
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            // 销毁幽灵副本并恢复射线检测
            if (m_ghostObj != null)
            {
                Destroy(m_ghostObj);
                m_ghostObj = null;
            }
            m_canvasGroup.blocksRaycasts = true;
        }

        /// <summary>
        /// 框架原生接口回调：被其他拖拽组件释放停留覆盖在本组件上域时促发。
        /// </summary>
        public void OnDrop(PointerEventData eventData)
        {
            var droppedObj = eventData.pointerDrag;
            if (droppedObj == null) return;

            var sourceDrag = droppedObj.GetComponent<DragDropManager>();
            if (sourceDrag == null) return;

            int srcIndex = sourceDrag.m_cachedSlotIndex;
            int dstIndex = m_cachedSlotIndex;

            if (srcIndex >= 0 && dstIndex >= 0 && srcIndex != dstIndex)
            {
                // 尝试找到场景里的 InventoryTest 获取物品数据库，以便支持相同的物品堆叠合并
                var testComp = FindObjectOfType<InventoryTest>();
                var db = testComp != null ? testComp.ItemDatabase : null;
                
                InventoryManager.Instance.InventoryGridSwap(srcIndex, dstIndex, db);
            }
        }

        #endregion

        #region Private Methods

        private void Awake()
        {
            m_canvasGroup = GetComponent<CanvasGroup>();
            if (m_canvasGroup == null)
                m_canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        private void Start()
        {
            // 在 Start 里缓存稳定索引（所有槽位添加完毕后）
            m_cachedSlotIndex = transform.GetSiblingIndex();
        }

        #endregion

        #region Fields

        /// <summary>
        /// 拖拽中创建的视觉幽灵副本引用。
        /// </summary>
        private GameObject m_ghostObj;

        /// <summary>
        /// 提供给拖拽中禁用射线穿透使用的本层渲染透明组件。
        /// </summary>
        private CanvasGroup m_canvasGroup;

        /// <summary>
        /// 在 Start 时缓存本槽位在父节点中的稳定索引（拖拽过程中 SetParent 会破坏实时索引）。
        /// </summary>
        public int m_cachedSlotIndex = -1;

        #endregion
    }
}
