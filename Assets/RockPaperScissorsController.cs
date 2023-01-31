using UnityEngine;

public class RockPaperScissorsController : MonoBehaviour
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
            player = 0;
            NPC();
            playerResult = RockPaperScissors.rock;
            CalculteMatchResult();
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            player = 1;
            NPC();
            playerResult = RockPaperScissors.paper;
            CalculteMatchResult();
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            player = 2;
            NPC();
            playerResult = RockPaperScissors.scissors;
            CalculteMatchResult();
        }
        
    }

    //public int Rock;
    //public int Paper;
    //public int Scrissors;
    public int npc;
    public int player;
    public int v, d, e;
    public RockPaperScissors npcResult;
    public RockPaperScissors playerResult;
    /*public void SetRock()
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
        else if ((int) RockPaperScissors.rock  == npc)
        {
            Debug.Log("empate");
        }
    }*/
    /* public void SetPaper()
     {
         NPC();
         if ((int)RockPaperScissors.paper > npc)
         {
             Debug.Log("victory");

         }
         else if ((int)RockPaperScissors.paper < npc)
         {
             Debug.Log("game over");
         }
         else if ((int)RockPaperScissors.paper == npc)
         {
             Debug.Log("empate");
         }
     }*/
    /* public void SetScrissors()
     {
         NPC();
         if ((int)RockPaperScissors.scissors > npc)
         {
             Debug.Log("victory");

         }
         else if ((int)RockPaperScissors.scissors < npc)
         {
             Debug.Log("game over");
         }
         else if ((int)RockPaperScissors.scissors == npc)
         {
             Debug.Log("empate");
         }
     }*/
    public void CalculteMatchResult()
    {

        /*if (npc == player)
        {
            e += 1;
            Debug.Log("tie");
        }
        if (AddYSubstract(npc, -1) < player)
        {
            v += 1;
            Debug.Log("victory");
        }
        if (AddYSubstract(npc, 1) > player)
        {
            d += 1;
            Debug.Log("Defeated");
        }*/
       
        if(0 == 2 || 1 == 0 || 2 == 1)
        {
            Debug.Log("victory");
        }
        else if (0 == 1 || 1 == 2 || 2 == 0)
        {
            Debug.Log("Defeated");
        }
        else if (0 == 0 || 1 == 1 || 2 == 2)
        {
            Debug.Log("tie");
        }

    }
   
    public int AddYSubstract(int value, int addition)
    {
        value = value + addition;
        if (value > 2)
        {
            value = 0;
        }
        if (value < 0)
        {
            value = 2;
        }
        return value;
    }
    public void SetPlayer(int result)
    {
        player = result;
        playerResult = (RockPaperScissors)result;
    }
    public void NPC()
    {
        npc = Random.Range(0, 2);
        npcResult = (RockPaperScissors)npc;
    }


}

public enum RockPaperScissors
{
    rock,
    paper,
    scissors
}
