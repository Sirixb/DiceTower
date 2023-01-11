using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildSettingsManager : MonoBehaviour
{
    static BuildSettingsManager instance = null;
    [SerializeField] BuildSettings settings = null;

    static public BuildSettingsManager GetInstance
    {
        get
        {
            if (!instance)
            {
			    var resource = Resources.Load<BuildSettingsManager> ("PFB_BuildSettingsManager");
                instance = Instantiate(resource);
            }

            return instance;
        }
    }

    public BuildSettings GetSettings
    {
        get
        {
            return settings;
        }
    }

    void Awake() 
    {
        if (!instance)
        {
            instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else if (!instance.Equals(this))
        {
            Destroy(gameObject);
        }
    }
}
