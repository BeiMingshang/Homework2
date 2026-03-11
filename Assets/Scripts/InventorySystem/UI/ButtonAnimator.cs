using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace InventorySystem.UI
{
    /// <summary>
    /// 为按钮添加鼠标悬浮和点击时的缩放微动效（逻辑主导类型）。
    /// </summary>
    public class ButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        #region Public Methods
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (m_hoverCoroutine != null) StopCoroutine(m_hoverCoroutine);
            m_hoverCoroutine = StartCoroutine(ScaleTo(m_hoverScale, 0.1f));
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (m_hoverCoroutine != null) StopCoroutine(m_hoverCoroutine);
            m_hoverCoroutine = StartCoroutine(ScaleTo(Vector3.one, 0.1f));
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (m_hoverCoroutine != null) StopCoroutine(m_hoverCoroutine);
            m_hoverCoroutine = StartCoroutine(ScaleTo(m_pressScale, 0.05f));
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (m_hoverCoroutine != null) StopCoroutine(m_hoverCoroutine);
            m_hoverCoroutine = StartCoroutine(ScaleTo(m_hoverScale, 0.05f));
        }

        #endregion

        #region Private Methods

        private IEnumerator ScaleTo(Vector3 target, float duration)
        {
            Vector3 start = transform.localScale;
            float time = 0f;
            while (time < duration)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / duration);
                t = t * t * (3f - 2f * t);
                transform.localScale = Vector3.Lerp(start, target, t);
                yield return null;
            }
            transform.localScale = target;
        }

        #endregion

        #region Fields

        private Vector3 m_hoverScale = new Vector3(1.08f, 1.08f, 1f);
        private Vector3 m_pressScale = new Vector3(0.94f, 0.94f, 1f);
        private Coroutine m_hoverCoroutine;

        #endregion
    }
}
