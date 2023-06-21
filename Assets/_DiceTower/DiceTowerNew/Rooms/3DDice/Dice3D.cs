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
		private Vector3 initialRotation;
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
		public int desiredNumber;
		private Vector3 faceDesired;
		private Vector3 direccion;

		[Header("On Stop and go to Grid")]
		public System.Action<int> OnStop;
		[SerializeField] private float smoothTime = .5f;
		private Vector3 currentVelocity;
		[SerializeField] private float distanceThreshod = 0.2f;
		[SerializeField] private float rotationThreshod = 0.2f;
		private float y;

		private DiceController3D diceController;
		
		[SerializeField] private float maxTurnSpeed = 200f;
		


		private void Awake()
		{
			InitialPosition();
		}

		public void InitialPosition()
		{
			initialTransformPosition = transform.position;
			initialTransformRotation = transform.rotation;
			initialChildTransformRotation = childTransform.localRotation;
		}

		void Start()
		{
			startFrame = Time.frameCount;
			// childTransform.localRotation = Quaternion.FromToRotation(Vector3.up, transform.forward);
			
			// Debug.LogWarning("<color=red>Delete</color> this section only test::::::::::");
			// diceController = GameObject.Find("DiceRoller").GetComponent<DiceController3D>();
			// SetDiceState();
		}

		void Update()
		{
			// Debug.Log("<color=red>Delete</color> this section only test::::::::::");
			// TestRotation();  
			
			//if(Input.GetKeyDown(KeyCode.A))
			//{
			//	// AnimationSizeOn();
			//}
			
			if (CheckDiceHasStopped() == true)
			{
				// Debug.Log("Frames transcurridos: " + currentFrame);
				indexResult = FindFaceResult();
				hasStopped = true;

				if (count == 0)
				{
					OnStop?.Invoke(1);
					// Debug.Log("Resultado: " + faceDetector[indexResult].name + "   Dice: " + gameObject.name);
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

			initialRotation = new Vector3(x, y, z);
			// Debug.Log("Initial Rotation: " + initialRotation);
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
				int indexResult = FindFaceResult();
			}
			else
			{
				Debug.Log("The emulation did not end");
			}

			Physics.autoSimulation = true;
			// Debug.Log("Simulacion terminada e inicia motor: "+transform.position);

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
						if (o == desiredNumber/*  indexResult */)
						{
							Debug.Log("Desired face: " + desiredNumber);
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
			transform.rotation = initialTransformRotation;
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
			while (Vector3.Distance(transform.position, target) > distanceThreshod)
			{
				transform.position = Vector3.SmoothDamp(transform.position, target, ref currentVelocity, smoothTime);

				yield return null;
			}
			transform.position = target;

			//Rotate Dice
			Quaternion targetRotation = Quaternion.Euler(angles[indexResult]);
			float angleDifference = Quaternion.Angle(transform.rotation, targetRotation);

			while (angleDifference > rotationThreshod)
			{
				angleDifference = Quaternion.Angle(transform.rotation, targetRotation);
				transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, maxTurnSpeed);

				yield return null;
			}
			transform.rotation = targetRotation;
			
			AnimationSizeOn();
			
		}
		public void /* IEnumerator */ AnimationSizeOn()
		{
			animator.enabled= true;
			// animator.SetTrigger("sizeAnimation");
			// yield return null;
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


			// if (Input.GetKey(KeyCode.G))
			// {
				// direccion = faceDetector[desiredNumber].transform.localPosition - childTransform.position/* Vector3.zero */;

				// childTransform.localRotation =/* *= */ Quaternion.FromToRotation(dicelocalPosition, transform.up);

				// Quaternion desiredRotation = Quaternion.Euler(90, 0, 0);
				// Quaternion relativeRotation = Quaternion.Inverse(transform.rotation) * desiredRotation;
				// childTransform.localRotation = transform.rotation * relativeRotation;

				// RotateDice();

				// transform.rotation = Quaternion.FromToRotation(Vector3.up, transform.forward);
				// Debug.Log(faceDetector[desiredNumber].name);

				// Quaternion desiredRotation = Quaternion.Euler(0f, 180f, 0f); // Rotación deseada para la cara 6
				// Quaternion desiredRotation = Quaternion.Euler(diceController.angles[desiredNumber]); // Rotación deseada para la cara 6
				// Quaternion currentRotation = transform.rotation; // Rotación actual del dado

				// Calcular la diferencia entre la rotación actual y la rotación deseada
				// Quaternion rotationDifference = Quaternion.Inverse(currentRotation) * desiredRotation;

				// Obtener el ángulo de rotación en el eje Y de la diferencia
				// float rotationAngle = rotationDifference.eulerAngles.y;
				// Debug.Log(rotation);

				// Rotar el dado alrededor del eje Y
				// transform.Rotate(0f, rotationAngle, 0f);


				// Quaternion desiredRotation = Quaternion.FromToRotation(transform.up, transform.forward);
				// float angle = Quaternion.Angle(transform.rotation, faceDetector[desiredNumber].transform.rotation);
				// transform.rotation = desiredRotation;

				// transform.Rotate(0, 10 * Time.deltaTime, 0);
				// transform.Rotate(0, 10 * Time.deltaTime, 0, Space.World);
				// transform.Rotate(Vector3.up,90);

				// Vector3 direccion= Vector3.up;
				// transform.rotation= Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(direccion),50 * Time.deltaTime);
			//     Debug.Log("Rotado");
			// }
		}
	}
}