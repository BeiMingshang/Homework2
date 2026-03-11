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

        #region Private Methods

        /// <summary>
        /// 控制执行界面渐入展开画面的协程演算过程。
        /// </summary>
        private IEnumerator PanelFadeInCoroutine()
        {
            m_isAnimating = true;
            m_canvasGroup.gameObject.SetActive(true);
            m_canvasGroup.alpha = 0f;
            transform.localScale = Vector3.one * 0.8f;

            float duration = 0.25f;
            float time = 0f;

            while (time < duration)
            {
                time += Time.deltaTime;
                float t = time / duration;
                m_canvasGroup.alpha = Mathf.Lerp(0f, 1f, t);
                transform.localScale = Vector3.Lerp(Vector3.one * 0.8f, Vector3.one, t);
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
                m_canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
                transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 0.8f, t);
                yield return null;
            }

            m_canvasGroup.alpha = 0f;
            m_canvasGroup.gameObject.SetActive(false);
            m_isAnimating = false;
        }

        #endregion

        #region Fields

        /// <summary>
        /// 被用作统一处理面板透明度和屏蔽阻挡的总画布控制器。
        /// </summary>
        [SerializeField] private CanvasGroup m_canvasGroup;

        /// <summary>
        /// 已静态绑定铺设完成的下属所有格子UI控制端序列结构。
        /// </summary>
        [SerializeField] private List<SlotUI> m_slotList = new List<SlotUI>();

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
