using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private Health enemyHealth;
    [SerializeField] private MusicConductor conductor;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text statsText;

    private bool battleEnded;
    private int playerAttacks;
    private int tempoHits;

    private void Start()
    {
        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (playerHealth != null)
            playerHealth.OnDeath.AddListener(() => EndBattle(false));

        if (enemyHealth != null)
            enemyHealth.OnDeath.AddListener(() => EndBattle(true));
    }

    private void Update()
    {
        if (battleEnded) return;

        if (conductor != null && conductor.MusicSource != null && !conductor.MusicSource.isPlaying)
        {
            EndBattleBySongEnd();
        }
    }

    public void RegisterPlayerAttack(bool inTempo)
    {
        playerAttacks++;
        if (inTempo) tempoHits++;
    }

    private void EndBattle(bool playerWon)
    {
        if (battleEnded) return;
        battleEnded = true;
        ShowResult(playerWon ? "Победа!" : "Поражение");
    }

    private void EndBattleBySongEnd()
    {
        if (battleEnded) return;
        battleEnded = true;

        if (playerHealth.CurrentHealth > enemyHealth.CurrentHealth)
            ShowResult("Победа!");
        else if (enemyHealth.CurrentHealth > playerHealth.CurrentHealth)
            ShowResult("Поражение");
        else
            ShowResult("Ничья");
    }

    private void ShowResult(string title)
    {
        if (resultPanel != null)
            resultPanel.SetActive(true);

        if (resultText != null)
            resultText.text = title;

        if (statsText != null)
        {
            statsText.text =
                $"HP игрока: {playerHealth.CurrentHealth:0}\n" +
                $"HP врага: {enemyHealth.CurrentHealth:0}\n" +
                $"Атак игрока: {playerAttacks}\n" +
                $"Попаданий в такт: {tempoHits}";
        }
    }
}