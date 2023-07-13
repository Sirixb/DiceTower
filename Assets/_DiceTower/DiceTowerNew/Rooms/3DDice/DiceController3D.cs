using CBS.UI;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiceTowerNew
{
	public partial class DiceController3D : MonoBehaviour
	{
		[Range(1, 6)][SerializeField] private int requiredDice = 1;
		public GameObject dicePrefab;
		[HideInInspector] public List<Dice3D> dices;

		[Space(5)]
		[Header("Spawn player dice Positions")]
		public Transform[] spawn;


		[Header("Grid player dice positions")]
		[SerializeField] private Transform[] grid1;
		[SerializeField] private Transform[] grid2;
		[SerializeField] private Transform[] grid3;
		[SerializeField] private Transform[] grid4;
		[SerializeField] private Transform[] grid5;
		[SerializeField] private Transform[] grid6;

		[Header("Face Icons")]
		[SerializeField] private IconEquipmentDB diceIcons;

        private Camera _canvasCamera, _diceCamera;
        private Canvas _canvas;
        private bool _willDiceAreInCanvas;
        private int countStoppedDice;
		public bool IsDiceRolling { get; set; }
		private Equipment3D[] equipmentDiceFace;


		[Header("Recording animation dice")]
		[SerializeField] private int recordingFrameLeght = 800;
		[SerializeField] private List<RecordedAnimation> recordingData;

		[Header("Testing")]
		[SerializeField] private bool testingDice = false;

        private void Start()
        {
			ClearDices();
            _diceCamera = GameObject.Find("Dice3DCamera").GetComponent<Camera>();
        }

		//		void Update()
		//		{
		//#if UNITY_EDITOR
		//			// testingDice = true;
		//			Debug.Log(":::::::::<color=red>Delete</color> this section and turn False testingDice: " + testingDice);
		//			if (testingDice)
		//			{
		//				if (Input.GetKeyDown(KeyCode.Space))
		//				{
		//					RollDice(requiredDice, null);
		//				}

		//				if (Input.GetKeyDown(KeyCode.R))
		//				{

		//					SceneManager.LoadScene("3DDice");
		//				}
		//			}
		//#endif
		//		}

		public void Configure(Camera canvasCamera, Canvas canvas)
		{
			_canvasCamera = canvasCamera;
			_canvas = canvas;
        }

        //Main method
        public void RollDice(int dices, Equipment3D[] equipmentFace)
		{
			IsDiceRolling = true;
			requiredDice = dices;
			equipmentDiceFace = equipmentFace;
			recordingData = new();
			this.dices = new();

            for (int i = 0; i < requiredDice; i++)
			{
				recordingData.Add(new RecordedAnimation());
			}

			CreateDice();
			SimulatePhysics();
		}

		//Test 
		private void ShowEquipmentValues()
		{
			for (int i = 0; i < equipmentDiceFace.Length; i++)
			{
				Equipment3D item = equipmentDiceFace[i];

				for (int o = 0; o < item.Faces.Length; o++)
				{
					Debug.Log("Equipment Faces: " + item.Faces[o].DieValue + " " + item.EquipmentType + " Position " + item.RandomFacePosition + " Value " + item.FaceValue.DieValue);

				}
			}
		}

		private void CreateDice()
		{
			for (int i = 0; i < requiredDice; i++)
			{
				Dice3D dice3d = Instantiate(dicePrefab, spawn[i].position, Quaternion.identity).GetComponent<Dice3D>();
                dice3d.name += (i + 1).ToString();
				dice3d.Config(EntityDiceType.Player, i/* equipmentDiceFace[i].EntityDiceType */, equipmentDiceFace[i].Effect);

				// Assign icon and face number
				for (int o = 0; o < dice3d.faceValue.Length; o++)
				{
#if UNITY_EDITOR
					if (testingDice)
						break;
#endif
					dice3d.faceValue[o].text = equipmentDiceFace[i].Faces[o].DieValue.ToString();
					dice3d.faceIcon[o].sprite = diceIcons.GetSpriteById(equipmentDiceFace[i].EquipmentType.ToString());
					dice3d.desiredFace = equipmentDiceFace[i].RandomFacePosition;
				}

				dices.Add(dice3d);
			}
            _willDiceAreInCanvas = false;
        }

        public async Task SetDiceParent(RectTransform newParent, int dieIndex, bool isUsingWorldDieAngles, float timeToArrive = 0f, Ease ease = Ease.Linear)
        {
            var dice3D = dices.FirstOrDefault(x => x.DieIndex == dieIndex);
			var childStoredScale = dice3D.ChildMesh.transform.localScale;
            var selectedFaceIndex = equipmentDiceFace.FirstOrDefault(x => x.EquipmentIndex == dice3D.DieIndex).RandomFacePosition;

            dice3D.SetChildSize(isUsingWorldDieAngles ? Vector3.one : dice3D.InitialMeshSize);

			// If the dice is not in the canvas, we need to convert the world position to canvas position and scale the dice too
            if (isUsingWorldDieAngles && !_willDiceAreInCanvas)
            {
                var dieCanvasPosition = _diceCamera.WorldToScreenPoint(dice3D.transform.position);
                var ScreenPosition = _canvasCamera.ScreenToWorldPoint(dieCanvasPosition);
                dice3D.transform.position = ScreenPosition;

				// Get the lossy scale of the dice and multiply by the scale of the child mesh
                var newLossyScale = dice3D.transform.lossyScale;
                newLossyScale.Scale(childStoredScale);

				var dieSizeByCanvas = newLossyScale * (_canvasCamera.orthographicSize / _diceCamera.orthographicSize);
				dice3D.transform.parent = null;
                dice3D.transform.localScale = dieSizeByCanvas;
            }

			// Change the state of the last parent asignation of the dice
            _willDiceAreInCanvas = isUsingWorldDieAngles;

			// create void Rect Transform parent to scale properly the dice
            var voidParent = CreateVoidParent();
            dice3D.transform.SetParent(voidParent);

            // Rotate the die
            if (isUsingWorldDieAngles)
			{
                // Modify the die depth to be in front of every 3D element (simulating order in layer with 3D elements)
                var position = dice3D.transform.position;
                position.z = Consts.DieDepth - dieIndex;
                dice3D.transform.position = position;

                dice3D.RotateDirectly(selectedFaceIndex);
			}
            else
			{ 
				dice3D.RotateOnSimulate(selectedFaceIndex);
			}

			// Move and scale the dice to the new parent
            var realHeight = (1 * newParent.rect.height) / dice3D.DieBound.size.y;
            if (timeToArrive > 0)
            {
                var isTargetReached = (movementX: false, movementY: false, rotation: false);

                var moveTweenerX = dice3D.transform.DOLocalMoveX(0, timeToArrive).SetEase(ease);
				moveTweenerX.onComplete += () => isTargetReached.movementX = true;
				
				var moveTweenerY = dice3D.transform.DOLocalMoveY(0, timeToArrive).SetEase(ease);
				moveTweenerY.onComplete += () => isTargetReached.movementY = true;

                var rotationTweener = dice3D.transform.DOScale(realHeight, timeToArrive);
                rotationTweener.onComplete += () => isTargetReached.rotation = true;

				while (!isTargetReached.movementX && !isTargetReached.movementY && !isTargetReached.rotation)
				{
					await Task.Yield();
				}
            }
            else
            {
                dice3D.transform.localPosition = Vector2.zero;
				dice3D.transform.localScale = Vector3.one * realHeight;
            }


            RectTransform CreateVoidParent()
            {
                var voidNewParent = new GameObject("HeroDieParent").AddComponent<RectTransform>();
                voidNewParent.SetParent(newParent);
                voidNewParent.transform.localPosition = Vector3.zero + new Vector3(0, 0, 5);
                voidNewParent.transform.localScale = Vector3.one;

                voidNewParent.sizeDelta = Vector3.one;
                voidNewParent.anchorMin = new Vector2(0.5f, 0);
                voidNewParent.anchorMax = new Vector2(0.5f, 1);
                voidNewParent.offsetMin = voidNewParent.offsetMax = Vector2.zero;

                voidNewParent.sizeDelta = new(newParent.rect.height, newParent.rect.height);

                return voidNewParent;
            }
        }

        public void SimulatePhysics()
		{

			Physics.autoSimulation = false;

			foreach (var dice in dices)
			{
				dice.SetDiceState();
			}

			//Record Dice Simulation
			for (int i = 0; i < recordingFrameLeght; i++)
			{
				for (int j = 0; j < dices.Count; j++)
				{
					Vector3 position = dices[j].transform.position;
					Quaternion rotation = dices[j].transform.rotation;
					bool hasStopped = dices[j].CheckDiceHasStopped();
					// print(dices[j].name + hasStopped);
					RecordedFrame frame = new RecordedFrame(position, rotation, hasStopped);
					recordingData[j].recordedAnimation.Add(frame);
				}

				Physics.Simulate(Time.fixedDeltaTime);
			}


			//Face predicction
			for (int i = 0; i < dices.Count; i++)
			{
				Dice3D dice = dices[i];
				var index = dice.FindFaceResult();
				Debug.Log("Prediccion: " + dice.GetFaceDetector()[index].name + "   Dice: " + dices[i].name);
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
			foreach (var dice in dices)
			{
				dice.RotateOnSimulate(dice.desiredFace);
				dice.DisablePhysics();
				dice.SetInitialDiceState();
				dice.OnStop = CountStoppedDice;
			}

			StartCoroutine(PlayDiceAnimations());
		}

		private IEnumerator PlayDiceAnimations()
		{

			for (int i = 0; i < recordingFrameLeght; i++)
			{
				for (int j = 0; j < recordingData.Count; j++)
				{
					Vector3 position = recordingData[j].recordedAnimation[i].position;
					Quaternion rotation = recordingData[j].recordedAnimation[i].rotation;
					dices[j].transform.position = position;
					dices[j].transform.rotation = rotation;

					if (recordingData[j].recordedAnimation[i].isNotMoving == true)
					{
						// Debug.Log("Dado quieto: " + dices[j].name);
						dices[j].CheckDiceState();
						continue;
					}
				}
				//All dices stopped?
				if (countStoppedDice == dices.Count)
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
				Coroutine moveCoroutine = StartCoroutine(dice.MoveDiceToGrid(gridSelected[i].position));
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

		public void ClearDices()
		{
			if (dices is not null)
			{ 
				foreach (var dice in dices)
				{
					if (dice != null && dice.gameObject != null)
					{ 
						DestroyImmediate(dice.gameObject);
					}
				}
				dices.Clear();
			}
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