using System;
using System.Collections.Generic;
using System.Linq;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using Timba.Patterns;
using UnityEngine;

public class RouletteController : MonoBehaviour
{
    [SerializeField] private int numberOfDivisions;
    [SerializeField] private int speedMax = 300;
    [SerializeField] private int speedMin = 50;
    [SerializeField] private RouletteElement prefab;
    [SerializeField] private RouletteDivision rouletteDivisionPrefab;
    [SerializeField] private List<PrizeData> prizeList;
    [SerializeField] private GameObject rouletteCircle;
    [SerializeField] private RouletteDivision[] rouletteDivisionList = new RouletteDivision[0];
    [SerializeField] private Animator littleThingAnimator;
    [SerializeField] private RouletteDivision currentDivision;

    private float currentAngle;
    private float targetAngle;
    private float speed = 5;

    private readonly float _acceleration = 70f;
    private int _angleDivision;
    private bool _isRotationByfriction;

    private int result = 1;
    private List<float> determinedAngles;
    private bool isInitialized = false;
    private bool isRotating = false;
    public Action OnEndSpin;

    /// <summary>
    /// Initializes the RouletteController
    /// </summary>
    /// <param name="prizes">List of prizes</param>
    /// <param name="result">Result of the roulette (-1 for random results)</param>
    public void Initialize(List<PrizeData> prizes, int result = -1)
    {
        this.result = result;
        prizeList = prizes;
        if (prizeList.Count == 0) return;
        CleanAll();
        CreatePositions();
        CreateObjects();
        isInitialized = true;
    }

    /// <summary>
    /// Sets the result of the roulette
    /// </summary>
    /// <param name="result">Result of the roulette</param>
    public void SetResult(int result)
    {
        this.result = result;
    }

    /// <summary>
    /// Sets the number of divisions of the roulette
    /// </summary>
    /// <param name="numberOfDivisions">Number of divisions of the roulette</param>
    public void SetDivisions(int numberOfDivisions)
    {
        this.numberOfDivisions = numberOfDivisions;
    }

    void Update()
    {
        if (!isInitialized) return;

        if (result != -1)
        {
            DeterministicResultUpdate();
        }
        else
        {
            NormalUpdate();
        }
    }

