using InventorySystem.Managers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace InventorySystem.UI
{
    /// <summary>
    /// 处理物品槽位底层元素的拖拽和放置落点接收交互（逻辑主导类型）。
    /// 默认挂载配合在Slot物理预制体上层处理拦截。
    /// </summary>
    public class DragDropManager : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
    {
        #region Public Methods

        /// <summary>
        /// 框架原生接口回调：当物理拖拽最初被发起时触发。
        /// </summary>
        public void OnBeginDrag(PointerEventData eventData)
        {
            m_originalParent = transform.parent;
            m_originalPosition = transform.position;

            // 临时将当前拖拽的UI层级提升至最高层级（防遮挡）
            transform.SetParent(transform.root);
            transform.SetAsLastSibling();

            // 主动禁用自身碰撞检测防止阻隔下方目标槽位的识别
            if (m_canvasGroup != null)
            {
                m_canvasGroup.blocksRaycasts = false;
            }
        }

        /// <summary>
        /// 框架原生接口回调：于推移途中根据鼠标更新当前实物贴图空间坐标。
        /// </summary>
        public void OnDrag(PointerEventData eventData)
        {
            transform.position = Input.mousePosition;
        }

        /// <summary>
        /// 框架原生接口回调：不管是否投送进可及区域都重置强制物归原主。
        /// </summary>
        public void OnEndDrag(PointerEventData eventData)
        {
            // 复原固化的从属和表现位置状态
            transform.SetParent(m_originalParent);
            transform.position = m_originalPosition;

            // 重新开启交互遮挡
            if (m_canvasGroup != null)
            {
                m_canvasGroup.blocksRaycasts = true;
            }
        }

        /// <summary>
        /// 框架原生接口回调：被其他拖拽组件释放停留覆盖在本组件上域时促发。
        /// </summary>
        public void OnDrop(PointerEventData eventData)
        {
            var droppedObj = eventData.pointerDrag;
            if (droppedObj != null)
            {
                var targetSlot = GetComponent<SlotUI>();
                var sourceDrag = droppedObj.GetComponent<DragDropManager>();
                var sourceSlot = droppedObj.GetComponent<SlotUI>();

                if (sourceDrag != null && sourceSlot != null && targetSlot != null)
                {
                    // 递交跨越交换位置业务指令
                    int srcIndex = sourceSlot.CurrentSlotIndex;
                    int targetIndex = targetSlot.CurrentSlotIndex;

                    InventoryManager.Instance.InventoryGridSwap(srcIndex, targetIndex);
                }
            }
        }

        #endregion
        
        #region Private Methods

        /// <summary>
        /// 生命周期方法：预先抓取必要的 CanvasGroup 控制权件。
        /// </summary>
        private void Awake()
        {
            m_canvasGroup = GetComponent<CanvasGroup>();
            if (m_canvasGroup == null)
            {
                m_canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        #endregion

        #region Fields

        /// <summary>
        /// 记录被拖拽转移发生前所归属记录的父节点。
        /// </summary>
        private Transform m_originalParent;

        /// <summary>
        /// 记录被拖拽转移发生前自身绝对本地静止位置值。
        /// </summary>
        private Vector3 m_originalPosition;

        /// <summary>
        /// 提供给拖拽中禁用射线穿透使用的本层渲染透明组件。
        /// </summary>
        private CanvasGroup m_canvasGroup;

        #endregion
    }
}
