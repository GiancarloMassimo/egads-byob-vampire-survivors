using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public void ChangeScene(string scene){
        Time.timeScale = 1;
        StartCoroutine(ChangeSceneCoroutine(scene));
    }

    IEnumerator ChangeSceneCoroutine(string scene){
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(scene);

        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }

    public void QuitGame(){
        Application.Quit();
    }
}
