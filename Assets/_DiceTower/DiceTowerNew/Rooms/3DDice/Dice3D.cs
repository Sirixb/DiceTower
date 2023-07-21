using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace DiceTowerNew
{

    public class Dice3D : MonoBehaviour
	{
		[SerializeField] private Rigidbody rigidBody;
		[SerializeField] private Collider colliderDice;
		//[SerializeField] private Animator animator;
		[SerializeField] private Transform childTransform;
		[SerializeField] private MeshFilter diceMeshFilter;
		[SerializeField] private MeshRenderer dieMeshRenderer;
		[SerializeField] private SpriteRenderer GlowRenderer;

		[Range(0, 5)]
		public int desiredFace = 0;
		public EntityDiceType entityType;
		public Effect effect;

		[Header("Dice faces")]
		[SerializeField] private GameObject[] faceDetector;
		public TextMeshProUGUI[] faceValue;
		public Image[] faceIcon;

		private Quaternion initialTransformRotation;
		private Quaternion initialChildTransformRotation;

		private Quaternion rotation;
		private Vector3 force;
		private Vector3 torque;

		private int indexResult;
		private int count = 0;

		private int startFrame;
		private int currentFrame;

		[Header("Dice stop and go to Grid")]
		[SerializeField] private float smoothTimeSpeed = .2f;
		private Vector3 currentVelocity;
		[SerializeField] private float distanceThreshold = 0.2f;
		[SerializeField] private float maxTurnSpeed = 20f;

        private MaterialPropertyBlock _propertyBlock;
		private DiceController3D diceController;

		internal bool isContacWithArena;
		public Action<int> OnStop;	 
		public Action<Effect> OnEffect;

        public int DieIndex { get; set; }
		public Vector3 InitialMeshSize { get; private set; }
		public Bounds DieBound => diceMeshFilter.mesh.bounds;
        public Vector3 InitialTransformPosition { get; private set; }
		public MeshRenderer DieMeshRenderer => dieMeshRenderer;

        private void Awake()
		{
			startFrame = Time.frameCount;
            _propertyBlock = new MaterialPropertyBlock();
        }

		public void Config(EntityDiceType entityDiceType, int dieIndex, Effect effect, Material targetMaterial)
		{
			this.entityType = entityDiceType;
			DieIndex = dieIndex;
			this.effect = effect;

            InitialPosition();

			if (entityType == EntityDiceType.Player)
				PlayerRigidbodyConfig();
			else if (entityType == EntityDiceType.Enemy)
				EnemyRigidbodyConfig();

			SetGlow(false);
			SetColorHex();
			dieMeshRenderer.material = targetMaterial;

		}

		public void UpdateDesireFace(string newValue)
		{
			faceValue[desiredFace].text = newValue;
		}

		public void UpdateAllFaces(string newValue)
        {
            for (int i = 0; i < faceValue.Length; i++)
            {
				faceValue[i].text = newValue;
            }
        }

		public int GetDesireFaceIntValue()
        {
			return int.Parse(faceValue[desiredFace].text);
        }

		public void SetActiveDie(bool isActive)
		{ 
			gameObject.SetActive(isActive);
		}

        private void SetColorHex()
		{
			switch (effect)
			{
				case Effect.None:
					ConvertColorHex("#B1D9E3","#000000");
					break;
				case Effect.Electricity:
					ConvertColorHex("#FFE707","#5E5500");
					break;
				case Effect.Curse:
					ConvertColorHex("#42107A","#100021");
					break;
				case Effect.Fire:
					ConvertColorHex("#7A1010","#1C0000");
					break;
				case Effect.Poison:
					ConvertColorHex("#107A14","#002401");
					break;
				case Effect.Ice:
					ConvertColorHex("#10687A","#001E24");
					break;

				default:
					break;
			}
		}

		private void ConvertColorHex(string targetColorHexDice, string targetColorHexText)
		{
			Color targetColor;
			if (ColorUtility.TryParseHtmlString(targetColorHexDice, out targetColor))
			{
                //_propertyBlock.SetColor("_BaseColor", targetColor);
                //dieMeshRenderer.SetPropertyBlock(_propertyBlock);
            }
			else
			{
				Debug.LogError("Invalid color hexadecimal code " + targetColorHexDice);
			}

			Color targetColorText;
			if (ColorUtility.TryParseHtmlString(targetColorHexText, out targetColorText))
			{
				for (int i = 0; i < faceValue.Length; i++)
				{
					TextMeshProUGUI item = faceValue[i];
					item.color = targetColorText;
					Image icon = faceIcon[i];
					icon.color = targetColorText;
				
				}
			}
			else
			{
				Debug.LogError("Invalid color hexadecimal code " + targetColorHexText);
			}
		}

		public void PlayerRigidbodyConfig()
		{
			rigidBody.drag = 0.3f;//.12f;
			rigidBody.angularDrag = .05f;//.20f;
			rigidBody.useGravity = true;
		}
		public void EnemyRigidbodyConfig()
		{
			rigidBody.drag = .3f;
			rigidBody.angularDrag = 3f;
			rigidBody.useGravity = false;
		}


		public void InitialPosition()
		{
			InitialTransformPosition = transform.position;
			initialTransformRotation = transform.rotation;
			initialChildTransformRotation = childTransform.rotation;
            InitialMeshSize = dieMeshRenderer.transform.localScale;

        }

		public void SetChildSize(Vector3 newSize)
		{ 
			childTransform.localScale = newSize;
		}

		// void Update()
		// {
		//     CheckDiceState();
		// }

		public void CheckDiceState()
		{
			if (CheckDiceHasStopped() == true)
			{
				// Debug.Log("Frames transcurridos: " + currentFrame);
				indexResult = FindFaceResult();

				if (count == 0)
				{
					OnStop?.Invoke(1);
					Debug.Log("Resultado: " + faceDetector[indexResult].name + "   Dice: " + gameObject.name);
					count++;
				}
			}
			else
			{
				currentFrame = Time.frameCount - startFrame; // Calcular los frames transcurridos desde el inicio
			}
		}

		public GameObject[] GetFaceDetector()
		{
			return faceDetector;
		}

		public int FindFaceResult()
		{
			int maxIndex = 0;
			for (int i = 1; i < faceDetector.Length; i++)
			{
				if (faceDetector[maxIndex].transform.position.y < faceDetector[i].transform.position.y)
				{
					maxIndex = i;
				}
			}
			return maxIndex;
		}

		public bool CheckDiceHasStopped()
		{
			if (rigidBody.velocity == Vector3.zero && rigidBody.angularVelocity == Vector3.zero)
			{
				return true;
			}
			else return false;
		}

		public void SetDiceState()
		{

			int x = Random.Range(0, 360);
			int y = Random.Range(0, 360);
			int z = Random.Range(0, 360);
			rotation = Quaternion.Euler(x, y, z);

			x = Random.Range(0, 25);
			y = Random.Range(0, 25);
			z = Random.Range(0, 25);
			force = new Vector3(x, -y, z);

			x = Random.Range(0, 50);
			y = Random.Range(0, 50);
			z = Random.Range(0, 50);
			torque = new Vector3(x, y, z);

			transform.rotation = rotation;

			if (entityType == EntityDiceType.Player)
				rigidBody.velocity = force;

			this.rigidBody.maxAngularVelocity = 1000;
			rigidBody.AddTorque(torque, ForceMode.VelocityChange);
		}

		public void SetInitialDiceState()
		{
			transform.position = InitialTransformPosition;
			// transform.rotation = initialTransformRotation;
			transform.rotation = rotation;
			rigidBody.velocity = force;

			this.rigidBody.maxAngularVelocity = 1000;
			rigidBody.AddTorque(torque, ForceMode.VelocityChange);
		}

		public IEnumerator MoveDiceToGrid(Vector3 target)
		{
            AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_Combat_DiceRearrange);

			//Move Dice
			while (Vector3.Distance(transform.position, target) > distanceThreshold)
			{
				transform.position = Vector3.SmoothDamp(transform.position, target, ref currentVelocity, smoothTimeSpeed);
				yield return null;
			}
			transform.position = target;

            var newRotation = Consts.DieAngles.CameraUpDieAngles[indexResult];
            childTransform.DORotate(newRotation, 0.5f);

            ////Rotate Dice
            //Quaternion targetRotation = Quaternion.Euler(Consts.DieAngles.CameraUpDieAngles[indexResult]);
            //float angleDifference = Quaternion.Angle(transform.rotation, targetRotation);

            //while (angleDifference > 0)
            //{
            //	angleDifference = Quaternion.Angle(transform.rotation, targetRotation);
            //	transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, maxTurnSpeed);

            //	yield return null;
            //}
            //transform.rotation = targetRotation;

            ////Rotate Dice childMeshrenderer
            //float angleDifferenceChild = Quaternion.Angle(childTransform.localRotation, initialChildTransformRotation);
            //while (angleDifferenceChild > 0)
            //{
            //	angleDifferenceChild = Quaternion.Angle(childTransform.localRotation, initialChildTransformRotation);
            //	Quaternion currentRotation = childTransform.localRotation;
            //	Quaternion targetRotationChild = Quaternion.RotateTowards(currentRotation, initialChildTransformRotation, maxTurnSpeed);
            //	childTransform.localRotation = targetRotationChild;
            //	yield return null;
            //}



            if (entityType == EntityDiceType.Player)
                AnimationSizeOn();
		}

		public void DisablePhysics()
		{
			rigidBody.isKinematic = true;
			colliderDice.isTrigger = true;
		}

		public void AnimationSizeOn()
		{
			transform.DOScale(2f, 0.3f).SetEase(Ease.OutElastic);
			// animator.SetTrigger("sizeAnimation");
		}

		public void RotateOnSimulate(int indexResult)
		{
			// Quaternion target = Quaternion.Euler(diceController.angles[indexResult]);
			// childTransform.rotation = target;

			Vector3 desiredRotation = Consts.DieAngles.CameraUpDieAngles[indexResult];
			childTransform.eulerAngles = new Vector3(desiredRotation.x, childTransform.eulerAngles.y - desiredRotation.y, desiredRotation.z);
			// Debug.Log("Girando hacia la cara deseada");
		}
		
		public void RotateDirectly(int indexResult, bool isChildRotationZero = true)
		{
			if (isChildRotationZero)
			{ 
				childTransform.eulerAngles = Vector3.zero;
            }
            //transform.Rotate(Consts.DieAngles.WorldDieAngles[indexResult]);
            childTransform.eulerAngles = Consts.DieAngles.WorldDieAngles[indexResult];
        }


		public void SetGlow(bool isShowing)
		{
			GlowRenderer.gameObject.SetActive(isShowing);
            GlowRenderer.transform.rotation = Quaternion.identity;
        }
		public void SetDiceVFX()
		{
	        switch (effect)
            {
                case Effect.None:
					AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_Combat_DiceEffectVFX);
                    VFXManager.SpawnVFX(Consts.VFX.IDs.Impact_Dice, transform.position, transform);
                    break;
                case Effect.Electricity:
					AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_ElectricDice);
                    VFXManager.SpawnVFX(Consts.VFX.IDs.ElectricDice, transform.position, transform, Quaternion.Euler(new Vector3(-90,0,0)));
                    break;
                case Effect.Curse:
                    AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_CursedDice);
                    VFXManager.SpawnVFX(Consts.VFX.IDs.CurseDice, transform.position, transform);
                    break;
                case Effect.Fire:
                    AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_FireDice);
                    VFXManager.SpawnVFX(Consts.VFX.IDs.FireDice, transform.position, transform, Quaternion.Euler(new Vector3(-90, 0, 0)));
                    break;
                case Effect.Poison:
                    AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_PoisonDice);
					VFXManager.SpawnVFX(Consts.VFX.IDs.Venom_Dice, transform.position, transform);
                    break;
                case Effect.Ice:
                    AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_BA_IceDice);
					VFXManager.SpawnVFX(Consts.VFX.IDs.IceDice, transform.position, transform, Quaternion.Euler(new Vector3(-90, 0, 0)));
                    break;

                default:
                    break;
            }
            
			OnEffect?.Invoke(effect);
        }

        public void SetEnemyVFX(Transform transformEnemy)
        {
            VFXManager.SpawnVFX(Consts.VFX.IDs.GetEffectID(effect), transformEnemy.position, transformEnemy, Quaternion.Euler(new Vector3(-45, 0, 0)),0, Consts.VFX.IDs.GetEffectSizeID(effect));
		}

        //Test controlled by DiceController3D only
        //private void SimulatePhysics()
        //{
        //	Physics.autoSimulation = false;
        //	SetDiceState();

        //	for (int i = 0; i < 800; i++)
        //	{
        //		Physics.Simulate(Time.fixedDeltaTime);
        //	}

        //	if (CheckDiceHasStopped() == true)
        //	{
        //		var indexResult2 = FindFaceResult();
        //		Debug.Log("Prediccion Indivi: " + faceDetector[indexResult2].name + "   Dice: " + transform.name);
        //	}
        //	else
        //	{
        //		Debug.Log("The emulation did not end");
        //	}

        //	Physics.autoSimulation = true;
        //	Rotate(desiredFace, false);

        //	SetInitialDiceState();
        //}

        //Test
        //private void TestRotation()
        //{

        //	if (Input.GetKey(KeyCode.Alpha1))
        //	{
        //		Quaternion target = Quaternion.Euler(angles[0]);
        //		transform.rotation = Quaternion.RotateTowards(transform.rotation, target, maxTurnSpeed);
        //		Debug.Log("1 presionado");
        //	}
        //	if (Input.GetKey(KeyCode.Alpha2))
        //	{
        //		Quaternion target = Quaternion.Euler(angles[1]);
        //		transform.rotation = Quaternion.RotateTowards(transform.rotation, target, maxTurnSpeed);
        //		Debug.Log("2 presionado");
        //	}
        //	if (Input.GetKey(KeyCode.Alpha3))
        //	{
        //		Quaternion target = Quaternion.Euler(angles[2]);
        //		transform.rotation = Quaternion.RotateTowards(transform.rotation, target, maxTurnSpeed);
        //		Debug.Log("3 presionado");
        //	}
        //	if (Input.GetKey(KeyCode.Alpha4))
        //	{
        //		Quaternion target = Quaternion.Euler(angles[3]);
        //		transform.rotation = Quaternion.RotateTowards(transform.rotation, target, maxTurnSpeed);
        //		Debug.Log("4 presionado");
        //	}
        //	if (Input.GetKey(KeyCode.Alpha5))
        //	{
        //		Quaternion target = Quaternion.Euler(angles[4]);
        //		transform.rotation = Quaternion.RotateTowards(transform.rotation, target, maxTurnSpeed);
        //		Debug.Log("5 presionado");
        //	}
        //	if (Input.GetKey(KeyCode.Alpha6))
        //	{
        //		Quaternion target = Quaternion.Euler(angles[5]);
        //		transform.rotation = Quaternion.RotateTowards(transform.rotation, target, maxTurnSpeed);
        //		Debug.Log("6 presionado");
        //	}
        //}
    }
}