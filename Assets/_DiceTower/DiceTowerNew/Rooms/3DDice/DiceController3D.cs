using System;
using System.Collections;
using System.Collections.Generic;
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


        [Header("Recording animation dice")]
        [SerializeField] private int recordingFrameLeght = 800;
        [SerializeField] private List<RecordedAnimation> recordingData;

        // void Update()
        // {
        //     Debug.Log(":::::::::<color=red>Delete</color> this section only test::::::::::");
        //     if (Input.GetKeyDown(KeyCode.Space))
        //     {
        //         RollDice(requiredDice, null);
        //     }

        //     if (Input.GetKeyDown(KeyCode.R))
        //     {

        //         SceneManager.LoadScene("3DDice");
        //     }
        // }

        //Main method
        public void RollDice(int dices, EquipmentFace[] equipmentFace)
        {
            IsDiceRolling = true;
            requiredDice = dices;
            equipmentDiceFace = equipmentFace;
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
                EquipmentFace item = equipmentDiceFace[i];

                for (int o = 0; o < item.Dices.Length; o++)
                {
                    Debug.Log("Equipment Faces: " + item.Dices[o].DieValue + " " + item.EquipmentType + " Position " + item.RandomFacePosition + " Value " + item.FaceValue.DieValue);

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
                    dice3d.desiredFace = equipmentDiceFace[i].RandomFacePosition;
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
   //             }
   //         }

			//yield return new WaitForSeconds(1f);
			//Debug.Log("Show dices");

            Physics.autoSimulation = true;

            //Replay Dice Simulation
            foreach (var dice in dices)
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

        [Serializable]
        public class RecordedAnimation
        {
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