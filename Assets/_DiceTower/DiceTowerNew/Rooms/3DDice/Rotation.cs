using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Rotation : MonoBehaviour
{
	[SerializeField] private Rigidbody rb;
	[SerializeField] private GameObject[] faceDetector;
	[SerializeField] private Transform childTransform;
	private Vector3 initialRotation;
	private Quaternion rotation;
	private Vector3 force;
	private Vector3 torque;

	public DiceAnglesRotation scriptableObject;

	int indexResult;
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
		// SetInitialState();
		// SimulatePhysics();// Turn off this simulate only one
		startFrame = Time.frameCount;
		// childTransform.localRotation = Quaternion.FromToRotation(Vector3.up, transform.forward);
	}

	void Update()
	{
		var dicePosition = faceDetector[desiredNumber].transform.position;
		var dicelocalPosition = faceDetector[desiredNumber].transform.localPosition;
		direccion = faceDetector[desiredNumber].transform.localPosition - childTransform.position/* Vector3.zero */;
		// Debug.DrawLine(dicePosition, dicelocalPosition /* dicePosition + Vector3.up *2 */);
		// Debug.DrawRay(dicePosition,dicelocalPosition/* Vector3.up */ ,Color.black);
		// Debug.DrawLine(dicePosition, direccion);
		// Debug.DrawRay(dicePosition,dicelocalPosition,Color.black);
		
		if (Input.GetKeyDown(KeyCode.G))
		{
			// direccion = faceDetector[desiredNumber].transform.localPosition - childTransform.position/* Vector3.zero */;
			
			childTransform.localRotation =/* *= */ Quaternion.FromToRotation(dicelocalPosition, transform.up);
			
			// Quaternion desiredRotation = Quaternion.Euler(90, 0, 0);
			// Quaternion relativeRotation = Quaternion.Inverse(transform.rotation) * desiredRotation;
			// childTransform.localRotation = transform.rotation * relativeRotation;
			
			// RotateDice();
			Debug.Log("Rotado");
		}
		if (CheckObjectHasStopped() == true)
		{
			// Debug.Log("Frames transcurridos: " + currentFrame);
			int indexResult = FindFaceResult();

			if (count == 0)
			{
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

	private bool CheckObjectHasStopped()
	{
		if (rb.velocity == Vector3.zero && rb.angularVelocity == Vector3.zero)
		{
			return true;
		}
		else return false;
	}

	public void SetInitialState()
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
		rb.velocity = force;

		this.rb.maxAngularVelocity = 1000;
		rb.AddTorque(torque, ForceMode.VelocityChange);
	}

	public void SimulatePhysics()
	{
		Physics.autoSimulation = false;
		SetInitialState();
		// Debug.Log("Simulacion activada: "+transform.position);
		for (int i = 0; i < 800; i++)
		{
			Physics.Simulate(Time.fixedDeltaTime);
		}
		// Debug.Log("Simulacion terminada: "+transform.position);
		// indexResult = FindFaceResult();
		// Debug.Log("Prediccion: " + faceDetector[indexResult].name);

		if (CheckObjectHasStopped() == true)
		{
			int indexResult = FindFaceResult();
			Debug.Log("Prediccion : " + faceDetector[indexResult].name + "   Dice: " + gameObject.name);
		}
		else
		{
			Debug.Log("The emulation did not end");
		}

		Physics.autoSimulation = true;
		// Debug.Log("Simulacion terminada e inicia motor: "+transform.position);

		// RotateDice();
		SetPreviousState();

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

	public void SetPreviousState()
	{
		// Debug.Log("Resultado rotation " + rotation);
		// Debug.Log("Resultado Force " + force);
		// Debug.Log("Resultado torque " + torque);
		transform.position = initialTransformPosition;
		transform.rotation = initialTransformRotation;
		transform.rotation = rotation;
		rb.velocity = force;

		this.rb.maxAngularVelocity = 1000;
		rb.AddTorque(torque, ForceMode.VelocityChange);
	}
}
