
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("UI SETTINGS")]
    public GameObject settingsPanel;

    [Header("SOUND UI")]
    public TMP_Text soundText;
    public Image soundButtonImage;

    [Header("SOUND COLORS")]
    public Color soundOnColor = Color.green;
    public Color soundOffColor = Color.red;

    private bool isMuted = false;

    void Start()
    {
        isMuted = AudioListener.pause;
        UpdateSoundUI();
    }

    // MO BANG CAI DAT
    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // DONG BANG CAI DAT - TIEP TUC GAME
    public void ResumeGame()
    {
        settingsPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    // QUAY VE MAIN MENU
    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Mainmenu_scene");
    }

    // BAT / TAT TOAN BO AM THANH
    public void ToggleSound()
    {
        isMuted = !isMuted;

        AudioListener.pause = isMuted;

        UpdateSoundUI();
    }

    // CAP NHAT GIAO DIEN SOUND
    private void UpdateSoundUI()
    {
        if (soundText != null)
        {
            soundText.text = isMuted ? "OFF" : "ON";
        }

        if (soundButtonImage != null)
        {
            soundButtonImage.color = isMuted
                ? soundOffColor
                : soundOnColor;
        }
    }
}
