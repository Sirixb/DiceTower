using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using UnityEngine.UI;

public class LoadingBar : MonoBehaviour
{
    [SerializeField] CanvasGroup canvas;
    [SerializeField] Image bar;
    
    private void Awake()
    {
        DontDestroyOnLoad(this);
        LoadScene();
    }

    async void LoadScene()
    {
        AsyncOperation loading = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(1);
        loading.allowSceneActivation = false;
        float value = 0;
        while (value < 1)
        {
            value += 10 * Time.deltaTime;
            bar.fillAmount += value;
            await Task.Yield();
        }
        while (!loading.isDone)
        {
            await Task.Yield();
        }
        bar.fillAmount = 1;
        loading.allowSceneActivation = true;
        await Task.Delay(2000);
        while (canvas.alpha != 0)
        {
            canvas.alpha = Mathf.MoveTowards(canvas.alpha, 0, 90 * Time.deltaTime);
            await Task.Yield();
        }
        canvas.alpha = 0;
        gameObject.SetActive(false);
    }
}
