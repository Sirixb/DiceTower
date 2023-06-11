using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiceInstantiate : MonoBehaviour
{
	public Transform spawn;
	public GameObject dice;

	public List<Rotation> list;
	void Start()
	{
		for (int i = 0; i < 2; i++)
		{
		   Rotation diceRotation = Instantiate(dice, spawn.position, Quaternion.identity).GetComponent<Rotation>();
		   list.Add(diceRotation);
		}
		SimulatePhysics();
	}

	// Update is called once per frame
	void Update()
	{

		if (Input.GetKeyDown(KeyCode.S))
		{
			for (int i = 0; i < 2; i++)
			{
				Instantiate(dice, spawn.position, Quaternion.identity);
			}
		}
	}
	public void SimulatePhysics()
	{
		Physics.autoSimulation = false;
		// SetInitialState();
		// Debug.Log("Simulacion activada: "+transform.position);
		for (int i = 0; i < 800; i++)
		{
			Physics.Simulate(Time.fixedDeltaTime);
		}
		// Debug.Log("Simulacion terminada: "+transform.position);
		// indexResult = FindFaceResult();
		// Debug.Log("Prediccion: " + faceDetector[indexResult].name);
		// RotateDice();
		Physics.autoSimulation = true;
		// transform.position = initialTransformPosition;
		// transform.rotation = initialTransformRotation;
		// Debug.Log("Simulacion terminada e inicia motor: "+transform.position);
		// SetNewState();

	}

}
