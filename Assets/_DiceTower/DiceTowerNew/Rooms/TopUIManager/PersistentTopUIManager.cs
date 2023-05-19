using System.Collections;
using System.Collections.Generic;
using DiceTowerNew;
using UnityEngine;
using TMPro;

public class PersistentTopUIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinsValue;

    private ClientMsgSender NetSender;
    public void Config(ClientMsgSender clientMsgSender)
    {
        NetSender = clientMsgSender;
        Show();
        Debug.Log("inicializado");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("llamado con tecla space");
            GetCurrency();
        }
    }

    public void GetCurrency()
    {
        NetSender.ReqGetCurrency(msg =>
            {
                int coins = msg.Currency[CurrencyType.CO];
                Debug.Log("GetCurrency call " + coins);
                SetCoins(coins);
            });
    }

    public void SetCoins(int coins)
    {
        coinsValue.text = coins.ToString();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        GetCurrency();
    }
    public void Hide()
    {
        gameObject.SetActive(false);
    }

}
