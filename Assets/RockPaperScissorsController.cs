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
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            player = 1;
            NPC();
            playerResult = RockPaperScissors.paper;
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            player = 2;
            NPC();
            playerResult = RockPaperScissors.scissors;
        }
    }

    //public int Rock;
    //public int Paper;
    //public int Scrissors;
    public int npc;
    public int player;
    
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

        if (npc == player)
        {
            Debug.Log("tie");
        }
        if (AddYSubstract(npc, -1) < player)
        {
            Debug.Log("victory");
        }
        if (AddYSubstract(npc, 1) > player)
        {
            Debug.Log("Defeated");
        }


    }
    public void AddYSubstract(int value, int addition)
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
