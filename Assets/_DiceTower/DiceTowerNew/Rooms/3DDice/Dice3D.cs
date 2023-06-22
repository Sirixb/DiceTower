using System.Collections;
using System.Collections.Generic;
using DiceTowerNew;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DiceTowerNew
{
	public class Dice3D : MonoBehaviour
	{
		[SerializeField] private Rigidbody rigidBody;
		[SerializeField] private Collider colliderDice;
		[SerializeField] private Animator animator;
		[SerializeField] private GameObject[] faceDetector;
		public TextMeshProUGUI[] faceValue;
		public Image[] faceIcon;
		[SerializeField] private Transform childTransform;
		private Quaternion rotation;
		private Vector3 force;
		private Vector3 torque;

		public DiceAnglesRotation scriptableObject;

		public int indexResult;
		public bool hasStopped = false;
		private int startFrame;
		private int currentFrame;

		[HideInInspector]
		public Vector3 initialTransformPosition;
		[HideInInspector]
		public Quaternion initialTransformRotation;
		[HideInInspector]
		private Quaternion initialChildTransformRotation;
		[HideInInspector]
		public int count = 0;
		public int desiredFace;
		private Vector3 faceDesired;
		private Vector3 direccion;

		[Header("On Stop and go to Grid")]
		[SerializeField] private float smoothTime = .5f;
		private Vector3 currentVelocity;
		[SerializeField] private float distanceThreshold = 0.2f;
		[SerializeField] private float rotationThreshold = 0f;
		private float y;
		public System.Action<int> OnStop;

		[SerializeField] private DiceController3D diceController;

		[SerializeField] private float maxTurnSpeed = 10f;
		private int indexResult2;

		private void Awake()
		{
			InitialPosition();

			Debug.LogWarning("<color=red>Delete</color> this section only test::::::::::");
			diceController = GameObject.Find("DiceRoller").GetComponent<DiceController3D>();
		}

		public void InitialPosition()
		{
			initialTransformPosition = transform.position;
			initialTransformRotation = transform.rotation;
			initialChildTransformRotation = childTransform.rotation;
		}

		void Start()
		{
			startFrame = Time.frameCount;
			// SimulatePhysics();//delete
		}

		void Update()
		{
			Debug.Log("<color=red>Delete</color> this section only test::::::::::");
			TestRotation();



			if (CheckDiceHasStopped() == true)
			{
				// Debug.Log("Frames transcurridos: " + currentFrame);
				indexResult = FindFaceResult();
				hasStopped = true;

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

		private bool CheckDiceHasStopped()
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
			// Debug.Log("Rotation: " + rotation);

			x = Random.Range(0, 25);
			y = Random.Range(0, 25);
			z = Random.Range(0, 25);

			force = new Vector3(x, -y, z);
			// Debug.Log("Force " + force);

			x = Random.Range(0, 50);
			y = Random.Range(0, 50);
			z = Random.Range(0, 50);

			torque = new Vector3(x, y, z);
			// Debug.Log("Torque: " + torque);

			transform.rotation = rotation;
			rigidBody.velocity = force;

			this.rigidBody.maxAngularVelocity = 1000;
			rigidBody.AddTorque(torque, ForceMode.VelocityChange);
		}

		//Test should be call by DiceController3D only
		public void SimulatePhysics()
		{
			Physics.autoSimulation = false;
			SetDiceState();

			for (int i = 0; i < 800; i++)
			{
				Physics.Simulate(Time.fixedDeltaTime);
			}

			if (CheckDiceHasStopped() == true)
			{
				indexResult2 = FindFaceResult();
				Debug.Log("Prediccion Indivi: " + faceDetector[indexResult2].name + "   Dice: " + transform.name);
			}
			else
			{
				Debug.Log("The emulation did not end");
			}

			Physics.autoSimulation = true;
			// Debug.Log("Simulacion terminada e inicia motor: "+transform.position);
			Rotate(desiredFace);

			// RotateDice();
			SetInitialDiceState();

		}

		public void RotateDice()
		{
			for (int i = 0; i < scriptableObject.faceDetector.Length; i++)
			{
				//Find Face
				if (scriptableObject.faceDetector[i].nameDice == "Face1" /* faceDetector[indexResult].name */)
				{
					Debug.Log("Rote a : " + scriptableObject.faceDetector[i].nameDice);
					//Find Angle
					for (int o = 0; o < scriptableObject.faceDetector[i].angles.Length; o++)
					{
						if (o == desiredFace/*  indexResult */)
						{
							Debug.Log("Desired face: " + desiredFace);
							faceDesired = scriptableObject.faceDetector[i].angles[o];
							Debug.Log("Angle to euler: " + faceDesired);

							// childTransform.eulerAngles = faceDesired;//funciona pero no respeta posicion padre

							// Vector3 direction = faceDesired - childTransform.position;
							// childTransform.rotation = Quaternion.LookRotation(direction);//paila

							// childTransform.Rotate(faceDesired);//rota respeta al padre pero no entiendo la direccion, en 0 rota de a 90 grados sobre el eje
							// childTransform.Rotate(faceDesired,Space.Self);//rota respeta al padre pero no entiendo la direccion, en 0 rota de a 90 grados sobre el eje
							// childTransform.Rotate(Vector3.up,90);//rota respeta al padre pero no entiendo la direccion, en 0 rota de a 90 grados sobre el eje
							// Quaternion.FromToRotation
							// childTransform.localRotation = initialChildTransformRotation;

							// Quaternion startRotation = childTransform.rotation;
							// Quaternion endRotation = Quaternion.Euler(scriptableObject.faceDetector[i].angles[o]);
							// float t = 0.2f;
							// Quaternion interpolateRotation = Quaternion.Lerp(startRotation, endRotation, t);
							// childTransform.localRotation = Quaternion.Euler(faceDesired);//interpolateRotation;

							// childTransform.Rotate(faceDesired,Space.Self);

							// Quaternion globalRotation = Quaternion.Euler(faceDesired);
							// Quaternion localRotation =Quaternion.Inverse(transform.rotation * globalRotation);
							// childTransform.rotation = localRotation;
						}
					}
				}
			}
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
		// public bool MoveDiceToGrid(Vector3 target)
		// {
		// 	rigidBody.isKinematic = true;
		// 	colliderDice.isTrigger = true;
		// 	transform.position = Vector3.SmoothDamp(transform.position, target, ref currentVelocity, smoothTime);

		// 	if (Vector3.Distance(transform.position, target) <= distanceThreshod)
		// 	{
		// 		transform.position = target;
		// 		return false;
		// 	}
		// 	return true;
		// }
		public IEnumerator MoveDiceToGrid(Vector3 target, Vector3[] angles)
		{
			rigidBody.isKinematic = true;
			colliderDice.isTrigger = true;

			//Move Dice
			while (Vector3.Distance(transform.position, target) > distanceThreshold)
			{
				transform.position = Vector3.SmoothDamp(transform.position, target, ref currentVelocity, smoothTime);
				yield return null;
			}
			transform.position = target;

			// childTransform.rotation = Quaternion.RotateTowards(childTransform.rotation, Quaternion.identity, maxTurnSpeed);
			//Rotate Dice
			Quaternion targetRotation = Quaternion.Euler(angles[indexResult]);
			float angleDifference = Quaternion.Angle(transform.rotation, targetRotation);

			while (angleDifference > rotationThreshold)
			{
				angleDifference = Quaternion.Angle(transform.rotation, targetRotation);
				transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, maxTurnSpeed);

				yield return null;
			}
			transform.rotation = targetRotation;

			//Rotate Dice childMeshrenderer
			print(childTransform.localEulerAngles);
			print(initialChildTransformRotation);
			float angleDifferenceChild = Quaternion.Angle(childTransform.localRotation, initialChildTransformRotation);
			while (angleDifferenceChild > 0)
			{
				angleDifferenceChild = Quaternion.Angle(childTransform.localRotation, initialChildTransformRotation);
				childTransform.rotation = Quaternion.RotateTowards(childTransform.localRotation, initialChildTransformRotation, maxTurnSpeed);
				yield return null;
			}
			childTransform.localRotation = initialChildTransformRotation;
			print(childTransform.localEulerAngles);

			AnimationSizeOn();

		}
		public void /* IEnumerator */ AnimationSizeOn()
		{
			animator.enabled = true;
			// animator.SetTrigger("sizeAnimation");
			// yield return null;
		}

		public void Rotate(int indexResult)
		{
			// Quaternion target = Quaternion.Euler(diceController.angles[indexResult]);
			// transform.GetChild(0).localRotation *= target;
			// childTransform.rotation = target;

			Vector3 desiredRotation = diceController.angles[indexResult];
			childTransform.eulerAngles = new Vector3(desiredRotation.x, childTransform.eulerAngles.y - desiredRotation.y, desiredRotation.z);
			Debug.Log("Girando hacia la cara deseada");
		}
		public void TestRotation()
		{

			// var dicePosition = faceDetector[desiredNumber].transform.position;
			// var dicelocalPosition = faceDetector[desiredNumber].transform.localPosition;
			// direccion = faceDetector[desiredNumber].transform.localPosition - childTransform.position/* Vector3.zero */;
			// Debug.DrawLine(dicePosition, dicelocalPosition /* dicePosition + Vector3.up *2 */);
			// Debug.DrawRay(dicePosition,dicelocalPosition/* Vector3.up */ ,Color.black);
			// Debug.DrawLine(dicePosition, direccion);
			// Debug.DrawRay(dicePosition,dicelocalPosition,Color.black);
			//Rotate Dice childMeshrenderer
			if (Input.GetKey(KeyCode.V))
			{
				print(childTransform.localEulerAngles);
				print(initialChildTransformRotation);
				float angleDifferenceChild = Quaternion.Angle(childTransform.localRotation, initialChildTransformRotation);
				// while (angleDifferenceChild > 0)
				// {
					// angleDifferenceChild = Quaternion.Angle(childTransform.localRotation, initialChildTransformRotation);
					print(angleDifferenceChild);
					Quaternion currentRotation = childTransform.localRotation;
					Quaternion targetRotation = Quaternion.RotateTowards(currentRotation, initialChildTransformRotation, maxTurnSpeed);
					childTransform.localRotation = targetRotation;
					// yield return null;
				// }
				// childTransform.localRotation = initialChildTransformRotation;
			}

			Vector3 faceDirectio = childTransform.TransformDirection(Vector3.up);
			Debug.DrawRay(childTransform.position, faceDirectio * 4, Color.black);
			if (Input.GetKeyDown(KeyCode.F))
			{
				Transform faceTransform = childTransform;
				Vector3 worldUp = Vector3.up; // Eje Z del mundo

				// Obtener la dirección de la cara en el espacio mundial
				Vector3 faceDirection = faceTransform.TransformDirection(Vector3.up);

				// Obtener la rotación para alinear la dirección de la cara con el eje Z del mundo
				Quaternion targetRotation = Quaternion.LookRotation(faceDirection, worldUp);

				// Aplicar la rotación al objeto
				faceTransform.rotation = targetRotation;
			}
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