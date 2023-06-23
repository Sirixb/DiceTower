using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiceTowerNew
{
	public partial class DiceController3D : MonoBehaviour
	{
		[SerializeField] private int requiredDice = 1;
		public GameObject dicePrefab;
		public List<Rotation> dices;

		[Header("Spawn Positions")]
		public Transform[] spawn;

		[Header("Grid Positions")]
		[SerializeField] private Transform[] grid1;
		[SerializeField] private Transform[] grid2;
		[SerializeField] private Transform[] grid3;
		[SerializeField] private Transform[] grid4;
		[SerializeField] private Transform[] grid5;
		[SerializeField] private Transform[] grid6;

		public Vector3[] angles = new Vector3[6];

		[SerializeField] private int countStoppedDice;

		public bool IsDiceRolling { get; set; }

		void Update()
		{
			//Debug.Log(":::::::::<color=red>Delete</color> this section only test::::::::::");
			//if (Input.GetKeyDown(KeyCode.Space))
			//{
			//	// RollDice(requiredDice);
			//}

			//if (Input.GetKeyDown(KeyCode.R))
			//{
			//	// SceneManager.LoadScene("3DDice");

			//	// ClearDices();
			//}
		}

		private void ClearDices()
		{
			foreach (var dice in dices)
			{
				Destroy(dice.gameObject);
			}
			dices.Clear();
		}

		public void RollDice(int dices)
		{
			requiredDice = dices;
			IsDiceRolling = true;
			CreateDice();
			SimulatePhysics();
		}

		private void CreateDice()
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

		private void AllDicesStop()
		{
			if (countStoppedDice == dices.Count)
			{
				Debug.Log("All dices Stop");
				StartCoroutine(SetToGrid());
				countStoppedDice = 0;
			}
		}

		private IEnumerator SetToGrid()
		{
				
			yield return new WaitForSeconds(.2f);

			List<Coroutine> moveCoroutines = new List<Coroutine>();

			Transform[] gridSelected = new Transform[0];
				switch (dices.Count)
				{
					case 1:
						gridSelected = grid1;
						break;
					case 2:
						gridSelected = grid2;
						break;
					case 3:
						gridSelected = grid3;
						break;
					case 4:
						gridSelected = grid4;
						break;
					case 5:
						gridSelected = grid5;
						break;
					case 6:
						gridSelected = grid6;
						break;
					default:
						break;
				}

			for (int i = 0; i < dices.Count; i++)
			{
				Rotation dice = dices[i];
				Coroutine moveCoroutine = StartCoroutine(dice.MoveDiceToGrid(gridSelected[i].position, angles));
				moveCoroutines.Add(moveCoroutine);
			}

			foreach (var coroutine in moveCoroutines)
			{
				yield return coroutine;
			}

			for (int i = 0; i < dices.Count; i++)
			{
				var dynamic = dices[i].GetComponent<DiceDynamicFace>();

				if(dynamic != null)
				{
					dynamic.SetFaceValueDynamic(_diceNumbers[dices.Count - 1 - i].Item1.DieValue.ToString());
                }
            }

			yield return new WaitForSeconds(1f);
			Debug.Log("Show dices");

			// StartCoroutine(SetSizeToGrid());
			yield return new WaitForSeconds(.5f);
			IsDiceRolling = false;
			ClearDices();
		}
	}
}