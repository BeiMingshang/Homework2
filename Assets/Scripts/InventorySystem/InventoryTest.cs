using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using InventorySystem.Data;
using InventorySystem.Managers;
using InventorySystem.UI;

namespace InventorySystem
{
    /// <summary>
    /// 背包系统的基础运行测试脚本（逻辑主导类型）。
    /// </summary>
    public class InventoryTest : MonoBehaviour
    {
        #region Unity Methods

        private Text m_detailTitleText;
        private Text m_detailDescText;

        private void Start()
        {
            // 构建物品数据库
            foreach (var item in m_testItems)
            {
                if (item != null)
                {
                    m_itemDatabase[item.m_itemId] = item;
                }
            }

            // 初始化背包
            InventoryManager.Instance.InventoryDataInit();

            // 监听数据变化 → 刷新 UI
            InventoryManager.Instance.EventOnInventoryDataUpdate += OnEventInventoryDataUpdate;

            // 刷新一次 UI
            if (m_inventoryUI != null)
            {
                m_inventoryUI.InventoryGridRefresh(m_itemDatabase);

                // 尝试自动绑定新版生成器创建的功能按钮
                Transform btnGroup = m_inventoryUI.transform.Find("ButtonGroup");
                if (btnGroup != null)
                {
                    LFButtonBind(btnGroup, "Btn_SortID", OnClickSortById);
                    LFButtonBind(btnGroup, "Btn_SortType", OnClickSortByType);
                    LFButtonBind(btnGroup, "Btn_Clear", OnClickClear);
                    LFButtonBind(btnGroup, "Btn_Random", OnClickRandom);
                    LFButtonBind(btnGroup, "Btn_Save", OnClickSave);
                    LFButtonBind(btnGroup, "Btn_Load", OnClickLoad);
                }
            }

            // 自动查找共享 Tooltip 面板并绑定到所有槽位的 TooltipManager
            TooltipAutoWire();
        }

        private void LFButtonBind(Transform parent, string name, UnityEngine.Events.UnityAction action)
        {
            var btnTrans = parent.Find(name);
            if (btnTrans != null)
            {
                var btn = btnTrans.GetComponent<Button>();
                if (btn != null)
                {
                    btn.onClick.AddListener(action);
                }
            }
        }

        /// <summary>
        /// 自动在场景中查找 Tooltip 和 RightDetailPanel 并在代码里做好事件和引用的绑定。
        /// </summary>
        private void TooltipAutoWire()
        {
            GameObject tooltipPanelObj = null;
            GameObject detailPanelObj = null;

            var canvasObj = GameObject.Find("InventoryCanvas");
            if (canvasObj != null)
            {
                var tipTrans = canvasObj.transform.Find("SharedTooltipPanel");
                if (tipTrans != null) tooltipPanelObj = tipTrans.gameObject;

                var inventoryPanel = canvasObj.transform.Find("InventoryPanel");
                if (inventoryPanel != null)
                {
                    var detailTrans = inventoryPanel.Find("RightDetailPanel");
                    if (detailTrans != null) detailPanelObj = detailTrans.gameObject;
                }
            }

            if (tooltipPanelObj == null)
            {
                Debug.LogWarning("TooltipAutoWire: 找不到 SharedTooltipPanel! (悬浮可能失效，是否尚未重新生成 UI？)");
            }
            if (detailPanelObj == null)
            {
                Debug.LogWarning("TooltipAutoWire: 找不到 RightDetailPanel! (点击详情可能失效，是否尚未重新生成 UI？)");
            }

            var tipNameText = tooltipPanelObj?.transform.Find("Title")?.GetComponent<Text>();
            var tipDescText = tooltipPanelObj?.transform.Find("Desc")?.GetComponent<Text>();

            m_detailTitleText = detailPanelObj?.transform.Find("Title")?.GetComponent<Text>();
            m_detailDescText = detailPanelObj?.transform.Find("Desc")?.GetComponent<Text>();

            var allTooltips = FindObjectsByType<TooltipManager>(FindObjectsSortMode.None);
            foreach (var t in allTooltips)
            {
                if (tooltipPanelObj != null)
                {
                    t.TooltipWire(tooltipPanelObj, tipNameText, tipDescText);
                }

                if (detailPanelObj != null)
                {
                    // 订阅点击事件来更新详情面板
                    t.EventOnSlotClicked += OnSlotClicked;
                }
            }

            Debug.Log($"TooltipAutoWire: 已自动绑定 {allTooltips.Length} 个槽位的 Tooltip 与详情面板。");
        }

