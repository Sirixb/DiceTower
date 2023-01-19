using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

    public void Set(EnemyData[] enemyData, int[] diceResults) //, int intuition)
    {
        ShowEnemies(enemyData.ToList()); //, intuition);
        ShowDices(diceResults);
    }

    public void ShowEnemies(List<EnemyData> enemyData) //, int intuition)
    {
        if (enemyData.Count == 0)
        {
            Debug.LogError("No Enemies");
            return;
        }


        for (int i = 0; i < enemyData.Count || i < _enemyCards.Count; i++)
        {
            if (i >= _enemyCards.Count)
            {
                _enemyCards.Add(Instantiate(enemyCardPrefab, enemiesContainer.transform));
            }

            if (i < enemyData.Count)
            {
                _enemyCards[i].gameObject.SetActive(true);
                //bool isShowingValue = ((intuition - 6)) >= i * 2;
                _enemyCards[i].SetEnemyCard(i, enemyData[i], true);
                _enemyCards[i].OnEnemyCardSelected -= SelectCard;
                _enemyCards[i].OnEnemyCardSelected += SelectCard;
                _enemyCards[i].SetDangerColor(Color.white);
            }
            else
            {
                _enemyCards[i].gameObject.SetActive(false);
            }
        }

        // //TODO THIS IS FOR INTUITION, MAYBE IT'S BETTER TO CHANGE THIS LOGIC IN OTHER SCRIPT
        // List<EnemyData> newEnemyDataList = new List<EnemyData>();
        // newEnemyDataList.AddRange(enemyData);
        // if (intuition >= 2)
        // {
        //     EnemyData minEnemy = FindMinEnemy(newEnemyDataList);
        //
        //     int minEnemyIndex = enemyData.IndexOf(minEnemy);
        //     if (minEnemyIndex >= 0)
        //     {
        //         _enemyCards[minEnemyIndex].SetDangerColor(Color.green);
        //     }
        // }
        //
        // if (intuition >= 4)
        // {
        //     if (newEnemyDataList.Count >= 1)
        //     {
        //         EnemyData maxEnemy = FindMaxEnemy(newEnemyDataList);
        //         int maxEnemyIndex = enemyData.IndexOf(maxEnemy);
        //         if (maxEnemyIndex >= 0)
        //         {
        //             _enemyCards[maxEnemyIndex].SetDangerColor(Color.red);
        //         }
        //     }
        // }
    }

    private EnemyData FindMaxEnemy(List<EnemyData> enemyData)
    {
        var max = enemyData.Max((x) => x.diceResults.Max());
        return enemyData.LastOrDefault(x => x.diceResults.Max() == max);
    }

    private EnemyData FindMinEnemy(List<EnemyData> enemyData)
    {
        var min = enemyData.Min((x) => x.diceResults.Min());
        return enemyData.FirstOrDefault(x => x.diceResults.Min() == min);
    }

    public void ShowEnemyValues(bool isShowing)
    {
        for (int i = 0; i < _enemyCards.Count; i++)
        {
            _enemyCards[i].ShowEnemyValue(isShowing);
        }
    }

    public void UpdateEnemyCard(int index, EnemyData enemyData)
    {
        _enemyCards[index].UpdateStats(enemyData);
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