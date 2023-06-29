using System;
using System.Collections;
using System.Collections.Generic;
using DiceTowerNew;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace DiceTowerNew
{
	public class Dice3D : MonoBehaviour
	{
		[SerializeField] private Rigidbody rigidBody;
		[SerializeField] private Collider colliderDice;
		[SerializeField] private Animator animator;
		[SerializeField] private Transform childTransform;

		[Range(0, 5)]
		public int desiredFace = 0;
		public EntityType entityType;

		[Header("Dice faces")]
		[SerializeField] private GameObject[] faceDetector;
		public TextMeshProUGUI[] faceValue;
		public Image[] faceIcon;

		[Space(5)]

		private Vector3 initialTransformPosition;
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

		public System.Action<int> OnStop;

		private DiceController3D diceController;


		internal bool isContacWithArena;

		public enum EntityType
		{
			Enemy,
			Player
		}
		private void Awake()
		{
			InitialPosition();
			if(entityType == EntityType.Player)
			PlayerRigidbodyConfig();
			else if(entityType == EntityType.Enemy)
			EnemyRigidbodyConfig();
		}

		void Start() 
		{ 
			startFrame = Time.frameCount;
			
		}

		public void Config(DiceController3D diceController3D)
		{
			diceController = diceController3D;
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
			initialTransformPosition = transform.position;
			initialTransformRotation = transform.rotation;
			initialChildTransformRotation = childTransform.rotation;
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
			
			if(entityType == EntityType.Player)
				rigidBody.velocity = force;
			
			this.rigidBody.maxAngularVelocity = 1000;
			rigidBody.AddTorque(torque, ForceMode.VelocityChange);
		}

		public void SetInitialDiceState()
		{
			transform.position = initialTransformPosition;
			// transform.rotation = initialTransformRotation;
			transform.rotation = rotation;
			rigidBody.velocity = force;

			this.rigidBody.maxAngularVelocity = 1000;
			rigidBody.AddTorque(torque, ForceMode.VelocityChange);
		}

		public IEnumerator MoveDiceToGrid(Vector3 target, Vector3[] angles)
		{

			//Move Dice
			while (Vector3.Distance(transform.position, target) > distanceThreshold)
			{
				transform.position = Vector3.SmoothDamp(transform.position, target, ref currentVelocity, smoothTimeSpeed);
				yield return null;
			}
			transform.position = target;

			//Rotate Dice
			Quaternion targetRotation = Quaternion.Euler(angles[indexResult]);
			float angleDifference = Quaternion.Angle(transform.rotation, targetRotation);

			while (angleDifference > 0)
			{
				angleDifference = Quaternion.Angle(transform.rotation, targetRotation);
				transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, maxTurnSpeed);

				yield return null;
			}
			transform.rotation = targetRotation;

			//Rotate Dice childMeshrenderer
			float angleDifferenceChild = Quaternion.Angle(childTransform.localRotation, initialChildTransformRotation);
			while (angleDifferenceChild > 0)
			{
				angleDifferenceChild = Quaternion.Angle(childTransform.localRotation, initialChildTransformRotation);
				Quaternion currentRotation = childTransform.localRotation;
				Quaternion targetRotationChild = Quaternion.RotateTowards(currentRotation, initialChildTransformRotation, maxTurnSpeed);
				childTransform.localRotation = targetRotationChild;
				yield return null;
			}

			AnimationSizeOn();
		}

		public void DisablePhysics()
		{
			rigidBody.isKinematic = true;
			colliderDice.isTrigger = true;
		}

		public void AnimationSizeOn()
		{
			animator.enabled = true;
			// animator.SetTrigger("sizeAnimation");
		}

		public void Rotate(int indexResult)
		{
			// Quaternion target = Quaternion.Euler(diceController.angles[indexResult]);
			// childTransform.rotation = target;

			Vector3 desiredRotation = diceController.angles[indexResult];
			childTransform.eulerAngles = new Vector3(desiredRotation.x, childTransform.eulerAngles.y - desiredRotation.y, desiredRotation.z);
			// Debug.Log("Girando hacia la cara deseada");
		}

		//Test controlled by DiceController3D only
		private void SimulatePhysics()
		{
			Physics.autoSimulation = false;
			SetDiceState();

			for (int i = 0; i < 800; i++)
			{
				Physics.Simulate(Time.fixedDeltaTime);
			}

			if (CheckDiceHasStopped() == true)
			{
				var indexResult2 = FindFaceResult();
				Debug.Log("Prediccion Indivi: " + faceDetector[indexResult2].name + "   Dice: " + transform.name);
			}
			else
			{
				Debug.Log("The emulation did not end");
			}

			Physics.autoSimulation = true;
			Rotate(desiredFace);

			SetInitialDiceState();
		}

		//Test
		private void TestRotation()
		{

			if (Input.GetKey(KeyCode.Alpha1))
			{
				Quaternion target = Quaternion.Euler(diceController.angles[0]);
				transform.rotation = Quaternion.RotateTowards(transform.rotation, target, maxTurnSpeed);
				Debug.Log("1 presionado");
			}
			if (Input.GetKey(KeyCode.Alpha2))
			{
				Quaternion target = Quaternion.Euler(diceController.angles[1]);
				transform.rotation = Quaternion.RotateTowards(transform.rotation, target, maxTurnSpeed);
				Debug.Log("2 presionado");
			}
			if (Input.GetKey(KeyCode.Alpha3))
			{
				Quaternion target = Quaternion.Euler(diceController.angles[2]);
				transform.rotation = Quaternion.RotateTowards(transform.rotation, target, maxTurnSpeed);
				Debug.Log("3 presionado");
			}
			if (Input.GetKey(KeyCode.Alpha4))
			{
				Quaternion target = Quaternion.Euler(diceController.angles[3]);
				transform.rotation = Quaternion.RotateTowards(transform.rotation, target, maxTurnSpeed);
				Debug.Log("4 presionado");
			}
			if (Input.GetKey(KeyCode.Alpha5))
			{
				Quaternion target = Quaternion.Euler(diceController.angles[4]);
				transform.rotation = Quaternion.RotateTowards(transform.rotation, target, maxTurnSpeed);
				Debug.Log("5 presionado");
			}
			if (Input.GetKey(KeyCode.Alpha6))
			{
				Quaternion target = Quaternion.Euler(diceController.angles[5]);
				transform.rotation = Quaternion.RotateTowards(transform.rotation, target, maxTurnSpeed);
				Debug.Log("6 presionado");
			}
		}
	}
}