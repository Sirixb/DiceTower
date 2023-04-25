using System.Collections;
using System.Collections.Generic;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using UnityEngine;

public class BetRewardView : MonoBehaviour
{
    [SerializeField] private List<BetCard> _topBetCards;
    [SerializeField] private List<BetCard> _botBetCards;

    [SerializeField] private BetCard betCardPrefab;

    [SerializeField] private Transform topBetCardsParent;
    [SerializeField] private Transform botBetCardsParent;

    public void CreateBets(int betAmount)
    {
        DestroyBets();
        for (int i = 0; i < betAmount; i++)
        {
            BetCard newTopBetCard = Instantiate(betCardPrefab, topBetCardsParent);
            _topBetCards.Add(newTopBetCard);
            BetCard newBotBetCard = Instantiate(betCardPrefab, botBetCardsParent);
            _botBetCards.Add(newBotBetCard);
        }
        HideAllBets();
    }

    public void SetBetCardState(int index, bool betWon)
    {
        if (index > _topBetCards.Count || index > _botBetCards.Count)
        {
            Debug.LogError("Wrong Index for Bet Cards");
            return;
        } 
        _topBetCards[index].SetCoinImage(!betWon);
        _botBetCards[index].SetCoinImage(betWon);
    }

    public void HideAllBets()
    {
        foreach (BetCard betCard in _botBetCards)
        {
            betCard.SetCoinImage(false);
        }
        foreach (BetCard betCard in _topBetCards)
        {
            betCard.SetCoinImage(false);
        }
    }

    public void DestroyBets()
    {
        for (var i = 0; i < _botBetCards.Count; i++)
        {
            Destroy(_botBetCards[i].gameObject);
            Destroy(_topBetCards[i].gameObject);
        }
        _topBetCards.Clear();
        _botBetCards.Clear();
    }
}
