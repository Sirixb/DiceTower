using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LoadingScreen : MonoBehaviour, IService {
    public LoadingScreenType[] loadingScreenTypes;

    private GameObject loadingType;
    private Slider progressBar;
    private TextMeshProUGUI progressBarPercentage;
    private List<ILoadable> loadables;

    private bool isReady;
    private float loadPercentage;

    private void Awake(){
        loadables = new List<ILoadable>();
    }

    public bool IsReady() {
        return isReady;
    }

    /// <summary>
    /// Add a Loadable (when the loading screen is displayed) to the list.
    /// Select a loading screen type by selecting its index from the LoadingScreenType list.
    /// </summary>
    /// <param name="loadable"></param>
    /// <param name="typeOfLoadingScreen"></param>
    public void AddLoadableItem(ILoadable loadable, int typeOfLoadingScreen = 0) {
        if (!loadables.Contains(loadable)){
            loadables.Add(loadable);
        }

        SetActiveLoadingScreen(typeOfLoadingScreen);
        StartCoroutine(UpdateSliderValue());
    }

    // This is where the slider value will update.
    private IEnumerator UpdateSliderValue() {
        loadPercentage = 0;
        for (int i = 0; i < loadables.Count; i++) {
            loadPercentage += loadables[i].GetPercentage();
        }
        loadPercentage /= loadables.Count;
        progressBar.value = loadPercentage;
        progressBarPercentage.text = (int)(loadPercentage * 100) + "%";

        if (loadPercentage >= 1){
            StartCoroutine(Sucesfullyload());
        } else {
            yield return null;
            StartCoroutine(UpdateSliderValue());
        }
    }

    // Indicates when the screen has loaded properly.
    private IEnumerator Sucesfullyload() {
        progressBarPercentage.text = "Completed!";
        yield return new WaitForSeconds(0.3f);
        isReady = true;

        SetActiveLoadingScreen();
        RestartLoadScreenProgress();
    }

    // Reset all the modified variables for the loadingScreen..
    private void RestartLoadScreenProgress() {
        loadables.Clear();
        loadPercentage = 0;
        progressBar.value = 0;
        progressBarPercentage.text = "";
        isReady = false;
    }

    /// <summary>
    /// If no index is set, it disables all loading screen types. 
    /// If this variable has an index other than zero, it disables all the loading screen types except the chosen index.
    /// </summary>
    /// <param name="loadingScreenTypeIndex"></param>
    private void SetActiveLoadingScreen(int loadingScreenTypeIndex = -1) {
        for (int i = 0; i < loadingScreenTypes.Length; i++) {
            loadingScreenTypes[i].loadingScreenObject.SetActive(false);
        }

        if (loadingScreenTypeIndex != -1 && loadingScreenTypeIndex < loadingScreenTypes.Length) {
            loadingType = loadingScreenTypes[loadingScreenTypeIndex].loadingScreenObject;
            progressBar = loadingScreenTypes[loadingScreenTypeIndex].progressBar;
            progressBarPercentage = loadingScreenTypes[loadingScreenTypeIndex].progressBarPercentage;

            loadingType.SetActive(true);
        }
        else if (loadingScreenTypeIndex >= loadingScreenTypes.Length){
            Debug.LogWarning($"The value {loadingScreenTypeIndex} exceeds the maximum value in the list. That it is {loadingScreenTypes.Length}.");
        }
    }
    public float DefaultProgress(bool isReady, ref float initialPercentage) {
        if (isReady){
            if (initialPercentage < 9f) {
                initialPercentage = 9.5f;
            }
            else if (initialPercentage >= 1){
                initialPercentage = 0;
                return 1;
            }

            initialPercentage += Time.deltaTime;
            return initialPercentage / 10;
        } else{
            if (initialPercentage + Time.deltaTime < 9.9f){
                initialPercentage += Time.deltaTime;
            }
            return initialPercentage / 10;
        }
    }
}

[Serializable]
public class LoadingScreenType {
    public GameObject loadingScreenObject;
    public Slider progressBar;
    public TextMeshProUGUI progressBarPercentage;
}
