using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using Timba.Patterns;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using UnityEngine.UI;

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

    public void SetResult(int result)
    {
        this.result = result;
    }

    public void SetDivisions(int numberOfDivisions)
    {
        this.numberOfDivisions = numberOfDivisions;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            ServiceLocator.Instance.GetService<UIHandler>().ShowView("Treasure");
            Initialize(prizeList, result);
        }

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

    private void EndSpin()
    {
        OnEndSpin.Invoke();
    }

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

    private void CheckForChangeCurrentDivision()
    {
        if (currentDivision != GetCloserDivisionToAngle(currentAngle))
        {
            currentDivision = GetCloserDivisionToAngle(currentAngle);
            currentDivision.gameObject.transform.SetAsLastSibling();
            AnimateLittleThing(speed >= 0);
        }
    }

//1 right -1 left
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

    private int GetCurrentDirection()
    {
        return (int)(Mathf.Abs(speed) / speed);
    }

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
            dragAreaRoulette[i].OnEndDragAction -= OnEnDrag;
            dragAreaRoulette[i].OnEndDragAction += OnEnDrag;
        }
    }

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

    private RouletteDivision[] GetDeterminedDivision()
    {
        RouletteDivision[] divisions;
        divisions = rouletteDivisionList.Where((x) => x.isPrize).ToArray();
        return divisions;
    }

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

    public void AddAngle()
    {
        speed = speedMin;
        targetAngle += _angleDivision;
    }

    public void ReduceAngle()
    {
        speed = -speedMin;
        targetAngle -= _angleDivision;
    }

    public void Spin()
    {
        OnEnDrag(10);
    }

    public void OnEnDrag(float speedInput)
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

    private void CleanAll()
    {
        if (rouletteDivisionList == null) return;
        for (int i = 0; i < rouletteDivisionList.Length; i++)
        {
            Destroy(rouletteDivisionList[i].gameObject);
        }
    }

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