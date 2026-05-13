using System.Collections;
using UnityEngine;

public class DuelController : MonoBehaviour
{
    public enum DuelState { Waiting, Countdown, ShowCommand, WaitingInput, Result }
    public DuelState State { get; private set; } = DuelState.Waiting;

    [Header("References")]
    public CharacterAnimator playerAnimator;
    public CharacterAnimator enemyAnimator;
    public UIManager ui;

    [Header("Settings")]
    [Range(0f, 1f)] public float shootProbability = 0.7f;
    public float reactionWindow = 0.5f;
    public float startDelay = 1.0f;
    public float resultDelay = 1.2f;

    bool currentCommandIsShoot;
    bool inputReceived;

    void Start()
    {
        StartCoroutine(RunDuel());
    }

    void Update()
    {
        if (State == DuelState.WaitingInput && IsFireInput())
        {
            inputReceived = true;
        }
    }

    bool IsFireInput()
    {
        if (Input.GetMouseButtonDown(0)) return true;
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began) return true;
        return false;
    }

    IEnumerator RunDuel()
    {
        State = DuelState.Waiting;
        playerAnimator.PlayIdle();
        enemyAnimator.PlayIdle();
        ui.HideCommand();
        ui.UpdateScore(GameManager.Instance.Score);

        yield return new WaitForSeconds(startDelay);

        // Countdown (aim pose)
        State = DuelState.Countdown;
        playerAnimator.PlayAim();
        enemyAnimator.PlayAim();

        var (minDelay, maxDelay) = GameManager.Instance.GetCurrentDelayRange();
        float countdownDuration = Random.Range(minDelay, maxDelay);
        yield return new WaitForSeconds(countdownDuration);

        // Show command
        State = DuelState.ShowCommand;
        currentCommandIsShoot = Random.value < shootProbability;
        if (currentCommandIsShoot)
            ui.ShowCommand("SHOOT!", Color.green);
        else
            ui.ShowCommand("AVOID!", Color.red);

        // Reaction window
        State = DuelState.WaitingInput;
        inputReceived = false;
        float elapsed = 0f;
        while (elapsed < reactionWindow)
        {
            if (inputReceived) break;
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Result
        State = DuelState.Result;
        bool playerWins = (currentCommandIsShoot && inputReceived) ||
                          (!currentCommandIsShoot && !inputReceived);

        if (playerWins)
        {
            if (currentCommandIsShoot)
            {
                // Shoot! + clic = le joueur tire, l'ennemi meurt
                playerAnimator.PlayShoot();
                yield return new WaitForSeconds(0.15f);
                enemyAnimator.PlayDie();
            }
            // Avoid! + pas de clic = personne ne tire, on continue
            yield return new WaitForSeconds(resultDelay);

            GameManager.Instance.NextRound();
            ui.UpdateScore(GameManager.Instance.Score);
            StartCoroutine(RunDuel());
        }
        else
        {
            // Echec : l'ennemi tire toujours sur le joueur
            // (soit le joueur n'a pas tiré à temps, soit il a dégainé pendant Avoid)
            enemyAnimator.PlayShoot();
            yield return new WaitForSeconds(0.15f);
            playerAnimator.PlayDie();
            yield return new WaitForSeconds(resultDelay);

            GameManager.Instance.GameOver();
            ui.ShowGameOver(GameManager.Instance.Score, GameManager.Instance.BestScore);
        }
    }
}
