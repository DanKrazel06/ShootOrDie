using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; }
    public int RoundNumber { get; private set; }
    public int SelectedCharacter { get; private set; }
    public int BestScore { get; private set; }

    [Header("Difficulty")]
    public float baseMinDelay = 1.5f;
    public float baseMaxDelay = 3.0f;
    public float minDelayFloor = 0.5f;
    public float maxDelayFloor = 1.2f;
    public float delayReductionPerRound = 0.1f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        SelectedCharacter = PlayerPrefs.GetInt("selectedCharacter", 0);
        BestScore = PlayerPrefs.GetInt("bestScore", 0);
    }

    public void SetSelectedCharacter(int index)
    {
        SelectedCharacter = index;
        PlayerPrefs.SetInt("selectedCharacter", index);
        PlayerPrefs.Save();
    }

    public void StartGame()
    {
        Score = 0;
        RoundNumber = 0;
        SceneManager.LoadScene("Game");
    }

    public void NextRound()
    {
        Score++;
        RoundNumber++;
    }

    public void GameOver()
    {
        if (Score > BestScore)
        {
            BestScore = Score;
            PlayerPrefs.SetInt("bestScore", BestScore);
            PlayerPrefs.Save();
        }
    }

    public void RestartGame()
    {
        StartGame();
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void GoToCharacterSelect()
    {
        SceneManager.LoadScene("CharacterSelect");
    }

    public (float min, float max) GetCurrentDelayRange()
    {
        float min = Mathf.Max(minDelayFloor, baseMinDelay - RoundNumber * delayReductionPerRound);
        float max = Mathf.Max(maxDelayFloor, baseMaxDelay - RoundNumber * delayReductionPerRound);
        return (min, max);
    }
}
