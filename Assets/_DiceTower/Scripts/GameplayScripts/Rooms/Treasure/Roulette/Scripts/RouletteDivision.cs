using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RouletteDivision : MonoBehaviour
{
    public int angle;
    public bool isPrize;
    /// <summary>
    /// Sets the angles and boolean value for the roulette division.
    /// </summary>
    /// <param name="angle">The angle of the division.</param>
    /// <param name="isPrize">A boolean value for prize.</param>
    public void SetAngles(int angle, bool isPrize)
    {
        this.angle = angle;
        this.isPrize = isPrize;
    }
}