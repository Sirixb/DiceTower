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
        while (loading.progress <= 99)
        {
            bar.fillAmount = loading.progress;
            await Task.Yield();
        }
        await Task.Delay(6);
        loading.allowSceneActivation = true;
        while (canvas.alpha != 0)
        {
            canvas.alpha = Mathf.MoveTowards(canvas.alpha, 0, 90 * Time.deltaTime);
            await Task.Yield();
        }
        canvas.alpha = 0;
        gameObject.SetActive(false);
    }
}
