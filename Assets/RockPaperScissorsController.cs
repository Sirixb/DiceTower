using System.Collections;
using UnityEngine;
using UnityEngine.UI;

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
            playerRPSCounter = 0;
            NPC();
            playerResult = RockPaperScissors.rock;
            CalculteMatchResult();
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            playerRPSCounter = 1;
            NPC();
            playerResult = RockPaperScissors.paper;
            CalculteMatchResult();
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            playerRPSCounter = 2;
            NPC();
            playerResult = RockPaperScissors.scissors;
            CalculteMatchResult();
        }
        
    }

    //public int Rock;
    //public int Paper;
    //public int Scrissors;
    public int npcRPSCounter;
    public int playerRPSCounter;
    public int victoryCounter, DefeatedCounter, tieCounter;
    public Sprite[] RPS;
    public Image image;
    public RockPaperScissors npcResult;
    public RockPaperScissors playerResult;
 
    public void CalculteMatchResult()
    {

        if (npcRPSCounter == playerRPSCounter)
        {
            tieCounter += 1;
            Debug.Log("tie");
        }
        else if (AddYSubstract(npcRPSCounter, 1) == playerRPSCounter)
        {
         
            victoryCounter += 1;
            Debug.Log("victory");

        }
        else if (AddYSubstract(npcRPSCounter, -1) == playerRPSCounter)
        {
           
            DefeatedCounter += 1;
            Debug.Log("Defeated");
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
        playerRPSCounter = result;
        playerResult = (RockPaperScissors)result;
        StartCoroutine(Contar());
        NPC();
        CalculteMatchResult();
    }
    public void NPC()
    {
        npcRPSCounter = Random.Range(0, 3);
        image.sprite = RPS[npcRPSCounter];  
        npcResult = (RockPaperScissors)npcRPSCounter;
        
    }

    IEnumerator Contar()
    {
        image.sprite = RPS[3];
        yield return new WaitForSeconds(0.5f);

        image.sprite = RPS[0];
        yield return new WaitForSeconds(0.5f);

        image.sprite = RPS[1];
        yield return new WaitForSeconds(0.5f);

        image.sprite = RPS[2];
        yield return new WaitForSeconds(0.5f);

        image.sprite = RPS[0];
        yield return new WaitForSeconds(0.5f);

        image.sprite = RPS[1];
        yield return new WaitForSeconds(0.5f);

        image.sprite = RPS[2];
        yield return new WaitForSeconds(0.5f);

        image.sprite = RPS[0];
        yield return new WaitForSeconds(0.5f);

        image.sprite = RPS[1];
        yield return new WaitForSeconds(0.5f);

        image.sprite = RPS[2];
        yield return new WaitForSeconds(0.5f);

        image.sprite = RPS[npcRPSCounter];
    }

}

public enum RockPaperScissors
{
    rock,
    paper,
    scissors
}
