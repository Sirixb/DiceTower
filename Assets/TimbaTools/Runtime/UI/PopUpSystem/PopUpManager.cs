using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PopUpManager : MonoBehaviour{
    public string popUpManagerId = "";
    public TextMeshProUGUI title;
    public Image itemImage;
    public TextMeshProUGUI itemName;

    // Active/disable the popUp
    public void DisplayPopUp(bool isActive) {
        foreach (Transform item in GetComponentInChildren<Transform>()) {
            item.gameObject.SetActive(isActive);
        }
    }

    // Assign the popUpValues. If it doesn't have any value skipt it.
    public void AssignPopUpValues(string _title, Sprite _itemImage, string _itemName) {
        title.text = !String.IsNullOrEmpty(_title) ? _title : "The title's missing";
        itemImage.sprite = _itemImage;
        itemName.text = !String.IsNullOrEmpty(_itemName) ? _itemName : "The item name's missing";
    }

    // Method implemented by button to confirm or deny some action
    public void OnConfirm(Action confirmAction) {
        confirmAction();
    }
    public void OnDeny(Action DenyAction) {
        DenyAction();
    }
}
