using UnityEngine;

public class SpeedScale : MonoBehaviour
{
    public bool isSpeedUp = false;
    public float speedUpTime = 3;

    private void Update()
    {
        if (isSpeedUp)
        {
            SpeedUp();
        }
        else
        {
            SpeedDown();
        }
    }

    public void SpeedUp()
    { 
        Time.timeScale = speedUpTime;
    }

    public void SpeedDown()
    {
        Time.timeScale = 1f;
    }
}
