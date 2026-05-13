using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectManager : MonoBehaviour
{
    [Header("Character Buttons (8 in order)")]
    public Button[] characterButtons;
    public GameObject[] highlightFrames;

    [Header("Navigation")]
    public Button confirmButton;
    public Button backButton;

    int currentIndex;

    void Start()
    {
        currentIndex = GameManager.Instance != null ? GameManager.Instance.SelectedCharacter : 0;

        for (int i = 0; i < characterButtons.Length; i++)
        {
            int captured = i;
            characterButtons[i].onClick.AddListener(() => Select(captured));
        }

        if (confirmButton != null)
            confirmButton.onClick.AddListener(Confirm);
        if (backButton != null)
            backButton.onClick.AddListener(() => GameManager.Instance.GoToMenu());

        RefreshHighlights();
    }

    void Select(int index)
    {
        currentIndex = index;
        RefreshHighlights();
    }

    void RefreshHighlights()
    {
        if (highlightFrames == null) return;
        for (int i = 0; i < highlightFrames.Length; i++)
        {
            if (highlightFrames[i] != null)
                highlightFrames[i].SetActive(i == currentIndex);
        }
    }

    void Confirm()
    {
        GameManager.Instance.SetSelectedCharacter(currentIndex);
        GameManager.Instance.StartGame();
    }
}
