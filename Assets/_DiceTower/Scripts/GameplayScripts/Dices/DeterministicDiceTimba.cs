using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;


namespace _DiceTower.Scripts.GameplayScripts.Dices
{
    public class DeterministicDiceTimba : MonoBehaviour, IPoolObject
    {
        // Start is called before the first frame update
        public bool mode2D;
        public bool diceSleeping;
        public bool deterministicRoll;
        public int diceRoll;
        public int diceRollDeterministic;
        public diceTypeList diceType;
        private int diceSides;
        private float topSide;
        [Range(0, 10000)] public float edgelandingforce = 1000f;
        public bool edgelandinginverter = false;
        private IObjectPool<MonoBehaviour> _myPool;
        IObjectPool<MonoBehaviour> IPoolObject.MyPool => _myPool;
        public TMP_Text[] tex;
        
        public Transform diceMesh;
        public Transform[] positions;

    
        public enum diceTypeList
        {
            D4 = 4,
            D6 = 6,
            D8 = 8,
            D10 = 10,
            D12 = 12,
            D16 = 16,
            D20 = 20,
        }
        
       
        
        /// <summary>
        /// Checks when the dice is sleeping and assigns the topmost side to the diceRoll variable
        /// </summary>
        void Update()
        {
            //Only execute when the dice has stopped rolling
            if (gameObject.GetComponent<Rigidbody>().IsSleeping())

            {
                //Only execute until we got a result
                if (!diceSleeping)
                {
                    //Reset the variable that contains the topmost side of the dice

                    //Check if we are using 2D mode, if not then use the Y axis for calculations
                    if (mode2D == false)
                    {
                        topSide = -50000;
                    }

                    //If we are using 2D mode then use the Z axis
                    else
                    {
                        topSide = 50000;
                    }


                    //Loop through the sides of the dice and find which one has the highest transform.Y
                    for (int index = 0; index < (int)diceType; index++)
                    {
                        var getChild = gameObject.transform.GetChild(index);

                        //Check if we are using 2D mode, if not then use the Y axis for calculations
                        if (mode2D == false)
                        {
                            if (getChild.position.y > topSide)
                            {
                                topSide = getChild.position.y;
                                diceRoll = index + 1;

                                //Debug.Log("Roll:" + diceRoll);
                            }
                        }

                        //If we are using 2D mode then use the Z axis. Keep in mind gravity should be set to Z = 9.81 in the project settings.
                        else
                        {
                            if (getChild.position.z < topSide)
                            {
                                topSide = getChild.position.z;
                                diceRoll = index + 1;

                                //Debug.Log("Roll:" + diceRoll);
                            }
                        }
                    }
                }

                diceSleeping = true;
                
            }

            else
            {
                diceSleeping = false;
            }
        }
        
        /// <summary>
        /// Sets the pool of the object
        /// </summary>
        /// <param name="pool">Object pool</param>
        public void SetPool(IObjectPool<MonoBehaviour> pool)
        {
            _myPool = pool;
        }
        /// <summary>
        /// Releases the object
        /// </summary>
        public void Release()
        {
            if (_myPool != null)
            {
                _myPool.Release(this);
            }
            else
            {
                Debug.LogError($"This object {name} is not pooled");
                Destroy(this.gameObject);
            }
        }
        /// <summary>
        /// Assigns a number to each of the sides of the dice
        /// </summary>
        /// <param name="diceD">Data of the dice</param>
        public void SetNumberOfDiceFaces(Dice diceD)
        {
            if (diceD.values.Length!=tex.Length)
            {
                Debug.Log("error");
                return;
            }

            for (int i = 0; i <diceD.values.Length ; i++)
            {
                if (tex[i] != null)
                {
                    tex[i].text = diceD.values[i].ToString();
                }
            }
        }
    }
}