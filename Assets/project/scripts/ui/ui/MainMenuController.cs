using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public Button startButton;

    void Start()
    {
        if (startButton != null)
        {
            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(OnStartGame);
        }
        AudioManager.PlayMainMenuBGM();
    }

    private void OnStartGame()
    {
        if (RunManager.Instance != null)
        {
            RunManager.Instance.StartNewRun();
        }

        SceneManager.LoadScene("MapScene");
    }
}