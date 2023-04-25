using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using UnityEngine;

public class DiceEnemySelectionUI : MonoBehaviour
{
    [SerializeField] private List<DiceCard> _diceCards;
    [SerializeField] private List<EnemyCard> _enemyCards;

    [SerializeField] private DiceCard diceCardPrefab;
    [SerializeField] private EnemyCard enemyCardPrefab;

    [SerializeField] private GameObject enemiesContainer;
    [SerializeField] private GameObject dicesResultContainer;
    
    public List<PairedCards> pairedCards;
    [System.Serializable] 
    public class PairedCards
    {
        public DiceCard diceCard;
        public EnemyCard enemyCard;

        public PairedCards(DiceCard diceCard, EnemyCard enemyCard)
        {
            this.diceCard = diceCard;
            this.enemyCard = enemyCard;
        }
    }
    

    private int selectedCard = -1;
    public event Action<int, int> OnCardOderChanged;
    public event Action<List<PairedCards>> OnAllCardsPaired;

    private EnemyCard selectedEnemyCard;
    private DiceCard selectedDiceCard;

    public void Start()
    {
        _diceCards = new List<DiceCard>();
        _enemyCards = new List<EnemyCard>();
        pairedCards = new List<PairedCards>();
    }

    public void Set(EnemyData[] enemyData) //, int intuition)
    {
        ShowEnemies(enemyData.ToList());
    }

    public void ShowEnemies(List<EnemyData> enemyData) //, int intuition)
    {
        ClearEnemyCards();
        if (enemyData.Count == 0)
        {
            Debug.LogError("No Enemies");
            return;
        }

        for (int i = 0; i < enemyData.Count; i++)
        {
            EnemyCard newEnemyCard = Instantiate(enemyCardPrefab, enemiesContainer.transform);
            newEnemyCard.SetEnemyCard(i, enemyData[i], true);
            newEnemyCard.OnEnemyCardSelected -= OnSelectEnemyCard;
            newEnemyCard.OnEnemyCardSelected += OnSelectEnemyCard;
            newEnemyCard.SetDangerColor(Color.white);
            _enemyCards.Add(newEnemyCard);
        }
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

    private void DeselectAllEnemyCards()
    {
        foreach (EnemyCard enemyCard in _enemyCards)
        {
            enemyCard.ShowSelected(false);
            enemyCard.SetInteractable(true);
        }

        selectedEnemyCard = null;
    }
    
    private void DeselectAllDiceCards()
    {
        foreach (DiceCard diceCard in _diceCards)
        {
            diceCard.ShowSelected(false);
            diceCard.SetInteractable(true);
        }
        selectedDiceCard = null;
    }
    public void SetAllDiceCards(bool state)
    {
        foreach (DiceCard diceCard in _diceCards)
        {
            diceCard.gameObject.SetActive(state);
        }
        selectedDiceCard = null;
    }

    public void ResetAllSelections()
    {
        DeselectAllDiceCards();
        DeselectAllEnemyCards();
        pairedCards.Clear();
        ClearDiceCards();
    }

    private void ClearDiceCards()
    {
        for (int i = 0; i < _diceCards.Count; i++)
        {
            Destroy(_diceCards[i].gameObject);
        }
        _diceCards.Clear();
    }
    
    private void ClearEnemyCards()
    {
        for (int i = 0; i < _enemyCards.Count; i++)
        {
            DestroyImmediate(_enemyCards[i].gameObject);
        }
        _enemyCards.Clear();
    }

    private void OnSelectEnemyCard(int index)
    {
        if (index >= _enemyCards.Count)
        {
            return;
        }

        if (selectedEnemyCard == null)
        {
            _enemyCards[index].ShowSelected(true);
            selectedEnemyCard = _enemyCards[index];
            PairCards();
        }
        else
        {
            selectedEnemyCard.ShowSelected(false);
            selectedEnemyCard.SetInteractable(true);
            selectedEnemyCard = null;
        }
    }

    private void SelectDiceCard(int index)
    {
        if (index >= _diceCards.Count)
        {
            return;
        };

        if (selectedDiceCard == null)
        {
            _diceCards[index].ShowSelected(true);
            selectedDiceCard = _diceCards[index];
            PairCards();
        }
        else
        {
            selectedDiceCard.ShowSelected(false);
            selectedDiceCard.SetInteractable(true);
            selectedDiceCard = null;
        }
    }

    private void PairCards()
    {
        if (selectedEnemyCard != null)
        {
            if (selectedDiceCard != null)
            {
                pairedCards.Add(new PairedCards(selectedDiceCard, selectedEnemyCard));
                selectedEnemyCard.SetInteractable(false);
                selectedDiceCard.SetInteractable(false);
                selectedEnemyCard = null;
                selectedDiceCard = null;
                CheckCompleteCardSelection();
            }
        }
    }

    private void CheckCompleteCardSelection()
    {
        if (pairedCards.Count == _diceCards.Count)
        {
            //JLJ - send Calculate
            OnAllCardsPaired?.Invoke(pairedCards);
        }
    }

    public void ShowDices(List<DiceResponse> diceResults)
    {
        if (diceResults.Count == 0)
        {
            Debug.LogError("No Dice Results");
        }
        
        ClearDiceCards();
        
        for (int i = 0; i < diceResults.Count; i++)
        {

            DiceCard newDiceCard = Instantiate(diceCardPrefab, dicesResultContainer.transform);
            newDiceCard.gameObject.SetActive(true);
            newDiceCard.Set(i, diceResults[i], Color.blue);
            newDiceCard.OnDiceSelected -= SelectDiceCard;
            newDiceCard.OnDiceSelected += SelectDiceCard;
            _diceCards.Add(newDiceCard);
        }
    }

    public void AnimateDiceCard(int diceIndex, DiceResponse result, bool isCritic)
    {
        if (diceIndex >= _diceCards.Count) return;
        if (isCritic)
        {
            _diceCards[diceIndex].Set(diceIndex, result, Color.red);
        }

        StartCoroutine(_diceCards[diceIndex].ShowAnimation());
    }
}