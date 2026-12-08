
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinManager : MonoBehaviour
{
    [Header("GIAO DIEN")]
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("AM THANH KET QUA")]
    public AudioSource resultAudioSource;
    public AudioClip winSound;
    public AudioClip loseSound;

    [Header("SCENE")]
    public string mainMenuSceneName = "Mainmenu_scene";

    private bool isFinished = false;

    void Awake()
    {
        Time.timeScale = 1f;
        isFinished = false;

        if (winPanel != null)
            winPanel.SetActive(false);

        if (losePanel != null)
            losePanel.SetActive(false);
    }

    public void ThangGame()
    {
        if (isFinished)
            return;

        if (winPanel == null)
        {
            Debug.LogError("WinPanel chua duoc gan trong Inspector!");
            return;
        }

        isFinished = true;

        winPanel.SetActive(true);

        if (losePanel != null)
            losePanel.SetActive(false);

        Time.timeScale = 0f;

        if (resultAudioSource != null && winSound != null)
            resultAudioSource.PlayOneShot(winSound);
    }

    public void ThuaGame()
    {
        if (isFinished)
            return;

        if (losePanel == null)
        {
            Debug.LogError("LosePanel chua duoc gan trong Inspector!");
            return;
        }

        isFinished = true;

        losePanel.SetActive(true);

        if (winPanel != null)
            winPanel.SetActive(false);

        Time.timeScale = 0f;

        if (resultAudioSource != null && loseSound != null)
            resultAudioSource.PlayOneShot(loseSound);
    }

    // CHOI LAI LEVEL HIEN TAI
    public void ChoiLai()
    {
        Time.timeScale = 1f;

        int currentSceneIndex =
            SceneManager.GetActiveScene().buildIndex;

        SceneManager.LoadScene(currentSceneIndex);
    }

    // CHUYEN SANG LEVEL TIEP THEO
    public void SangLevelTiepTheo()
    {
        string currentScene =
            SceneManager.GetActiveScene().name;

        string nextScene = "";

        if (currentScene == "SampleScene")
        {
            nextScene = "Level2";
        }
        else if (currentScene.StartsWith("Level"))
        {
            string numberText = currentScene.Substring(5);

            int currentLevel;

            if (int.TryParse(numberText, out currentLevel))
            {
                nextScene = "Level" + (currentLevel + 1);
            }
        }

        if (!string.IsNullOrEmpty(nextScene) &&
            Application.CanStreamedLevelBeLoaded(nextScene))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            Debug.LogWarning(
                "Khong tim thay Scene: " + nextScene +
                ". Hay them Scene vao Build Profile."
            );
        }
    }

    // QUAY VE MENU
    public void VeMenu()
    {
        if (Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }
        else
        {
            Debug.LogError(
                "Khong tim thay Scene Main Menu: " +
                mainMenuSceneName
            );
        }
    }
}
