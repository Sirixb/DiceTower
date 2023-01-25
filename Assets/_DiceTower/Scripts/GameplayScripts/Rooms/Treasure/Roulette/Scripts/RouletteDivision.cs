using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RouletteDivision : MonoBehaviour
{
    public int angle;
    public bool isPrize;

    public void SetAngles(int angle, bool isPrize)
    {
        this.angle = angle;
        this.isPrize = isPrize;
    }
}