using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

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
		private List<RectTransform> _voidParents;

		[SerializeField] private List<Material> dieMaterials = new List<Material>();

        private int countStoppedDice;
        public bool IsDiceRolling { get; set; }

        private void Awake()
        {
            _voidParents = new();
            _diceDictionary = new();
        }

        public Dice3D GetDie3D(int enemyIndex, int dieIndex)
		{
            return _diceDictionary
				?.FirstOrDefault(x => x.Key.EnemyData.EnemyIndex == enemyIndex).Value
				?.FirstOrDefault(x => x.DieIndex == dieIndex);
        }

        //Main method
        public async Task<Dictionary<IEnemyBase, Dice3D[]>> RollDice(Dictionary<IEnemyBase, EnemyEquipment[]> enemiesCompendiumDictionary)
		{
            recordingData = new();
            IsDiceRolling = true;
			var totalDiceCount = enemiesCompendiumDictionary?.Select(x => x.Value.Length).Sum();

			// Create a list of recorded animation for the total dice count registered
            for (int i = 0; i < totalDiceCount; i++)
			{
				recordingData.Add(new RecordedAnimation());
			}

            AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_Combat_EnemyDiceRoll);
            // Iterate for each enemy data and create enemy dice instance according the information
            foreach (var item in enemiesCompendiumDictionary)
			{

				var dice3DInstances = await CreateEnemyDice(
                    item.Key.EnemyUIControl.ElementParent,
                    item.Key.EnemyData.Weakness,
                    item.Value);

				if (_diceDictionary.ContainsKey(item.Key))
				{
					_diceDictionary[item.Key] = dice3DInstances;
				}
				else
				{ 
					_diceDictionary.Add(item.Key, dice3DInstances);
				}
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

                diceSecuence.Append(die3D.transform.DORotate(Vector3.one * 360, 0.4f, RotateMode.FastBeyond360).SetEase(Ease.Linear).SetLoops(3));
                diceSecuence.Append(die3D.transform.DORotate(Consts.DieAngles.WorldDieAngles[die3D.desiredFace], 1.25f, RotateMode.FastBeyond360).SetEase(Ease.OutElastic));
            }

			// Wait until all dice are completed
			while (completedSequences < allDice.Length)
			{
				await Task.Yield();
			}
        }

		private async Task<Dice3D[]> CreateEnemyDice(Transform parent, Effect enemyWeakness, EnemyEquipment[] equipmentsInfo)
		{
            var diceInstances = new List<Dice3D>();
			for (int i = 0; i < equipmentsInfo.Length; i++)
			{
				var equipment = equipmentsInfo[i];

				var newParent = CreateVoidParent();
				var dice3d = Instantiate(dicePrefab, newParent).GetComponent<Dice3D>();
				await Task.Yield();
				dice3d.DisablePhysics();

                var realHeight = (1 * newParent.rect.height) / dice3d.DieBound.size.y;

				dice3d.transform.localScale = Vector3.one * realHeight;

                // Modify the die depth to be in front of every 3D element (simulating order in layer with 3D elements)
                var position = dice3d.transform.position;
                position.z = Consts.DieDepth - equipment.DiceAndThresholdIndex;
                dice3d.transform.position = position;

                dice3d.name += (i + 1).ToString();
				dice3d.desiredFace = equipment.SelectedFaceIndex;

				// TODO: Check if is necessary to save the index into the equipment value
                dice3d.Config(EntityDiceType.Enemy, i/* equipmentDiceFace[i].EntityDiceType */, enemyWeakness, dieMaterials[(int)enemyWeakness]);

				// Assign icon and face number
				for (int o = 0; o < dice3d.faceValue.Length; o++)
				{
					dice3d.faceValue[o].text = equipment.Dices[o].DieValue.ToString();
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
				_voidParents.Add(newParent);

                return newParent;
            }
		}

        public void SetDiceParent(RectTransform newParent, int enemyIndex, int dieIndex, bool isUsingWorldDieAngles, float timeToArrive = 0f, Ease ease = Ease.Linear)
        {
            var dice3D = _diceDictionary
				?.FirstOrDefault(x => x.Key.EnemyData.EnemyIndex == enemyIndex).Value
				?.FirstOrDefault(x => x.DieIndex == dieIndex);

            var voidParent = CreateVoidParent();

            // Modify the die depth to be in front of every 3D element (simulating order in layer with 3D elements)
            var position = voidParent.transform.position;
            position.z = Consts.DieDepth - (enemyIndex * 10) - dieIndex;
            voidParent.transform.position = position;

            dice3D.transform.SetParent(voidParent);

            dice3D.SetChildSize(isUsingWorldDieAngles ? Vector3.one : dice3D.InitialMeshSize);

            var selectedFaceIndex = dice3D.desiredFace;

            if (isUsingWorldDieAngles)
            {
                dice3D.RotateDirectly(selectedFaceIndex);
            }
            else
            {
                dice3D.RotateOnSimulate(selectedFaceIndex);
            }

            var realHeight = (1 * newParent.rect.height) / dice3D.DieBound.size.y;
            if (timeToArrive > 0)
            {
                dice3D.transform.DOLocalMoveX(0, timeToArrive).SetEase(ease);
                dice3D.transform.DOLocalMoveY(0, timeToArrive).SetEase(ease);
                dice3D.transform.DOScale(Vector3.one * realHeight, timeToArrive);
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

        public void ClearDices()
		{
            // Get a reference of every evemy dice instantiated
            var allDice = _diceDictionary
				?.Where(x => x.Value != null)
				?.SelectMany(x => x.Value)
				?.ToArray();

			if (allDice is not null and { Length: > 0 })
			{ 
				foreach (var dice in allDice)
				{
					if (dice != null && dice.gameObject != null)
					{ 
                        DestroyImmediate(dice.gameObject);
					}
				}
			}
			_diceDictionary?.Clear();

			// Destroy all void parents used for this room
            _voidParents?.Where(x => x != null)
				?.ToList()
				?.ForEach(x => 
				{
					if (x != null && x.gameObject != null)
					{ 
						Destroy(x.gameObject);
					}
				});
            _voidParents.Clear();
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