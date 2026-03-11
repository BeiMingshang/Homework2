using System.Collections;
using System.Collections.Generic;
using InventorySystem.Data;
using InventorySystem.Managers;
using UnityEngine;

namespace InventorySystem.UI
{
    /// <summary>
    /// 背包主面板界面的生命周期和表现过渡控制（逻辑主导类型）。
    /// 本层监听实际数据变更并全屏同步刷新各个局部组件状态。
    /// </summary>
    public class InventoryUI : MonoBehaviour
    {
        #region Public Methods

        /// <summary>
        /// 触发背包主界面的开关展开与收敛折叠过场演绎。
        /// </summary>
        public void PanelToggle()
        {
            if (m_isAnimating) return;

            m_isOpen = !m_isOpen;
            if (m_isOpen)
            {
                StartCoroutine(PanelFadeInCoroutine());
            }
            else
            {
                StartCoroutine(PanelFadeOutCoroutine());
            }
        }

        /// <summary>
        /// 依据最新中枢数据全量刷新重建一遍可视化的所有槽位元素。
        /// </summary>
        public void InventoryGridRefresh(Dictionary<int, ItemData> itemDatabase)
        {
            var data = InventoryManager.Instance.CurrentInventoryData;
            if (data == null) return;

            for (int i = 0; i < data.m_slots.Count; i++)
            {
                if (i < m_slotList.Count)
                {
                    var slotData = data.m_slots[i];
                    ItemData config = null;
                    if (itemDatabase.ContainsKey(slotData.m_itemId))
                    {
                        config = itemDatabase[slotData.m_itemId];
                    }

                    m_slotList[i].SlotVisualUpdate(slotData, config);
                    
                    var tooltip = m_slotList[i].GetComponent<TooltipManager>();
                    if (tooltip != null)
                    {
                        tooltip.TooltipContentSet(config);
                    }
                }
            }
        }

        #endregion

        #region Unity Methods

        /// <summary>
        /// 运行时自动查找当前物体上的 CanvasGroup 并收集子层所有槽位。
        /// </summary>
        private void Awake()
        {
            // 自动查找同一 GameObject 上的 CanvasGroup
            m_canvasGroup = GetComponent<CanvasGroup>();
            if (m_canvasGroup == null)
                m_canvasGroup = gameObject.AddComponent<CanvasGroup>();

            // 初始状态：隐藏，不阵射，不可交互〔和 SetActive(false) 等效但 GameObject 保持活跃〕
            m_canvasGroup.alpha = 0f;
            m_canvasGroup.blocksRaycasts = false;
            m_canvasGroup.interactable = false;

            // 自动收集所有子层中的 SlotUI 组件
            m_slotList.Clear();
            m_slotList.AddRange(GetComponentsInChildren<SlotUI>(true));
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 控制执行界面渐入展开画面的协程演算过程。
        /// </summary>
        private IEnumerator PanelFadeInCoroutine()
        {
            m_isAnimating = true;

            // 先开启交互，然后渐入
            m_canvasGroup.blocksRaycasts = true;
            m_canvasGroup.interactable = true;
            m_canvasGroup.alpha = 0f;
            transform.localScale = Vector3.one * 0.85f;

            float duration = 0.25f;
            float time = 0f;
            while (time < duration)
            {
                time += Time.deltaTime;
                float t = time / duration;
                // 平滑缓动
                t = t * t * (3f - 2f * t);
                m_canvasGroup.alpha = Mathf.Lerp(0f, 1f, t);
                transform.localScale = Vector3.Lerp(Vector3.one * 0.85f, Vector3.one, t);
                yield return null;
            }

            m_canvasGroup.alpha = 1f;
            transform.localScale = Vector3.one;
            m_isAnimating = false;
        }

        /// <summary>
        /// 控制执行界面淡出缩影画面的协程演算过程。
        /// </summary>
        private IEnumerator PanelFadeOutCoroutine()
        {
            m_isAnimating = true;

            float duration = 0.2f;
            float time = 0f;
            while (time < duration)
            {
                time += Time.deltaTime;
                float t = time / duration;
                t = t * t * (3f - 2f * t);
                m_canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
                transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 0.85f, t);
                yield return null;
            }

            m_canvasGroup.alpha = 0f;
            transform.localScale = Vector3.one;
            // 不调用 SetActive(false)，用 blocksRaycasts 和 interactable 控制交互
            m_canvasGroup.blocksRaycasts = false;
            m_canvasGroup.interactable = false;
            m_isAnimating = false;
        }

        #endregion

        #region Fields

        /// <summary>
        /// 被用作统一处理面板透明度和屏蔽阻挡的总画布控制器。
        /// </summary>
        private CanvasGroup m_canvasGroup;

        /// <summary>
        /// 已静态绑定铺设完成的下属所有格子UI控制端序列结构。
        /// </summary>
        private List<SlotUI> m_slotList = new List<SlotUI>();

        /// <summary>
        /// 是否正在展示背包层逻辑开关段落锁定旗标。
        /// </summary>
        private bool m_isOpen = false;

        /// <summary>
        /// 是否处于无法打断的动态渐变演算逻辑锁定旗标。
        /// </summary>
        private bool m_isAnimating = false;

        #endregion
    }
}
