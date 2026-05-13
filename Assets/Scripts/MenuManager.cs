using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public Button playButton;
    public Button quitButton;
    public TMP_Text bestScoreText;

    void Start()
    {
        if (playButton != null)
            playButton.onClick.AddListener(() => GameManager.Instance.GoToCharacterSelect());

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        if (bestScoreText != null && GameManager.Instance != null)
            bestScoreText.text = $"Best : {GameManager.Instance.BestScore}";
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
