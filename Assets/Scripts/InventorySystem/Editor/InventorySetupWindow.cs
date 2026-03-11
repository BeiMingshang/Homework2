#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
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
            GUILayout.Space(10);
            GUILayout.Label("固定生成 20 个槽位（4行 × 5列），带滑动支持。");
            GUILayout.Space(10);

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
            // 确保场景中有 EventSystem，没有则自动创建
            if (FindObjectOfType<EventSystem>() == null)
            {
                var esObj = new GameObject("EventSystem");
                esObj.AddComponent<EventSystem>();
                esObj.AddComponent<StandaloneInputModule>();
            }
            var canvasObj = new GameObject("InventoryCanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            // 自适应不同分辨率，以 1920×1080 为基准比例缩放
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f; // 宽高各半权重

            canvasObj.AddComponent<GraphicRaycaster>();

            var panelObj = new GameObject("InventoryPanel");
            panelObj.transform.SetParent(canvasObj.transform, false);
            var panelRect = panelObj.AddComponent<RectTransform>();
            // 全屏拉伸：pivot 居中, 锚点全展, 偶设为零
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            var panelImg = panelObj.AddComponent<Image>();
            panelImg.color = new Color(0, 0, 0, 0.5f);

            var cg = panelObj.AddComponent<CanvasGroup>();
            var inventoryUI = panelObj.AddComponent<InventoryUI>();

            // ---------------- 滑动视口区域 (ScrollView) ----------------
            var scrollObj = new GameObject("ScrollView");
            scrollObj.transform.SetParent(panelObj.transform, false);
            var scrollRectComponent = scrollObj.AddComponent<RectTransform>();
            // 左侧占 70% 宽度，底部留出 15% 给按钮
            scrollRectComponent.anchorMin = new Vector2(0, 0.15f);
            scrollRectComponent.anchorMax = new Vector2(0.7f, 1f);
            scrollRectComponent.offsetMin = new Vector2(20, 20);
            scrollRectComponent.offsetMax = new Vector2(-10, -20);
            
            var scrollComp = scrollObj.AddComponent<ScrollRect>();
            scrollComp.horizontal = false; // 禁用横向滚动
            scrollComp.vertical = true;
            scrollComp.scrollSensitivity = 35f;

            var viewportObj = new GameObject("Viewport");
            viewportObj.transform.SetParent(scrollObj.transform, false);
            var viewportRect = viewportObj.AddComponent<RectTransform>();
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            viewportRect.offsetMin = Vector2.zero;
            viewportRect.offsetMax = Vector2.zero;
            // 添加 Mask 遮罩，隐藏超出 Viewport 的内容
            var viewportImg = viewportObj.AddComponent<Image>();
            viewportImg.color = new Color(1, 1, 1, 0.01f);
            var mask = viewportObj.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            var gridObj = new GameObject("SlotGrid");
            gridObj.transform.SetParent(viewportObj.transform, false);
            var gridRect = gridObj.AddComponent<RectTransform>();
            // 拉伸充满整个 Viewport
            gridRect.anchorMin = Vector2.zero;
            gridRect.anchorMax = Vector2.one;
            gridRect.offsetMin = Vector2.zero;
            gridRect.offsetMax = Vector2.zero;

            var gridLayout = gridObj.AddComponent<GridLayoutGroup>();
            gridLayout.spacing = new Vector2(10, 10);
            gridLayout.padding = new RectOffset(10, 10, 10, 10);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 5; // 5列 × 4行 = 20格

            // 运行时同时按宽度和高度约束自动计算格子大小
            var autoFit = gridObj.AddComponent<GridAutoFit>();
            autoFit.m_columnCount = 5;
            autoFit.m_rowCount    = 4;

            scrollComp.content = gridRect;
            scrollComp.viewport = viewportRect;
            // --------------------------------------------------------

            // ================== 右侧固定详情面板 ==================
            var detailPanObj = new GameObject("RightDetailPanel");
            detailPanObj.transform.SetParent(panelObj.transform, false);
            var detailRect = detailPanObj.AddComponent<RectTransform>();
            // 右侧占 30% 宽度，顶部到底部填满（留出边距）
            detailRect.anchorMin = new Vector2(0.7f, 0.15f);
            detailRect.anchorMax = new Vector2(1f, 1f);
            detailRect.offsetMin = new Vector2(10, 20);
            detailRect.offsetMax = new Vector2(-20, -20);
            
            var detailImg = detailPanObj.AddComponent<Image>();
            detailImg.color = new Color(0.1f, 0.12f, 0.15f, 0.95f);
            
            // 详情标题
            var titleObj = new GameObject("Title");
            titleObj.transform.SetParent(detailPanObj.transform, false);
            var tTitle = titleObj.AddComponent<Text>();
            tTitle.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tTitle.color = new Color(1f, 0.8f, 0.2f);
            tTitle.fontSize = 28;
            tTitle.alignment = TextAnchor.UpperCenter;
            tTitle.rectTransform.anchorMin = new Vector2(0.1f, 0.7f);
            tTitle.rectTransform.anchorMax = new Vector2(0.9f, 0.95f);
            tTitle.rectTransform.offsetMin = Vector2.zero;
            tTitle.rectTransform.offsetMax = Vector2.zero;

            // 详情描述
            var descObj = new GameObject("Desc");
            descObj.transform.SetParent(detailPanObj.transform, false);
            var tDesc = descObj.AddComponent<Text>();
            tDesc.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tDesc.color = Color.white;
            tDesc.fontSize = 18;
            tDesc.alignment = TextAnchor.UpperLeft;
            tDesc.rectTransform.anchorMin = new Vector2(0.1f, 0.1f);
            tDesc.rectTransform.anchorMax = new Vector2(0.9f, 0.65f);
            tDesc.rectTransform.offsetMin = Vector2.zero;
            tDesc.rectTransform.offsetMax = Vector2.zero;
            
            // 初始时清空内容，并保持激活状态（因为是固定右侧面板，不再随鼠标消失）
            tTitle.text = "悬停查看详情";
            tDesc.text = "";
            // ========================================================

            int totalSlots = 20; // 固定 20 个槽位 = 4行 × 5列
            for (int i = 0; i < totalSlots; i++)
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
                txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                txt.fontSize = 18;

                var outline = textObj.AddComponent<Outline>();
                outline.effectColor = new Color(0, 0, 0, 0.8f);
                outline.effectDistance = new Vector2(1, -1);

                slotObj.AddComponent<SlotUI>();
                slotObj.AddComponent<TooltipManager>();
                slotObj.AddComponent<DragDropManager>();
            }

            // ---------------- 新增功能按钮区域 ----------------
            var btnGroupObj = new GameObject("ButtonGroup");
            btnGroupObj.transform.SetParent(panelObj.transform, false);
            var btnGroupRect = btnGroupObj.AddComponent<RectTransform>();
            btnGroupRect.anchorMin = Vector2.zero;
            btnGroupRect.anchorMax = new Vector2(0.7f, 0.15f);
            btnGroupRect.offsetMin = new Vector2(20, 10);
            btnGroupRect.offsetMax = new Vector2(-10, -10);

            var hlGroup = btnGroupObj.AddComponent<HorizontalLayoutGroup>();
            hlGroup.childControlWidth = true;
            hlGroup.childControlHeight = true;
            hlGroup.spacing = 10;
            hlGroup.childForceExpandWidth = true;
            hlGroup.childForceExpandHeight = true;

            string[] btnNames = { "Btn_SortID", "Btn_SortType", "Btn_Clear", "Btn_Random", "Btn_Save", "Btn_Load" };
            string[] btnTexts = { "Sort ID", "Sort Type", "Clear", "Random", "Save", "Load" };

            for (int i = 0; i < btnNames.Length; i++)
            {
                var btnObj = new GameObject(btnNames[i]);
                btnObj.transform.SetParent(btnGroupObj.transform, false);
                var btnImg = btnObj.AddComponent<Image>();
                btnImg.color = new Color(0.25f, 0.25f, 0.35f);
                var btn = btnObj.AddComponent<Button>();

                // 配置 Color Tint 悬浮/点击颜色反馈
                var colors = btn.colors;
                colors.normalColor      = new Color(0.25f, 0.25f, 0.35f);
                colors.highlightedColor = new Color(0.4f,  0.4f,  0.6f);
                colors.pressedColor     = new Color(0.15f, 0.15f, 0.25f);
                colors.selectedColor    = new Color(0.3f,  0.3f,  0.5f);
                colors.colorMultiplier  = 1f;
                colors.fadeDuration     = 0.08f;
                btn.colors = colors;

                // 加上缩放微动效组件
                btnObj.AddComponent<ButtonAnimator>();

                var txtObj = new GameObject("Text");
                txtObj.transform.SetParent(btnObj.transform, false);
                var txtRect = txtObj.AddComponent<RectTransform>();
                txtRect.anchorMin = Vector2.zero;
                txtRect.anchorMax = Vector2.one;
                txtRect.offsetMin = new Vector2(4, 4);
                txtRect.offsetMax = new Vector2(-4, -4);
                var txt = txtObj.AddComponent<Text>();
                txt.text = btnTexts[i];
                txt.color = Color.white;
                txt.alignment = TextAnchor.MiddleCenter;
                txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                txt.fontSize = 14;
            }
            // --------------------------------------------------

            // ------------------ 悬浮提示框 (Tooltip) ------------------
            var tooltipPanObj = new GameObject("SharedTooltipPanel");
            tooltipPanObj.transform.SetParent(canvasObj.transform, false);
            // raycastTarget 关闭：防止 Tooltip 阻断鼠标对 Slot 的感知，逃免一闪一闪
            var tipImg = tooltipPanObj.AddComponent<Image>();
            tipImg.color = new Color(0, 0, 0, 0.85f);
            tipImg.raycastTarget = false;
            var tipRect = tooltipPanObj.GetComponent<RectTransform>();
            tipRect.sizeDelta = new Vector2(180, 80);
            tipRect.pivot = new Vector2(0, 1);
            
            var tipTitleObj = new GameObject("Title");
            tipTitleObj.transform.SetParent(tooltipPanObj.transform, false);
            var tipTitle = tipTitleObj.AddComponent<Text>();
            tipTitle.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tipTitle.color = Color.yellow;
            tipTitle.fontSize = 16;
            tipTitle.raycastTarget = false;
            tipTitle.rectTransform.anchorMin = new Vector2(0, 0.5f);
            tipTitle.rectTransform.anchorMax = Vector2.one;
            tipTitle.rectTransform.offsetMin = new Vector2(8, 4);
            tipTitle.rectTransform.offsetMax = new Vector2(-8, -4);

            var tipDescObj = new GameObject("Desc");
            tipDescObj.transform.SetParent(tooltipPanObj.transform, false);
            var tipDesc = tipDescObj.AddComponent<Text>();
            tipDesc.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tipDesc.color = Color.white;
            tipDesc.fontSize = 14;
            tipDesc.raycastTarget = false;
            tipDesc.rectTransform.anchorMin = Vector2.zero;
            tipDesc.rectTransform.anchorMax = new Vector2(1, 0.5f);
            tipDesc.rectTransform.offsetMin = new Vector2(8, 4);
            tipDesc.rectTransform.offsetMax = new Vector2(-8, -4);

            tooltipPanObj.SetActive(false);
            // --------------------------------------------------
            
            var managerObj = new GameObject("InventoryManagerSingleton");
            managerObj.AddComponent<InventorySaveManager>();
            managerObj.AddComponent<InventoryManager>();

            Debug.Log("Inventory Setup Created!");
        }

        #endregion

        #region Fields
        #endregion
    }
}
#endif
