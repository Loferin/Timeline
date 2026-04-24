using UnityEngine;

public class EnemyPatternAI : MonoBehaviour
{
    [System.Serializable]
    public class PatternStep
    {
        public ActionType action;
        public int beats;
    }

    public enum ActionType
    {
        None,
        Shoot,
        Shield
    }

    [SerializeField] private MusicConductor conductor;
    [SerializeField] private Transform playerTarget;
    [SerializeField] private Health playerHealth;
    [SerializeField] private ShieldController playerShield;
    [SerializeField] private float enemyDamage = 10f;
    [SerializeField] private PatternStep[] pattern;
    [SerializeField] private GameManager gameManager;

    private int lastBeatProcessed = -1;
    private int patternBeatIndex = 0;
    private int stepBeatLeft = 0;

    private void Start()
    {
        if (pattern == null || pattern.Length == 0)
        {
            pattern = new PatternStep[]
            {
                new PatternStep { action = ActionType.Shoot, beats = 1 },
                new PatternStep { action = ActionType.None, beats = 1 },
                new PatternStep { action = ActionType.Shoot, beats = 1 },
                new PatternStep { action = ActionType.Shield, beats = 1 }
            };
        }

        stepBeatLeft = pattern[0].beats;
    }

    private void Update()
    {
        int currentBeat = conductor.CurrentBeat;
        if (currentBeat == lastBeatProcessed) return;

        lastBeatProcessed = currentBeat;
        ProcessBeat();
    }

    private void ProcessBeat()
    {
        if (pattern.Length == 0) return;

        PatternStep step = pattern[patternBeatIndex];

        switch (step.action)
        {
            case ActionType.Shoot:
                TryShoot();
                break;
            case ActionType.Shield:
                ActivateShield();
                break;
        }

        stepBeatLeft--;
        if (stepBeatLeft <= 0)
        {
            patternBeatIndex = (patternBeatIndex + 1) % pattern.Length;
            stepBeatLeft = pattern[patternBeatIndex].beats;
        }
    }

    private void TryShoot()
    {
        if (playerShield != null && playerShield.IsActive)
        {
            playerShield.AbsorbHit();
            return;
        }

        if (playerHealth != null)
            playerHealth.TakeDamage(enemyDamage);
    }

    private void ActivateShield()
    {
        GetComponent<ShieldController>()?.ActivateShield();
    }
}