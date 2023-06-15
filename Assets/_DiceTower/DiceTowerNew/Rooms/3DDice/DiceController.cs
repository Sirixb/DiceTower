using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DiceController : MonoBehaviour
{
    [SerializeField] private int requiredDice = 1;
    public GameObject dicePrefab;
    public List<Rotation> dices;

    [Header("Spawn Positions")]
    public Transform[] spawn;

    [Header("Grid Positions")]
    [SerializeField] private Transform[] grid;

    public Vector3[] angles = new Vector3[6];

    [SerializeField] private int countStoppedDice;

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space))
        {
            InstantiateDice();
            SimulatePhysics();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("3DDice");
        }
    }

    private void InstantiateDice()
    {
        for (int i = 0; i < requiredDice; i++)
        {
            Rotation diceRotation = Instantiate(dicePrefab, spawn[i].position, Quaternion.identity).GetComponent<Rotation>();
            diceRotation.name += (i + 1).ToString();
            dices.Add(diceRotation);
        }
    }

    public void SimulatePhysics()
    {
        Physics.autoSimulation = false;
        foreach (var dice in dices)
        {
            dice.SetInitialState();
        }

        for (int i = 0; i < 800; i++)
        {
            Physics.Simulate(Time.fixedDeltaTime);
        }

        for (int i = 0; i < dices.Count; i++)
        {
            Rotation dice = dices[i];
            var index = dice.FindFaceResult();
            Debug.Log("Prediccion: " + dice.GetFaceDetector()[index].name + "   Dice: " + dices[i].name);
        }

        // RotateDice();
        Physics.autoSimulation = true;

        foreach (var dice in dices)
        {
            // dice.RotateDice();
            dice.SetPreviousState();
            dice.OnStop = CountStoppedDice;
        }
    }

    private void CountStoppedDice(int count)
    {
        countStoppedDice += count;
        Debug.Log("One dices Stop: " + countStoppedDice);
        AllDicesStop();
    }

    public void AllDicesStop()
    {
        if (countStoppedDice == dices.Count)
        {
            Debug.Log("All dices Stop");
            StartCoroutine(SetToGrid());
        }
    }

    private IEnumerator SetToGrid()
    {
        yield return new WaitForSeconds(1f);

        List<Coroutine> moveCoroutines = new List<Coroutine>();

        for (int i = 0; i < dices.Count; i++)
        {
            Rotation dice = dices[i];
            // while (dice.MoveDiceToGrid(grid[i].position))
            // {
            // 	yield return null;
            // };
            Coroutine moveCoroutine = StartCoroutine(dice.MoveDiceToGrid(grid[i].position, angles));
            moveCoroutines.Add(moveCoroutine);
        }

        foreach (var coroutine in moveCoroutines)
        {
            yield return coroutine;
        }

        Debug.Log("Show dices");
    }
}
