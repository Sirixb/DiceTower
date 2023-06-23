using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiceTowerNew
{
	public class DiceController3D : MonoBehaviour
	{
		[Range(1,6)]
		[SerializeField] private int requiredDice = 1;
		public GameObject dicePrefab;
		[HideInInspector]
		public List<Dice3D> dices;

		[Space(5)]
		[Header("Spawn dice Positions")]
		public Transform[] spawn;

		[Header("Angles to aling dice in grid")]
		public Vector3[] angles = new Vector3[6];

		[Header("Grid dice positions")]
		[SerializeField] private Transform[] grid1;
		[SerializeField] private Transform[] grid2;
		[SerializeField] private Transform[] grid3;
		[SerializeField] private Transform[] grid4;
		[SerializeField] private Transform[] grid5;
		[SerializeField] private Transform[] grid6;
		
		[Header("Face Icons")]
		[SerializeField] private IconEquipmentDB diceIcons;
		
		private int countStoppedDice;
		public bool IsDiceRolling { get; set; }
		private EquipmentFace[] equipmentDiceFace;


		void Update()
		{
			// Debug.Log(":::::::::<color=red>Delete</color> this section only test::::::::::");
			// if (Input.GetKeyDown(KeyCode.Space))
			// {
			// 	RollDice(requiredDice,null);
			// }

			// if (Input.GetKeyDown(KeyCode.R))
			// {
			// 	SceneManager.LoadScene("3DDice");
			// }
		}
		
		//Main method
		public void RollDice(int dices, EquipmentFace[] equipmentFace)
		{
			IsDiceRolling = true;
			requiredDice = dices;
			equipmentDiceFace = equipmentFace;

			CreateDice();
			SimulatePhysics();
		}

		//Test 
		private void ShowEquipmentValues()
		{
			for (int i = 0; i < equipmentDiceFace.Length; i++)
			{
				EquipmentFace item = equipmentDiceFace[i];

				for (int o = 0; o < item.Dices.Length; o++)
				{
					Debug.Log("Equipment Faces: " + item.Dices[o].DieValue + " " + item.EquipmentType);

				}
			}
		}

		private void CreateDice()
		{
			for (int i = 0; i < requiredDice; i++)
			{
				Dice3D dice3d = Instantiate(dicePrefab, spawn[i].position, Quaternion.identity).GetComponent<Dice3D>();
				dice3d.name += (i + 1).ToString();
				dice3d.Config(this);

				// Assign icon and face number
				for (int o = 0; o < dice3d.faceValue.Length; o++)
				{
					dice3d.faceValue[o].text = equipmentDiceFace[i].Dices[o].DieValue.ToString();
					dice3d.faceIcon[o].sprite = diceIcons.GetSpriteById(equipmentDiceFace[i].EquipmentType.ToString());
				}

				dices.Add(dice3d);
			}
		}

		public void SimulatePhysics()
		{
			Physics.autoSimulation = false;
			foreach (var dice in dices)
			{
				dice.SetDiceState();
			}

			for (int i = 0; i < 800; i++)
			{
				Physics.Simulate(Time.fixedDeltaTime);
			}

			for (int i = 0; i < dices.Count; i++)
			{
				Dice3D dice = dices[i];
				var index = dice.FindFaceResult();
				Debug.Log("Prediccion: " + dice.GetFaceDetector()[index].name + "   Dice: " + dices[i].name);
			}

			Physics.autoSimulation = true;

			foreach (var dice in dices)
			{
				dice.Rotate(dice.desiredFace);
				dice.SetInitialDiceState();
				dice.OnStop = CountStoppedDice;
			}
		}

		//Call by each dice
		private void CountStoppedDice(int count)
		{
			countStoppedDice += count;
			AllDicesStop();
		}

		private void AllDicesStop()
		{
			if (countStoppedDice == dices.Count)
			{
				StartCoroutine(SetDiceToGrid());
				countStoppedDice = 0;
			}
		}

		private IEnumerator SetDiceToGrid()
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

			//Move and show dice result
			for (int i = 0; i < dices.Count; i++)
			{
				Dice3D dice = dices[i];
				Coroutine moveCoroutine = StartCoroutine(dice.MoveDiceToGrid(gridSelected[i].position, angles));
				moveCoroutines.Add(moveCoroutine);
			}

			foreach (var coroutine in moveCoroutines)
			{
				yield return coroutine;
			}

			yield return new WaitForSeconds(1.5f);

			IsDiceRolling = false;
			ClearDices();
		}
		
		private void ClearDices()
		{
			foreach (var dice in dices)
			{
				Destroy(dice.gameObject);
			}
			dices.Clear();
		}
	}
}