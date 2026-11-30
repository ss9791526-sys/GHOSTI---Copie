using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
public class LevelLoader : MonoBehaviour
{

    [SerializeField] private GameObject loadingScrene;

    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI progressText;

    
    public void LoadLevel (int sceneIndex)
    {
        Time.timeScale = 1;
        StartCoroutine(LoadAsynch(sceneIndex));
    }

    IEnumerator LoadAsynch (int sceneIndex)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);

        loadingScrene.SetActive(true);

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / .9f);

            slider.value = progress;
         
            yield return null;
        }
    }
}