    /// <summary>
    /// Updates the Roulette circle in Normal Update mode.
    /// </summary>
    private void NormalUpdate()
    {
        currentAngle = NormalizeAngle(currentAngle);
        targetAngle = NormalizeAngle(targetAngle);
        if (Mathf.Abs(speed) >= speedMin / 3)
        {
            speed -= _acceleration * Time.deltaTime * (speed / Mathf.Abs(speed));
        }

        float step = speed * Time.deltaTime;

        if (_isRotationByfriction)
        {
            if (Mathf.Abs(speed) <= speedMin / 2)
            {
                _isRotationByfriction = false;
                targetAngle = GetCloserDivisionToAngle(currentAngle).angle;
            }

            currentAngle += step;
            rouletteCircle.transform.rotation = Quaternion.Euler(rouletteCircle.transform.eulerAngles.x,
                rouletteCircle.transform.eulerAngles.y, currentAngle);
        }
        else
        {
            if (GetAngleDistance(targetAngle) > 0.5f)
            {
                currentAngle += Mathf.Abs(step) * GetLeftOrRigth(currentAngle, targetAngle);
                rouletteCircle.transform.rotation = Quaternion.Euler(rouletteCircle.transform.eulerAngles.x,
                    rouletteCircle.transform.eulerAngles.y, currentAngle);
            }
        }

        CheckForChangeCurrentDivision();
    }
    /// <summary>
    /// Ends the Roulette Spin.
    /// </summary>
    private void EndSpin()
    {
        OnEndSpin.Invoke();
    }
    /// <summary>
    /// Updates the Roulette circle in Deterministic Result Update mode.
    /// </summary>
    private void DeterministicResultUpdate()
    {
        currentAngle = NormalizeAngle(currentAngle);
        targetAngle = NormalizeAngle(targetAngle);
        if (Mathf.Abs(speed) >= speedMin / 2)
        {
            speed -= _acceleration * Time.deltaTime * (speed / Mathf.Abs(speed));
        }

        float step = speed * Time.deltaTime;

        if (_isRotationByfriction)
        {
            if (Mathf.Abs(speed) <= speedMin / 2)
            {
                _isRotationByfriction = false;
                if (result == -1)
                {
                    targetAngle = GetCloserDivisionToAngle(currentAngle).angle;
                }
                else
                {
                    targetAngle = GetCloserDivisionToAngleResult(currentAngle).angle;
                }
            }

            currentAngle += step;
            rouletteCircle.transform.rotation = Quaternion.Euler(rouletteCircle.transform.eulerAngles.x,
                rouletteCircle.transform.eulerAngles.y, currentAngle);
        }
        else
        {
            if (GetAngleDistance(targetAngle) > 0.5f)
            {
                currentAngle += Mathf.Abs(step) * GetLeftOrRigth(currentAngle, targetAngle);
                rouletteCircle.transform.rotation = Quaternion.Euler(rouletteCircle.transform.eulerAngles.x,
                    rouletteCircle.transform.eulerAngles.y, currentAngle);
            }
            else
            {
                if (isRotating)
                {
                    EndSpin();
                    isInitialized = false;
                    isRotating = false;
                }
            }
        }

        CheckForChangeCurrentDivision();
    }
    /// <summary>
    /// Checks for change the current division
    /// </summary>
    private void CheckForChangeCurrentDivision()
    {
        if (currentDivision != GetCloserDivisionToAngle(currentAngle))
        {
            currentDivision = GetCloserDivisionToAngle(currentAngle);
            currentDivision.gameObject.transform.SetAsLastSibling();
            AnimateLittleThing(speed >= 0);
        }
    }

    /// <summary>
    /// Gets the left or right direction from two angles
    /// </summary>
    /// <param name="angle1Input">First angle</param>
    /// <param name="angle2Input">Second angle</param>
    /// <returns>1 right -1 left</returns>
    public int GetLeftOrRigth(float angle1Input, float angle2Input)
    {
        if (GetAngleDistance(angle1Input, angle2Input + 1) < GetAngleDistance(angle1Input, angle2Input))
        {
            return -1;
        }
        else
        {
            return 1;
        }
    }

    /// <summary>
    /// Gets the current direction
    /// </summary>
    /// <returns>Current direction</returns>
    private int GetCurrentDirection()
    {
        return (int)(Mathf.Abs(speed) / speed);
    }

    /// <summary>
    /// Normalizes an angle (between 0 and 360)
    /// </summary>
    /// <param name="angleInput">Angle to normalize</param>
    /// <returns>Normalized angle</returns>
    public float NormalizeAngle(float angleInput)
    {
        for (int i = 0; i < 200 && (angleInput < 0 || angleInput >= 360); i++)
        {
            if (angleInput < 0)
            {
                angleInput += 360;
            }
            else if (angleInput >= 360)
            {
                angleInput += -360;
            }
        }

        return angleInput;
    }

    /// <summary>
    /// Creates the positions of the divisions
    /// </summary>
    public void CreatePositions()
    {
        rouletteDivisionList = new RouletteDivision[numberOfDivisions];
        int angle = 0;
        _angleDivision = 360 / numberOfDivisions;
        for (int i = 0; i < numberOfDivisions; i++)
        {
            rouletteDivisionList[i] = Instantiate(rouletteDivisionPrefab, rouletteCircle.transform);
            bool isPrize = (i % prizeList.Count) == result;
            rouletteDivisionList[i].SetAngles(360 - angle, isPrize);
            rouletteDivisionList[i].transform.eulerAngles = new Vector3(0, 0, angle);
            angle += _angleDivision;
        }
    }