        private void OnSlotClicked(ItemData itemData)
        {
            if (m_detailTitleText != null) m_detailTitleText.text = itemData.m_itemName;
            if (m_detailDescText != null) m_detailDescText.text = itemData.m_description;
        }

        private void Update()
        {
            // 按 I 键打开/关闭背包
            if (Input.GetKeyDown(KeyCode.I))
            {
                if (m_inventoryUI != null)
                {
                    m_inventoryUI.PanelToggle();
                }
            }

            // 按 T 键添加第一个测试物品
            if (Input.GetKeyDown(KeyCode.T) && m_testItems.Count > 0)
            {
                var itemToAdd = m_testItems[0];
                if (itemToAdd != null)
                {
                    bool success = InventoryManager.Instance.ItemStoreAdd(itemToAdd, 1);
                    if (!success)
                    {
                        Debug.LogWarning($"背包已满，无法添加物品：{itemToAdd.m_itemName}");
                    }
                }
            }

            // 按 S 键保存背包数据
            if (Input.GetKeyDown(KeyCode.S))
            {
                InventoryManager.Instance.InventoryDataSave();
                Debug.Log("背包数据已保存！");
            }
        }

        private void OnDestroy()
        {
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.EventOnInventoryDataUpdate -= OnEventInventoryDataUpdate;
            }
        }

        #endregion

        #region Callbacks

        private void OnEventInventoryDataUpdate()
        {
            if (m_inventoryUI != null)
            {
                m_inventoryUI.InventoryGridRefresh(m_itemDatabase);
            }
        }

        public void OnClickRandom()
        {
            if (m_testItems.Count == 0) return;
            int index = Random.Range(0, m_testItems.Count);
            var item = m_testItems[index];
            if (item != null)
            {
                bool success = InventoryManager.Instance.ItemStoreAdd(item, 1);
                if (success)
                {
                    Debug.Log($"Random: 添加了 {item.m_itemName}(ID:{item.m_itemId})");
                }
                else
                {
                    Debug.LogWarning($"背包已满，无法添加随机物品 {item.m_itemName}");
                }
            }
        }

        public void OnClickSortById()
        {
            InventoryManager.Instance.InventoryGridSortById(ItemDatabase);
        }

        public void OnClickSortByType()
        {
            InventoryManager.Instance.InventoryGridSortByType(ItemDatabase);
        }

        public void OnClickClear()
        {
            InventoryManager.Instance.InventoryCapacityClear();
        }

        public void OnClickAddTestItem()
        {
            if (m_testItems.Count > 0 && m_testItems[0] != null)
            {
                bool success = InventoryManager.Instance.ItemStoreAdd(m_testItems[0], 1);
                if (!success)
                {
                    Debug.LogWarning($"背包已满，无法添加测试物品 {m_testItems[0].m_itemName}");
                }
            }
        }

        public void OnClickSave()
        {
            InventoryManager.Instance.InventoryDataSave();
            Debug.Log("UI Click: 背包数据已主动保存。");
        }

        public void OnClickLoad()
        {
            InventoryManager.Instance.InventoryDataForceLoad();
            Debug.Log("UI Click: 背包数据已主动重新加载。");
        }

        #endregion

        #region Fields

        /// <summary>
        /// 用于在Inspector面板中配置的测试物品列表。
        /// </summary>
        public List<ItemData> m_testItems = new List<ItemData>();

        /// <summary>
        /// 指向场景中背包UI控制器的引用。
        /// </summary>
        public InventoryUI m_inventoryUI;

        /// <summary>
        /// 内部运行时的物品数据库缓存。
        /// </summary>
        private Dictionary<int, ItemData> m_itemDatabase = new Dictionary<int, ItemData>();

        /// <summary>
        /// 提供给外部系统（如 DragDropManager 等）只读查询的物品数据库属性访问器。
        /// </summary>
        public Dictionary<int, ItemData> ItemDatabase => m_itemDatabase;

        #endregion
    }
}
