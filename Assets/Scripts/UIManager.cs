using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    public TMP_Text commandText;
    public TMP_Text scoreText;

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    public TMP_Text bestScoreText;
    public Button restartButton;
    public Button menuButton;

    void Awake()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (commandText != null) commandText.gameObject.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(() => GameManager.Instance.RestartGame());
        if (menuButton != null)
            menuButton.onClick.AddListener(() => GameManager.Instance.GoToMenu());
    }

    public void ShowCommand(string text, Color color)
    {
        if (commandText == null) return;
        commandText.text = text;
        commandText.color = color;
        commandText.gameObject.SetActive(true);
        commandText.transform.localScale = Vector3.one * 0.5f;
        StopAllCoroutines();
        StartCoroutine(ScaleIn());
    }

    System.Collections.IEnumerator ScaleIn()
    {
        float t = 0f;
        const float dur = 0.15f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0.5f, 1.2f, t / dur);
            commandText.transform.localScale = Vector3.one * k;
            yield return null;
        }
        commandText.transform.localScale = Vector3.one;
    }

    public void HideCommand()
    {
        if (commandText != null) commandText.gameObject.SetActive(false);
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null) scoreText.text = score.ToString();
    }

    public void ShowGameOver(int score, int best)
    {
        if (gameOverPanel == null) return;
        gameOverPanel.SetActive(true);
        if (finalScoreText != null) finalScoreText.text = $"Score : {score}";
        if (bestScoreText != null) bestScoreText.text = $"Best : {best}";
    }
}
