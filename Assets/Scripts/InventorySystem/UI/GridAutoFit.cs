using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace InventorySystem.UI
{
    /// <summary>
    /// 根据父容器的实际可用宽高，结合列数与行数，动态计算 GridLayoutGroup 格子尺寸（逻辑主导类型）。
    /// 取宽度方向和高度方向计算结果的最小值，确保 N×M 格子完整显示在容器内，不溢出不裁剪。
    /// </summary>
    [RequireComponent(typeof(GridLayoutGroup))]
    public class GridAutoFit : MonoBehaviour
    {
        #region Unity Methods

        private void Start()
        {
            StartCoroutine(GridCellSizeUpdateDelayed());
        }

        private void Update()
        {
            var rect = GetComponent<RectTransform>();
            if (Mathf.Abs(m_lastWidth - rect.rect.width) > 0.5f ||
                Mathf.Abs(m_lastHeight - rect.rect.height) > 0.5f)
            {
                GridCellSizeUpdate();
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 等 EndOfFrame 后再计算，确保 Unity 布局已完成初始化。
        /// </summary>
        private IEnumerator GridCellSizeUpdateDelayed()
        {
            yield return new WaitForEndOfFrame();
            GridCellSizeUpdate();
        }

        /// <summary>
        /// 同时按列数和行数约束计算格子大小，取两者最小值，保证完整显示。
        /// </summary>
        private void GridCellSizeUpdate()
        {
            var grid = GetComponent<GridLayoutGroup>();
            var rect = GetComponent<RectTransform>();

            float availW = rect.rect.width  - grid.padding.left - grid.padding.right;
            float availH = rect.rect.height - grid.padding.top  - grid.padding.bottom;

            if (availW <= 0 || availH <= 0) return;

            float cellFromWidth  = (availW - grid.spacing.x * (m_columnCount - 1)) / m_columnCount;
            float cellFromHeight = (availH - grid.spacing.y * (m_rowCount    - 1)) / m_rowCount;

            float cellSize = Mathf.Min(cellFromWidth, cellFromHeight);
            if (cellSize <= 0) return;

            grid.cellSize = new Vector2(cellSize, cellSize);
            m_lastWidth  = rect.rect.width;
            m_lastHeight = rect.rect.height;
        }

        #endregion

        #region Fields

        /// <summary>
        /// 每行显示的列数，需与 GridLayoutGroup.constraintCount 一致。
        /// </summary>
        public int m_columnCount = 5;

        /// <summary>
        /// 总行数，用于高度方向约束（总槽位 ÷ 列数）。
        /// </summary>
        public int m_rowCount = 4;

        private float m_lastWidth  = -1f;
        private float m_lastHeight = -1f;

        #endregion
    }
}
