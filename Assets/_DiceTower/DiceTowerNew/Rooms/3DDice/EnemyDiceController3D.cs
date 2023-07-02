using DG.Tweening;
using PixelCrushers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiceTowerNew
{
	public partial class EnemyDiceController3D : MonoBehaviour
	{
		public GameObject dicePrefab;

		[Header("Face Icons")]
		[SerializeField] private IconEquipmentDB diceIcons;

        [Header("Recording animation dice")]
        [SerializeField] private int recordingFrameLeght = 800;

        [Header("Testing")]
        [SerializeField] private bool testingDice = false;

        private Dictionary<IEnemyBase, Dice3D[]> _diceDictionary;
		private List<RecordedAnimation> recordingData;

        private int countStoppedDice;
        public bool IsDiceRolling { get; set; }

        //Main method
        public async Task<Dictionary<IEnemyBase, Dice3D[]>> RollDice(Dictionary<IEnemyBase, Equipment3D[]> enemiesCompendiumDictionary)
		{
            _diceDictionary = new();
            recordingData = new();
            IsDiceRolling = true;
			var totalDiceCount = enemiesCompendiumDictionary.Select(x => x.Value.Length).Sum();

			// Create a list of recorded animation for the total dice count registered
            for (int i = 0; i < totalDiceCount; i++)
			{
				recordingData.Add(new RecordedAnimation());
			}

			// Iterate for each enemy data and create enemy dice instance according the information
			foreach (var item in enemiesCompendiumDictionary)
			{
                _diceDictionary.Add(item.Key, CreateEnemyDice(item.Key.EnemyUIControl.ElementParent, item.Value));
			}

			//SimulatePhysics();
			await DiceRotation();

            return _diceDictionary;
        }

		public async Task DiceRotation()
		{
            // Get a reference of every evemy dice instantiated
            var allDice = _diceDictionary.SelectMany(x => x.Value).ToArray();
			var completedSequences = 0;

			// Rotate the dice for a random time
			for (var i = 0; i < allDice.Length; i++)
			{
				var die3D = allDice[i];
				var diceSecuence = DOTween.Sequence();
                diceSecuence.onComplete += () => completedSequences += 1;

                diceSecuence.Append(die3D.transform.DORotate(Vector3.one * 360, 0.4f, RotateMode.FastBeyond360).SetEase(Ease.Linear).SetLoops(7));
                diceSecuence.Append(die3D.transform.DORotate(die3D.angles[die3D.desiredFace], 1.50f, RotateMode.FastBeyond360).SetEase(Ease.OutElastic));
            }

			// Wait until all dice are completed
			while (completedSequences < allDice.Length)
			{
				await Task.Yield();
			}
        }

		////Test 
		//private void ShowEquipmentValues(EquipmentFace[] equipmentFaces)
		//{
		//	for (int i = 0; i < equipmentFaces.Length; i++)
		//	{
		//		EquipmentFace item = equipmentFaces[i];

		//		for (int o = 0; o < item.Dices.Length; o++)
		//		{
		//			Debug.Log("Equipment Faces: " + item.Dices[o].DieValue + " " + item.EquipmentType + " Position " + item.RandomFacePosition + " Value " + item.FaceValue.DieValue);

		//		}
		//	}
		//}

		private Dice3D[] CreateEnemyDice(Transform parent, Equipment3D[] equipmentsInfo)
		{
			var diceInstances = new List<Dice3D>();
			for (int i = 0; i < equipmentsInfo.Length; i++)
			{
				var equipment = equipmentsInfo[i];
				//var weakness = equipment.Effect;

				var newParent = CreateVoidParent();
                var dice3d = Instantiate(dicePrefab, newParent).GetComponent<Dice3D>();
				var realHeight = (1 * newParent.rect.height) / dice3d.DieBound.size.y;

				dice3d.transform.localScale = Vector3.one * realHeight;

                dice3d.name += (i + 1).ToString();
				dice3d.desiredFace = equipment.RandomFacePosition;

				// TODO: Check if is necessary to save the index into the equipment value
                dice3d.Config(EntityDiceType.Enemy, i/* equipmentDiceFace[i].EntityDiceType *//*, weakness*/);

				// Assign icon and face number
				for (int o = 0; o < dice3d.faceValue.Length; o++)
				{
#if UNITY_EDITOR
					if (testingDice)
						break;
#endif
					dice3d.faceValue[o].text = equipment.Faces[o].DieValue.ToString();
					dice3d.faceIcon[o].sprite = diceIcons.GetSpriteById(equipment.EquipmentType.ToString());
				}

                diceInstances.Add(dice3d);
			}
			return diceInstances.ToArray();

			RectTransform CreateVoidParent()
			{ 
				var newParent = new GameObject("EnemyDieParent").AddComponent<RectTransform>();
				newParent.SetParent(parent);
				newParent.transform.localPosition = Vector3.zero + new Vector3(0, 0, 5);
				newParent.transform.localScale = Vector3.one;

				newParent.sizeDelta = Vector3.one;
                newParent.anchorMin = new Vector2(0.5f, 0);
                newParent.anchorMax = new Vector2(0.5f, 1);
                newParent.offsetMin = newParent.offsetMax = Vector2.zero;

				newParent.sizeDelta = new(newParent.rect.height, newParent.sizeDelta.y);

				return newParent;
            }
		}

		public void SimulatePhysics()
		{
			// Get a reference of every evemy dice instantiated
			var allDice = _diceDictionary.SelectMany(x => x.Value).ToArray();

			Physics.autoSimulation = false;

			foreach (var dice in _diceDictionary.SelectMany(x => x.Value))
			{
				dice.SetDiceState();
			}

			//Record Dice Simulation
			for (int i = 0; i < recordingFrameLeght; i++)
			{
				for (int j = 0; j < allDice.Length; j++)
				{
					Vector3 position = allDice[j].transform.position;
					Quaternion rotation = allDice[j].transform.rotation;
					bool hasStopped = allDice[j].CheckDiceHasStopped();
					// print(dices[j].name + hasStopped);
					RecordedFrame frame = new RecordedFrame(position, rotation, hasStopped);
					recordingData[j].recordedAnimation.Add(frame);
				}

				Physics.Simulate(Time.fixedDeltaTime);
			}

			// Iterate foreach dice and set the face to show
			for (int i = 0; i < allDice.Length; i++)
			{
				var currentDice = allDice[i];

				var faceResultIndex = currentDice.FindFaceResult();
				Debug.Log("Prediccion: " + currentDice.GetFaceDetector()[faceResultIndex].name + "   Dice: " + currentDice.name);
			}

			//for (int i = 0; i < dices.Count; i++)
			//{
			//	var dynamic = dices[i].GetComponent<DiceDynamicFace>();

			//	if(dynamic != null)
			//	{
			//		dynamic.SetFaceValueDynamic(_diceNumbers[dices.Count - 1 - i].Item1.DieValue.ToString());
			//  }
			//}

			//yield return new WaitForSeconds(1f);
			//Debug.Log("Show dices");

			Physics.autoSimulation = true;

			//Replay Dice Simulation
			foreach (var dice in allDice)
			{
				dice.Rotate(dice.desiredFace);
				dice.DisablePhysics();
				dice.SetInitialDiceState();
				dice.OnStop = CountStoppedDice;
			}

			StartCoroutine(PlayDiceAnimations());
		}

		private IEnumerator PlayDiceAnimations()
		{
            // Get a reference of every evemy dice instantiated
            var allDice = _diceDictionary.SelectMany(x => x.Value).ToArray();

			// TODO: CHECK IF THE RECORDING NEEDS TO HAVE A STRENGHT LINK WITH THE DIE INSTANTIATED
            for (int i = 0; i < recordingFrameLeght; i++)
			{
				for (int j = 0; j < recordingData.Count; j++)
				{
					Vector3 position = recordingData[j].recordedAnimation[i].position;
					Quaternion rotation = recordingData[j].recordedAnimation[i].rotation;
                    allDice[j].transform.position = position;
                    allDice[j].transform.rotation = rotation;

					if (recordingData[j].recordedAnimation[i].isNotMoving == true)
					{
                        // Debug.Log("Dado quieto: " + dices[j].name);
                        allDice[j].CheckDiceState();
						continue;
					}
				}
				//All dices stopped?
				if (countStoppedDice == _diceDictionary.Count)
				{
					AllDicesStop();
					break;
				}

				yield return new WaitForFixedUpdate();
			}
		}

		//Call by each dice
		private void CountStoppedDice(int count)
		{
			countStoppedDice += count;
		}

		private void AllDicesStop()
		{
			StartCoroutine(SetDiceToGrid());
			countStoppedDice = 0;
			recordingData.Clear();
		}

		private IEnumerator SetDiceToGrid()
		{
            // Get a reference of every evemy dice instantiated
            var allDice = _diceDictionary.SelectMany(x => x.Value).ToArray();

            yield return new WaitForSeconds(.2f);

			List<Coroutine> moveCoroutines = new List<Coroutine>();

			Transform[] gridSelected = new Transform[0];
			//switch (_diceDictionary.Count)
			//{
			//	case 1:
			//		gridSelected = grid1;
			//		break;
			//	case 2:
			//		gridSelected = grid2;
			//		break;
			//	case 3:
			//		gridSelected = grid3;
			//		break;
			//	case 4:
			//		gridSelected = grid4;
			//		break;
			//	case 5:
			//		gridSelected = grid5;
			//		break;
			//	case 6:
			//		gridSelected = grid6;
			//		break;
			//	default:
			//		break;
			//}

			//Move and show dice result
			for (int i = 0; i < allDice.Length; i++)
			{
				Dice3D dice = allDice[i];
				Coroutine moveCoroutine = StartCoroutine(dice.MoveDiceToGrid(dice.transform.position));
				moveCoroutines.Add(moveCoroutine);
			}

			foreach (var coroutine in moveCoroutines)
			{
				yield return coroutine;
			}

			yield return new WaitForSeconds(1.5f);

			IsDiceRolling = false;
			//ClearDices();
		}

		private void ClearDices()
		{
            // Get a reference of every evemy dice instantiated
            var allDice = _diceDictionary.SelectMany(x => x.Value).ToArray();

            foreach (var dice in allDice)
			{
				Destroy(dice.gameObject);
			}
			_diceDictionary.Clear();
		}

		[Serializable]
		public class RecordedAnimation
		{
			public EntityDiceType entityDiceType;
			public List<RecordedFrame> recordedAnimation = new List<RecordedFrame>();
			public RecordedAnimation() { }
		}

		[Serializable]
		public class RecordedFrame
		{
			public Vector3 position;
			public Quaternion rotation;
			public bool isNotMoving;
			public RecordedFrame(Vector3 position, Quaternion rotation, bool isContactWithArena)
			{
				this.position = position;
				this.rotation = rotation;
				this.isNotMoving = isContactWithArena;
			}
		}
	}
}