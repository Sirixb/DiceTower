using System;
using System.Collections;
using System.Collections.Generic;
using _DiceTower.Scripts.GameplayScripts.GameplayUIScripts;
using Timba.Patterns;
using UnityEngine;
using UnityEngine.UI;

public class RouletteController : MonoBehaviour
{
    public float speed = 5;
    private float acceleration = 70f;
    public int numberOfDivisions;
    public int angleDivision;
    public bool isRotationByfriction;
    [SerializeField] private RouletteElement prefab;
    public PrizeData[] prizeList;
    public GameObject carruselCircle;
    public CarruselDivision[] carruselDivisionList = new CarruselDivision[0];

    public int speedMax = 300;
    public int speedMin = 50;

    public CarruselDivision carruselDivisionPrefab;
    public Animator littleThingAnimator;

    public float currentAngle;
    public float targetAngle;

    public CarruselDivision actualDivision;
    private bool isInitialized = false;

    public void SetPrizes(PrizeData[] prizes)
    {
        prizeList = prizes;
    }

    private void Initialize()
    {
        CreatePositions();
        CreateObjects();
        isInitialized = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            ServiceLocator.Instance.GetService<UIHandler>().ShowView("Treasure");
            Initialize();
        }

        if (!isInitialized) return;
        currentAngle = NormalizeAngle(currentAngle);
        targetAngle = NormalizeAngle(targetAngle);
        if (Mathf.Abs(speed) >= speedMin / 3)
        {
            speed -= acceleration * Time.deltaTime * (speed / Mathf.Abs(speed));
        }

        float step = speed * Time.deltaTime;

        if (isRotationByfriction)
        {
            if (Mathf.Abs(speed) <= speedMin / 2)
            {
                isRotationByfriction = false;
                targetAngle = GetCloserDivisionToAngle(currentAngle).angle;
            }

            currentAngle += step;
            carruselCircle.transform.rotation = Quaternion.Euler(carruselCircle.transform.eulerAngles.x,
                carruselCircle.transform.eulerAngles.y, currentAngle);
        }
        else
        {
            if (GetAngleDistance(targetAngle) > 0.5f)
            {
                currentAngle += Mathf.Abs(step) * GetLeftOrRigth(currentAngle, targetAngle);
                carruselCircle.transform.rotation = Quaternion.Euler(carruselCircle.transform.eulerAngles.x,
                    carruselCircle.transform.eulerAngles.y, currentAngle);
            }
        }

        CheckForChangeActualDivision();
    }

    private void CheckForChangeActualDivision()
    {
        if (actualDivision != GetCloserDivisionToAngle(currentAngle))
        {
            actualDivision = GetCloserDivisionToAngle(currentAngle);
            actualDivision.gameObject.transform.SetAsLastSibling();
            AnimateLittleThing(speed >= 0);
        }
    }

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
        carruselDivisionList = new CarruselDivision[numberOfDivisions];
        int angle = 0;
        angleDivision = 360 / numberOfDivisions;
        for (int i = 0; i < numberOfDivisions; i++)
        {
            carruselDivisionList[i] = Instantiate(carruselDivisionPrefab.gameObject, carruselCircle.transform)
                .GetComponent<CarruselDivision>();
            carruselDivisionList[i].SetAngles(360 - angle);
            carruselDivisionList[i].transform.eulerAngles = new Vector3(0, 0, angle);
            angle += angleDivision;
        }
    }

    public int GetNumberOfDivitions()
    {
        int divisions;
        if (prizeList.Length > 24 / 2)
        {
            if (24 % prizeList.Length == 0) //Para cuando existan 2,3,4,6,8,12 Objetos
            {
                divisions = 24;
            }
            else if (20 % prizeList.Length == 0) //Para cuando existan 5 o 10 Objetos
            {
                divisions = 20;
            }
            else if (21 % prizeList.Length == 0) //Para cuando existan 7 Objetos
            {
                divisions = 21;
            }
            else if (18 % prizeList.Length == 0) // Para cuando existan 9 Objetos
            {
                divisions = 18;
            }
            else if (22 % prizeList.Length == 0) // Para cuando existan 11 Objetos
            {
                divisions = 22;
            }
            else
            {
                divisions = prizeList.Length;
            }
        }
        else
        {
            divisions = prizeList.Length;
        }

        return divisions;
    }

    public void CreateObjects()
    {
        int objectCounter = 0;
        for (int i = 0; i < numberOfDivisions; i++)
        {
            RouletteElement rouletteElement = Instantiate(prefab, carruselDivisionList[i].transform);
            rouletteElement.Set(prizeList[objectCounter]);
            objectCounter++;
            if (objectCounter >= prizeList.Length)
            {
                objectCounter = 0;
            }
        }
    }

    public CarruselDivision GetCloserDivisionToAngle(float angle)
    {
        CarruselDivision tempDivision = carruselDivisionList[0];

        float closerDistance;
        closerDistance = GetAngleDistance(tempDivision.angle, angle);


        for (int i = 1; i < carruselDivisionList.Length; i++)
        {
            if (GetAngleDistance(carruselDivisionList[i].angle, angle) < closerDistance)
            {
                tempDivision = carruselDivisionList[i];
                closerDistance = GetAngleDistance(carruselDivisionList[i].angle, angle);
            }
        }

        return tempDivision;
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
        targetAngle += angleDivision;
    }

    public void ReduceAngle()
    {
        speed = -speedMin;
        targetAngle -= angleDivision;
    }


    public void OnEnDrag(float speedInput)
    {
        if (Mathf.Abs(speedInput) <= speedMax)
        {
            speed = speedInput;
        }
        else
        {
            speed = speedMax * speedInput / Mathf.Abs(speedInput);
        }

        if (Mathf.Abs(speed) >= speedMin)
        {
            isRotationByfriction = true;
        }
        else
        {
            isRotationByfriction = false;

            if (speed > 0)
            {
                AddAngle();
            }
            else
            {
                ReduceAngle();
            }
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
    public Sprite icon;
}