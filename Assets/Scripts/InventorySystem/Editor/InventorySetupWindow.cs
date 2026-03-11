#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using InventorySystem.UI;
using InventorySystem.Managers;

namespace InventorySystem.Editor
{
    /// <summary>
    /// 背包UI快速组装的编辑器辅助界面扩展（逻辑主导类型）。
    /// </summary>
    public class InventorySetupWindow : EditorWindow
    {
        #region Public Methods

        /// <summary>
        /// 提供给顶部菜单栏点击唤出的入口呼叫函数。
        /// </summary>
        [MenuItem("Tools/Inventory/Generate Basic UI")]
        public static void WindowOpen()
        {
            var window = GetWindow<InventorySetupWindow>("Inventory UI Setup");
            window.Show();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 编辑器原生系统重绘 GUI 时刻的界面排版指令。
        /// </summary>
        private void OnGUI()
        {
            GUILayout.Label("Inventory UI Auto Generator", EditorStyles.boldLabel);
            
            m_desiredSlotCount = EditorGUILayout.IntSlider("Total Slots", m_desiredSlotCount, 5, 50);

            if (GUILayout.Button("Generate UI Hierarchy"))
            {
                InventoryHierarchyGenerate();
            }
        }

        /// <summary>
        /// 一键生成并搭建所有所需 UI 组件和层级树型结构关系。
        /// </summary>
        private void InventoryHierarchyGenerate()
        {
            var canvasObj = new GameObject("InventoryCanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            var panelObj = new GameObject("InventoryPanel");
            panelObj.transform.SetParent(canvasObj.transform, false);
            var panelRect = panelObj.AddComponent<RectTransform>();
            panelRect.sizeDelta = new Vector2(600, 400);
            var panelImg = panelObj.AddComponent<Image>();
            panelImg.color = new Color(0, 0, 0, 0.5f);
            
            var cg = panelObj.AddComponent<CanvasGroup>();
            var inventoryUI = panelObj.AddComponent<InventoryUI>();

            var gridObj = new GameObject("SlotGrid");
            gridObj.transform.SetParent(panelObj.transform, false);
            var gridRect = gridObj.AddComponent<RectTransform>();
            gridRect.anchorMin = Vector2.zero;
            gridRect.anchorMax = Vector2.one;
            gridRect.offsetMin = new Vector2(20, 20);
            gridRect.offsetMax = new Vector2(-20, -20);
            
            var gridLayout = gridObj.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(64, 64);
            gridLayout.spacing = new Vector2(10, 10);

            for (int i = 0; i < m_desiredSlotCount; i++)
            {
                var slotObj = new GameObject($"Slot_{i}");
                slotObj.transform.SetParent(gridObj.transform, false);
                slotObj.AddComponent<Image>(); // Slot Background

                var iconObj = new GameObject("Icon");
                iconObj.transform.SetParent(slotObj.transform, false);
                var iconRect = iconObj.AddComponent<RectTransform>();
                iconRect.anchorMin = Vector2.zero;
                iconRect.anchorMax = Vector2.one;
                iconRect.sizeDelta = Vector2.zero;
                var iconImg = iconObj.AddComponent<Image>();
                iconImg.enabled = false;

                var textObj = new GameObject("AmountText");
                textObj.transform.SetParent(slotObj.transform, false);
                var textRect = textObj.AddComponent<RectTransform>();
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = new Vector2(1, 0.4f);
                textRect.offsetMin = Vector2.zero;
                textRect.offsetMax = Vector2.zero;
                var txt = textObj.AddComponent<Text>();
                txt.alignment = TextAnchor.LowerRight;
                txt.text = "";
                txt.color = Color.white;
                txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

                slotObj.AddComponent<SlotUI>();
                slotObj.AddComponent<TooltipManager>();
                slotObj.AddComponent<DragDropManager>();
            }

            var tooltipPanObj = new GameObject("SharedTooltipPanel");
            tooltipPanObj.transform.SetParent(canvasObj.transform, false);
            tooltipPanObj.AddComponent<Image>().color = new Color(0,0,0,0.8f);
            var tipRect = tooltipPanObj.GetComponent<RectTransform>();
            tipRect.sizeDelta = new Vector2(150, 100);
            
            var titleObj = new GameObject("Title");
            titleObj.transform.SetParent(tooltipPanObj.transform, false);
            var tTitle = titleObj.AddComponent<Text>();
            tTitle.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            tTitle.rectTransform.localPosition = new Vector3(0, 30, 0);

            var descObj = new GameObject("Desc");
            descObj.transform.SetParent(tooltipPanObj.transform, false);
            var tDesc = descObj.AddComponent<Text>();
            tDesc.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            tDesc.rectTransform.localPosition = new Vector3(0, -10, 0);

            tooltipPanObj.SetActive(false);
            
            var managerObj = new GameObject("InventoryManagerSingleton");
            managerObj.AddComponent<InventorySaveManager>();
            managerObj.AddComponent<InventoryManager>();

            Debug.Log("Inventory Setup Created!");
        }

        #endregion

        #region Fields

        /// <summary>
        /// 控制在界面面板中预期被量产生成的网格节点总数量。
        /// </summary>
        private int m_desiredSlotCount = 20;

        #endregion
    }
}
#endif