    /// <summary>
    /// Gets the number of divisions
    /// </summary>
    /// <returns>Number of divisions</returns>
    public int GetNumberOfDivisions()
    {
        int divisions;
        if (prizeList.Count > 24 / 2)
        {
            if (24 % prizeList.Count == 0) //Para cuando existan 2,3,4,6,8,12 Objetos
            {
                divisions = 24;
            }
            else if (20 % prizeList.Count == 0) //Para cuando existan 5 o 10 Objetos
            {
                divisions = 20;
            }
            else if (21 % prizeList.Count == 0) //Para cuando existan 7 Objetos
            {
                divisions = 21;
            }
            else if (18 % prizeList.Count == 0) // Para cuando existan 9 Objetos
            {
                divisions = 18;
            }
            else if (22 % prizeList.Count == 0) // Para cuando existan 11 Objetos
            {
                divisions = 22;
            }
            else
            {
                divisions = prizeList.Count;
            }
        }
        else
        {
            divisions = prizeList.Count;
        }

        return divisions;
    }

    /// <summary>
    /// Create all the roulette objects
    /// </summary>
    public void CreateObjects()
    {
        int objectCounter = 0;
        for (int i = 0; i < numberOfDivisions; i++)
        {
            RouletteElement rouletteElement = Instantiate(prefab, rouletteDivisionList[i].transform);
            rouletteElement.Set(prizeList[objectCounter]);
            objectCounter++;
            if (objectCounter >= prizeList.Count)
            {
                objectCounter = 0;
            }
        }

        DragAreaRoulette[] dragAreaRoulette = GetComponentsInChildren<DragAreaRoulette>();
        for (int i = 0; i < dragAreaRoulette.Length; i++)
        {
            dragAreaRoulette[i].OnEndDragAction -= OnEndDrag;
            dragAreaRoulette[i].OnEndDragAction += OnEndDrag;
        }
    }

    /// <summary>
    /// Gets the closest division to the angle
    /// </summary>
    /// <param name="angle">Angle to compare with</param>
    /// <returns>Closest RouletteDivision to the angle</returns>
    public RouletteDivision GetCloserDivisionToAngle(float angle)
    {
        RouletteDivision tempDivision = rouletteDivisionList[0];

        float closerDistance;
        closerDistance = GetAngleDistance(tempDivision.angle, angle);


        for (int i = 1; i < rouletteDivisionList.Length; i++)
        {
            if (GetAngleDistance(rouletteDivisionList[i].angle, angle) < closerDistance)
            {
                tempDivision = rouletteDivisionList[i];
                closerDistance = GetAngleDistance(rouletteDivisionList[i].angle, angle);
            }
        }

        return tempDivision;
    }

    /// <summary>
    /// Gets the closest division to the angle with result
    /// </summary>
    /// <param name="angle">Angle to compare with</param>
    /// <returns>Closest RouletteDivision to the angle with result</returns>
    private RouletteDivision GetCloserDivisionToAngleResult(float angle)
    {
        RouletteDivision tempDivision = null;
        RouletteDivision[] rouletteDivisions = GetDeterminedDivision();
        if (rouletteDivisions.Length <= 0)
        {
            Debug.Log("NO prizes in this roulette");
            result = -1;
            return tempDivision;
        }

        tempDivision = null;
        float closerDistance = 1000; //GetAngleDistance(tempDivision.angle, angle);
        for (int i = 0; i < rouletteDivisions.Length; i++)
        {
            if (GetLeftOrRigth(currentAngle, rouletteDivisions[i].angle) == GetCurrentDirection() &&
                GetAngleDistance(rouletteDivisions[i].angle, angle) < closerDistance)
            {
                tempDivision = rouletteDivisions[i];
                closerDistance = GetAngleDistance(rouletteDivisions[i].angle, angle);
            }
        }

        return tempDivision;
    }

    /// <summary>
    /// Gets the determined divisions
    /// </summary>
    /// <returns>Determined divisions</returns>
    private RouletteDivision[] GetDeterminedDivision()
    {
        RouletteDivision[] divisions;
        divisions = rouletteDivisionList.Where((x) => x.isPrize).ToArray();
        return divisions;
    }

