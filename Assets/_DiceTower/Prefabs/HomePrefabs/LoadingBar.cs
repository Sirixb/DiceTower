using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using UnityEngine.UI;
using UnityEngine.AddressableAssets;
using Language.Lua;

public class LoadingBar : MonoBehaviour
{
    [SerializeField] CanvasGroup canvas;
    [SerializeField] Image bar;
    
    private void Awake()
    {
        //DontDestroyOnLoad(this);
        LoadScene();
    }

    async void LoadScene()
    {
        var handle = Addressables.LoadSceneAsync("Game");
        await handle.Task;
        //AsyncOperation loading = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(1);
        //loading.allowSceneActivation = false;
        //while (!loading.isDone)
        //{
        //    bar.fillAmount = loading.progress;
        //    await Task.Yield();
        //}
        //loading.allowSceneActivation = true;
        //await Task.Delay(2000);
        //while (canvas.alpha != 0)
        //{
        //    canvas.alpha = Mathf.MoveTowards(canvas.alpha, 0, 90 * Time.deltaTime);
        //    await Task.Yield();
        //}
        //canvas.alpha = 0;
        //gameObject.SetActive(false);
    }
}
