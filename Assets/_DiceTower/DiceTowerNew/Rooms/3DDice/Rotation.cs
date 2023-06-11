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
	
	public Vector3 initialTransformPosition;
	public Quaternion initialTransformRotation;
    public int count = 0;

    private void Awake()
	{
		InitialPosition();

	}

	public void InitialPosition()
	{
		initialTransformPosition = transform.position;
		initialTransformRotation = transform.rotation;
	}

	void Start()
	{
		// SetInitialState();
		// SimulatePhysics();
		 startFrame = Time.frameCount;
	}

	void Update()
	{

		
		if (CheckObjectHasStopped() == true)
		{
			// Debug.Log("Frames transcurridos: " + currentFrame);
			int indexResult = FindFaceResult();
			
			if(count == 0)
			{
				// Debug.Log("Resultado: " + faceDetector[indexResult].name +"   Dice: "+ gameObject.name);
				count++;
			}
		}else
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
		indexResult = FindFaceResult();
		Debug.Log("Prediccion: " + faceDetector[indexResult].name);
		// RotateDice();
		Physics.autoSimulation = true;
		InitialPosition();
		// Debug.Log("Simulacion terminada e inicia motor: "+transform.position);
		SetNewState();

	}

	private void RotateDice()
	{
		for (int i = 0; i < scriptableObject.faceDetector.Length; i++)
		{
			if (scriptableObject.faceDetector[i].nameDice == faceDetector[indexResult].name)
			{
				Debug.Log("Rote a : " + scriptableObject.faceDetector[i].nameDice);
				for (int o = 0; o < scriptableObject.faceDetector[i].angles.Length; o++)
				{
					if (o == indexResult)
					{
						Debug.Log("Angle to euler: " + scriptableObject.faceDetector[i].angles[o]);
						childTransform.rotation = Quaternion.Euler(scriptableObject.faceDetector[i].angles[o]);
					}
				}
			}
		}
	}

	public void SetNewState()
	{
		// Debug.Log("Resultado rotation " + rotation);
		// Debug.Log("Resultado Force " + force);
		// Debug.Log("Resultado torque " + torque);
		
		
		transform.rotation = rotation;
		rb.velocity = force;

		this.rb.maxAngularVelocity = 1000;
		rb.AddTorque(torque, ForceMode.VelocityChange);
	}
}
