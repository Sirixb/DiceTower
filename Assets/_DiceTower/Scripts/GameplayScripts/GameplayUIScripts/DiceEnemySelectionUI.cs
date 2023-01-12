using System;
using System.Collections;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using UnityEngine;

public class DiceEnemySelectionUI : MonoBehaviour
{
    private List<DiceCard> _diceCards;
    private List<EnemyCard> _enemyCards;

    [SerializeField] private DiceCard diceCardPrefab;
    [SerializeField] private EnemyCard enemyCardPrefab;

    [SerializeField] private GameObject enemiesContainer;
    [SerializeField] private GameObject dicesResultContainer;

    private int selectedCard = -1;
    public event Action<int, int> OnCardOderChanged;

    public void Start()
    {
        _diceCards = new List<DiceCard>();
        _enemyCards = new List<EnemyCard>();
    }

    public void Set(EnemyData[] enemyData, int[] diceResults, int intuition)
    {
        ShowEnemies(enemyData, intuition);
        ShowDices(diceResults);
    }

    public void ShowEnemies(EnemyData[] enemyData, int intuition)
    {
        for (int i = 0; i < enemyData.Length || i < _enemyCards.Count; i++)
        {
            if (i >= _enemyCards.Count)
            {
                _enemyCards.Add(Instantiate(enemyCardPrefab, enemiesContainer.transform));
            }

            if (i < enemyData.Length)
            {
                _enemyCards[i].gameObject.SetActive(true);
                bool isShowingValue = ((float)intuition / 100) > ((float)i / enemyData.Length);
                _enemyCards[i].SetEnemyCard(i, enemyData[i], isShowingValue);
                _enemyCards[i].OnEnemyCardSelected -= SelectCard;
                _enemyCards[i].OnEnemyCardSelected += SelectCard;
            }
            else
            {
                _enemyCards[i].gameObject.SetActive(false);
            }
        }
    }

    public void ShowEnemyValues(bool isShowing)
    {
        for (int i = 0; i < _enemyCards.Count; i++)
        {
            _enemyCards[i].ShowEnemyValue(isShowing);
        }
    }

    private void SelectCard(int index)
    {
        if (index >= _diceCards.Count) return;
        if (selectedCard < 0) //Check if there is no card selected
        {
            selectedCard = index;
            _diceCards[selectedCard].ShowSelected(true);
        }
        else
        {
            OnCardOderChanged?.Invoke(selectedCard, index);
            _diceCards[selectedCard].ShowSelected(false);
            selectedCard = -1;
        }
    }

    public void ShowDices(int[] diceResults)
    {
        for (int i = 0; i < diceResults.Length || i < _diceCards.Count; i++)
        {
            if (i >= _diceCards.Count)
            {
                _diceCards.Add(Instantiate(diceCardPrefab, dicesResultContainer.transform));
            }

            if (i < diceResults.Length)
            {
                _diceCards[i].gameObject.SetActive(true);
                _diceCards[i].Set(i, diceResults[i], Color.blue);
                _diceCards[i].OnDiceSelected -= SelectCard;
                _diceCards[i].OnDiceSelected += SelectCard;
            }
            else
            {
                _diceCards[i].gameObject.SetActive(false);
            }
        }
    }

    public void AnimateDiceCard(int diceIndex, int result, bool isCritic)
    {
        if (diceIndex >= _diceCards.Count) return;
        if (isCritic)
        {
            _diceCards[diceIndex].Set(diceIndex, result, Color.red);
        }

        StartCoroutine(_diceCards[diceIndex].ShowAnimation());
    }
}