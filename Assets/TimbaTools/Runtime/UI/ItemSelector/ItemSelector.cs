using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using Timba.Database;
using UnityEngine.Events;

namespace Timba.Inventories {
    /// <summary>
    /// UI Component that displays the content of an Inventory and allows the selection of items from it
    /// </summary>
    public class ItemSelector : MonoBehaviour {
        public Inventory inventory;
        public ItemView[] itemViews;

        // Item selection
        public List<Item> selectedItems;
        public int maxSelectedItems = 1;
        public event Action<Item> OnItemSelected;
        public event Action<Item> OnItemDeselected;
        public event Action<Item[]> OnConfirmSelection;
        public UnityEvent OnShow;
        public UnityEvent OnHide;
        
        [Header("Containers")]
        public Transform itemViewContainer;

        [Header("Prefabs")]
        public ItemView itemViewPrefab;

        private ItemSelectorState state;
        
        public IEnumerator Start() {
            yield return new WaitUntil(() => inventory != null && inventory.IsReady());
            CreateItemViews(inventory.items);
        }

        /// <summary>
        /// Creates an ItemView to represent each Item and assign its onclick function
        /// </summary>
        /// <param name="items">list of items to be displayed</param>
        public void CreateItemViews(List<Item> items) {
            itemViewContainer.DestroyChildren();
            itemViews = new ItemView[items.Count];
            for (int i = 0; i < items.Count(); i++) {
                int iCopy = i;
                ItemView newItemView = Instantiate(itemViewPrefab, itemViewContainer);
                newItemView.Item = items[i];
                newItemView.GetComponent<Button>().onClick.AddListener(() => ToggleItemSelection(iCopy));
                itemViews[i] = newItemView;
            }
        }

        /// <summary>
        /// Selects and deselects items. If the amount of selected items exceeds maxSelectedItems
        /// the oldest selection will be removed
        /// </summary>
        /// <param name="itemViewIndex"></param>
        public void ToggleItemSelection(int itemViewIndex) {
            if (selectedItems.Contains(itemViews[itemViewIndex].Item))
            {
                // Debug.LogFormat("Deselecting {0}", itemViews[itemViewIndex]);
                // If the item to toggle is already selected, then deselect it
                selectedItems.Remove(itemViews[itemViewIndex].Item);
                itemViews[itemViewIndex].isSelected = false;
                OnItemDeselected?.Invoke(itemViews[itemViewIndex].Item);
            }
            else
            {
                // Debug.LogFormat("Selecting {0}", itemViews[itemViewIndex]);
                // If the items to toggle is not selected, then select it
                selectedItems.Add(itemViews[itemViewIndex].Item);
                itemViews[itemViewIndex].isSelected = true;
                
                // If the amount of selected items exceeds the limit, remove the oldest
                if (selectedItems.Count > maxSelectedItems)
                {
                    // Debug.LogFormat("Max Reached, deselecting {0}", itemViews[itemViewIndex]);
                    itemViews.First(x => x.Item == selectedItems[0]).isSelected = false;
                    selectedItems.RemoveAt(0);
                }
                OnItemSelected?.Invoke(itemViews[itemViewIndex].Item);
            }
        }

        public void ResetSelection()
        {
            selectedItems.Clear();
            foreach (var itemView in itemViews)
            {
                itemView.isSelected = false;
            }
        }

        /// <summary>
        /// Selects an item
        /// </summary>
        /// <param name="itemType"></param>
        /// <param name="amountToSelect"></param>
        /// <param name="OnItemSelected"></param>
        /// <param name="OnConfirmSelection"></param>
        public void SelectItems(int amountToSelect = 1, Action<Item> OnItemSelected = null, Action<Item[]> OnConfirmSelection = null, ItemSelectorMode itemSelectorMode = ItemSelectorMode.Instant, Predicate<ItemView> predicate = default)
        {
            // Filter items
            for (int i = 0; i < itemViews.Length; i++){
                if (predicate == null || predicate(itemViews[i])) {
                    FilterItems(ref itemViews[i]);
                }
                else {
                    itemViews[i].gameObject.SetActive(false);
                }
            }

            if (OnItemSelected == null && OnConfirmSelection == null)
            {
                Debug.LogWarningFormat("OnItemSelected and OnConfirmSelected are both null when calling SelectItem. Are you missing adding a callback? Called from: {0}", name);
            }

            // If there is a selection in progress cancel it by calling ConfirmSelection so that callbacks are removed
            if (state == ItemSelectorState.SelectionInProgress)
            {
                ConfirmSelection();
            }
            
            StartCoroutine(SelectItemsCoroutine(amountToSelect, OnItemSelected, OnConfirmSelection, itemSelectorMode));
        }

        private IEnumerator SelectItemsCoroutine(int amountToSelect, Action<Item> OnItemSelected, Action<Item[]> OnConfirmSelection, ItemSelectorMode itemSelectorMode)
        {
            // Wait for any previous selection to finish
            yield return new WaitUntil(() => state == ItemSelectorState.Idle);
            
            // Show the ItemSelector and Subscribe the callbacks
            state = ItemSelectorState.SelectionInProgress;
            Show();
            if (OnItemSelected != null)
            {
                this.OnItemSelected += OnItemSelected;
            }
            if (OnConfirmSelection != null)
            {
                this.OnItemSelected += OnItemSelected;
            }
            
            // Wait for the selection to be ready
            maxSelectedItems = amountToSelect;
            if (itemSelectorMode == ItemSelectorMode.Instant)
            {
                yield return new WaitUntil(() => selectedItems.Count == maxSelectedItems || state == ItemSelectorState.SelectionConfirmed);
                
                switch(state)
                {
                    case ItemSelectorState.SelectionInProgress:
                        ConfirmSelection();
                        break;
                    case ItemSelectorState.SelectionConfirmed:
                        break;
                    case ItemSelectorState.Idle:
                        Debug.LogErrorFormat("Invalid state {0}. How the fuck???", state);
                        break;
                }
            }
            else
            {
                yield return new WaitUntil(() => state == ItemSelectorState.SelectionConfirmed);
            }
            
            // Hide the ItemSelector and Desubscribe the callbacks
            if (OnItemSelected != null)
            {
                this.OnItemSelected -= OnItemSelected;
            }
            if (OnConfirmSelection != null)
            {
                this.OnConfirmSelection -= OnConfirmSelection;
            }
            Hide();
            state = ItemSelectorState.Idle;
        }

        /// <summary>
        /// Called to finish the selection process and invoke the OnConfirmSelection event
        /// </summary>
        public void ConfirmSelection()
        {
            OnConfirmSelection?.Invoke(selectedItems.ToArray());
            state = ItemSelectorState.SelectionConfirmed;
        }

        public void Show()
        {
            ResetSelection();
            OnShow?.Invoke();
        }
        
        public void Hide()
        {
            OnHide?.Invoke();
        }

        public enum ItemSelectorState
        {
            Idle,
            SelectionInProgress,
            SelectionConfirmed
        }

        private void FilterItems(ref ItemView _itemToActive) {
            _itemToActive.gameObject.SetActive(true);
        }
    }

    public enum ItemSelectorMode
    {
        /// <summary>
        /// ConfirmSelection is automatically called as soon as the specified number of items is selected
        /// </summary>
        Instant,
        
        /// <summary>
        /// OnItemSelected is called everytime a new item is selected and selection doesnt finish until the item selector is hidden or ConfirmSelection is manually called
        /// </summary>
        Ongoing
    }
}