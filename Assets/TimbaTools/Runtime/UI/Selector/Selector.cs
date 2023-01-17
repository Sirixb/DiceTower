using System.Collections;
using UnityEngine;
using System;

namespace Timba.UI {
    /// <summary>
    /// UI component to select an item from a list and show a preview
    /// </summary>
    public class Selector : MonoBehaviour {
        public ISelectableSource selectableSource;
        [Header("Source (set only one or set selectableSource from a script)")]
        public GameObject sourceGameObject;
        public ScriptableObject sourceScriptableObject;

        [Header("Preview")]
        public GameObject previewObject;
        private IPreview preview;

        [Header("Containers")]
        public Transform selectButtonsContainer;

        [Header("Prefabs")]
        public SelectButton selectButtonPrefab;

        public event Action<ISelectable> OnSelect;

        private void Awake() {
            if(sourceGameObject != null) {
                selectableSource = sourceGameObject.GetComponent<ISelectableSource>();
            }else if(sourceScriptableObject != null) {
                selectableSource = sourceScriptableObject as ISelectableSource;
            }
            preview = previewObject.GetComponent<IPreview>();
        }

        public IEnumerator Start() {
            yield return new WaitUntil(() => selectableSource != null);
            CreateSelectButtons();
            preview.UpdatePreview(selectableSource.Selected as IPreviewable);
            OnSelect?.Invoke(selectableSource.Selected);
        }

        /// <summary>
        /// Creates one SelectableButton for each ISelectable available from the ISelectableSource
        /// </summary>
        public void CreateSelectButtons() {
            selectButtonsContainer.DestroyChildren();
            for (int i = 0; i < selectableSource.GetSelectables().Length; i++) {
                int iCopy = i;
                SelectButton newSelectButton = Instantiate(selectButtonPrefab, selectButtonsContainer);
                newSelectButton.Selectable = selectableSource.GetSelectables()[i];
                newSelectButton.Button.onClick.AddListener(() => Select(iCopy));
            }
        }

        /// <summary>
        /// Select the ISelectable at selectableIndex on the ISelectableSource
        /// </summary>
        /// <param name="selectableIndex"></param>
        public void Select(int selectableIndex) {
            selectableSource.Select(selectableIndex);
            preview.UpdatePreview(selectableSource.Selected as IPreviewable);
            OnSelect?.Invoke(selectableSource.Selected);
        }

        public void SelectLast() {
            Select(selectableSource.GetSelectables().Length - 1);
        }
    }
}