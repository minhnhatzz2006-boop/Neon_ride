
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectManager : MonoBehaviour
{
    public void SelectLevel(int level)
    {
        string sceneName;

        if (level == 1)
        {
            sceneName = "SampleScene";
        }
        else
        {
            sceneName = "Level" + level;
        }

        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning("Scene " + sceneName + " chua ton tai!");
        }
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("Mainmenu_scene");
    }
}
