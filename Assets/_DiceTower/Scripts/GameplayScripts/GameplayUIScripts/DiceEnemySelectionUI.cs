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

    public void Start()
    {
        _diceCards = new List<DiceCard>();
        _enemyCards = new List<EnemyCard>();
    }

    public void Set(EnemyData[] enemyData, int[] diceResults)
    {
        ShowEnemies(enemyData);
        ShowDices(diceResults);
    }

    public void ShowEnemies(EnemyData[] enemyData)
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
                _enemyCards[i].SetEnemyCard(enemyData[i]);
            }
            else
            {
                _enemyCards[i].gameObject.SetActive(false);
            }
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
                _diceCards[i].Set(i, diceResults[i]);
            }
            else
            {
                _diceCards[i].gameObject.SetActive(false);
            }
        }
    }
}