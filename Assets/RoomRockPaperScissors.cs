using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomRockPaperScissors : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            
            SetRock();
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            
            SetPaper();
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
           
            SetScrissors();
        }
    }
 
    public int Rock;
    public int Paper;
    public int Scrissors;
    public int npc;
    public void SetRock()
    {
        NPC();
        if (3 > npc)
        {
            Debug.Log("victory");
        }
        else if (3 < npc)
        {
            Debug.Log("game over");
        }
        else if (Rock == npc)
        {
            Debug.Log("empate");
        }
    }
    public void SetPaper()
    {
        NPC();
        if (Paper > npc)
        {
            Debug.Log("victory");

        }
        else if (Paper < npc)
        {
            Debug.Log("game over");
        }
        else if (Paper == npc)
        {
            Debug.Log("empate");
        }
    }
    public void SetScrissors()
    {
        NPC();
        if (Scrissors > npc)
        {
            Debug.Log("victory");

        }
        else if (Scrissors < npc)
        {
            Debug.Log("game over");
        }
        else if (Scrissors == npc)
        {
            Debug.Log("empate");
        }
    }
    public void NPC()
    {
        npc=Random.Range(0,3);
        
    }
}