    /// <summary>
    /// Gets the angle distance between an angle and the current angle
    /// </summary>
    /// <param name="angleInput">Angle to compare with</param>
    /// <returns>Distance between the two angles</returns>
    public float GetAngleDistance(float angleInput)
    {
        for (int i = 0; i < 100 && Mathf.Abs(currentAngle - angleInput) >= 360; i++)
        {
            if (angleInput < currentAngle)
            {
                angleInput += 360;
            }
            else
            {
                angleInput -= 360;
            }
        }

        return Mathf.Abs(currentAngle - angleInput);
    }

    /// <summary>
    /// Gets the angle distance between two angles
    /// </summary>
    /// <param name="angle1Input">First angle</param>
    /// <param name="angle2Input">Second angle</param>
    /// <returns>Distance between the two angles</returns>
    public float GetAngleDistance(float angleInput1, float angleInput2)
    {
        angleInput1 = NormalizeAngle(angleInput1);
        angleInput2 = NormalizeAngle(angleInput2);

        for (int i = 0; i < 100 && Mathf.Abs(angleInput2 - angleInput1) >= 180; i++)
        {
            if (angleInput1 < angleInput2)
            {
                angleInput1 += 360;
            }
            else
            {
                angleInput1 -= 360;
            }
        }

        return Mathf.Abs(angleInput2 - angleInput1);
    }
    /// <summary>
    /// Adds an angle to the target angle by the angle division.
    /// </summary>
    public void AddAngle()
    {
        speed = speedMin;
        targetAngle += _angleDivision;
    }
    
    /// <summary>
    /// Reduces an angle from the target angle by the angle division.
    /// </summary>
    public void ReduceAngle()
    {
        speed = -speedMin;
        targetAngle -= _angleDivision;
    }
    /// <summary>
    /// Spins with speed 300.
    /// </summary>
    public void Spin()
    {
        OnEndDrag(300);
    }
    /// <summary>
    /// Sets the speed, direction and rotation by friction.
    /// </summary>
    /// <param name="speedInput">The input speed.</param>
    public void OnEndDrag(float speedInput)
    {
        if (speedInput == 0)
        {
            Debug.LogError("Speed can't be 0");
            return;
        }

        int direction = (int)(speedInput / Mathf.Abs(speedInput));
        speed = speedInput;

        if (Mathf.Abs(speedInput) < speedMin)
        {
            speed = speedMin * UnityEngine.Random.Range(1.8f, 2.2f) * direction;
        }

        if (Mathf.Abs(speed) >= speedMax)
        {
            speed = speedMax * UnityEngine.Random.Range(1.1f, 1.2f) * direction;
        }

        if (Mathf.Abs(speed) >= speedMin)
        {
            _isRotationByfriction = true;
        }
        else
        {
            _isRotationByfriction = false;

            if (speed > 0)
            {
                AddAngle();
            }
            else
            {
                ReduceAngle();
            }
        }

        isRotating = true;
    }
    /// <summary>
    /// Destroys all the roulette division list game objects.
    /// </summary>
    private void CleanAll()
    {
        if (rouletteDivisionList == null) return;
        for (int i = 0; i < rouletteDivisionList.Length; i++)
        {
            Destroy(rouletteDivisionList[i].gameObject);
        }
    }

    /// <summary>
    /// Animate the little thing
    /// </summary>
    /// <param name="goRight">True if goes to the right</param>
    public void AnimateLittleThing(bool isRight)
    {
        if (littleThingAnimator != null)
        {
            // if (SoundManager.Instance != null)
            // {
            //     SoundManager.Instance.PlaySFX(SOUND_MANAGER_SFX.CAROUSEL,0.8f);
            // }

            if (isRight)
            {
                littleThingAnimator.SetTrigger("right");
            }
            else
            {
                littleThingAnimator.SetTrigger("left");
            }
        }
    }
}


[Serializable]
public class PrizeData
{
    public string title;
    public string amount;
    public Sprite icon;
}