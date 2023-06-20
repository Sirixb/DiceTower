using UnityEngine;

namespace Timba.Utils {
    [ExecuteAlways, RequireComponent(typeof(RectTransform))]
	public class RescaleByRect : MonoBehaviour {
		public RectTransform referenceRect;

        #region Width Fields
        [Header("Width Questions")]
        public bool isCopyWidth;

        public bool isUsingWidthMinLimit;

        public int widthMinLimit;

        public bool isUsingWidthMaxLimit;

        public int widthMaxLimit;

        public bool isMaxWidthDefaultState;
        public int widthOffset;

        #endregion Width Fields

        #region Height Fields
        [Space(15)]
        [Header("Height Questions")]
        public bool isCopyHeight;

        public bool isUsingHeightMinLimit;

        public int heigthMinLimit;
        public bool isUsingHeightMaxLimit;

        public int heigthMaxLimit;

        public bool isMaxHeigthDefaultState;

        public int heigthOffset;
		
		#endregion Height Fields

		private RectTransform m_currentRect;
		private Vector2 m_registeredScale;

		private void Awake() => m_currentRect = GetComponent<RectTransform>();
		private void LateUpdate() => ReSize();

		private void ReSize() {
			if (m_currentRect == null) m_currentRect = GetComponent<RectTransform>();

			if (referenceRect == null) return;

			if (m_registeredScale == referenceRect.sizeDelta + new Vector2(isCopyWidth ? widthOffset : 0, isCopyHeight ? heigthOffset : 0)) 
				return;
			
			m_registeredScale = referenceRect.sizeDelta;

			if (isCopyWidth) {
				var resultWidth = m_registeredScale.x + widthOffset;
				resultWidth = isUsingWidthMinLimit ? (resultWidth > widthMinLimit ? resultWidth : widthMinLimit) : resultWidth;
				resultWidth = isUsingWidthMaxLimit ? (resultWidth < widthMaxLimit ? resultWidth : widthMaxLimit) : resultWidth;

				var isExceedingTopWidth = false;
				if (isMaxWidthDefaultState) {
					isExceedingTopWidth = resultWidth > m_currentRect.rect.width + Mathf.Abs(m_currentRect.sizeDelta.x);
					resultWidth = isExceedingTopWidth ? 0 : resultWidth;
				} 

				if (isExceedingTopWidth)
					m_currentRect.sizeDelta = new(resultWidth, m_currentRect.sizeDelta.y);
				else
					m_currentRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, resultWidth);
			}

			if (isCopyHeight) {
				var resultHeigth = m_registeredScale.y + heigthOffset;
				resultHeigth = isUsingHeightMinLimit ? (resultHeigth > heigthMinLimit ? resultHeigth : heigthMinLimit) : resultHeigth;
				resultHeigth = isUsingHeightMaxLimit ? (resultHeigth < heigthMaxLimit ? resultHeigth : heigthMaxLimit) : resultHeigth;

				var isExceedingTopHigth = false;
				if (isMaxHeigthDefaultState) {
					isExceedingTopHigth = resultHeigth > m_currentRect.rect.height + Mathf.Abs(m_currentRect.sizeDelta.y);
					resultHeigth = isExceedingTopHigth ? 0 : resultHeigth;
				} 

				if (isExceedingTopHigth)
					m_currentRect.sizeDelta = new(m_currentRect.sizeDelta.x, resultHeigth);
				else
					m_currentRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, resultHeigth);
			}
		}
	}
}
