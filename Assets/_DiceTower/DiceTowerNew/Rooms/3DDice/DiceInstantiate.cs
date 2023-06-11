using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DiceInstantiate : MonoBehaviour
{
    public Transform[] spawn;
    // public Transform spawn;
    public GameObject dice;

    public List<Rotation> dices;
    public int diceCount = 1;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space))
        {
            for (int i = 0; i < diceCount; i++)
            {
                Rotation diceRotation = Instantiate(dice, spawn[i].position, Quaternion.identity).GetComponent<Rotation>();
                diceRotation.name += (i+1).ToString();
                dices.Add(diceRotation);
            }
            SimulatePhysics();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("3DDice");

        }

    }
    public void SimulatePhysics()
    {
        Physics.autoSimulation = false;
        foreach (var dice in dices)
        {
            dice.SetInitialState();
        }
        // SetInitialState();
        // Debug.Log("Simulacion activada: "+transform.position);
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
        // Debug.Log("Simulacion terminada: "+transform.position);
        // indexResult = FindFaceResult();
        // Debug.Log("Prediccion: " + faceDetector[indexResult].name);
        // RotateDice();
        Physics.autoSimulation = true;

        foreach (var dice in dices)
        {
            dice.transform.position = dice.initialTransformPosition;
            dice.transform.rotation = dice.initialTransformRotation;
            dice.SetNewState();
        }

        // transform.position = initialTransformPosition;
        // transform.rotation = initialTransformRotation;
        // Debug.Log("Simulacion terminada e inicia motor: "+transform.position);
        // SetNewState();

    }

}
